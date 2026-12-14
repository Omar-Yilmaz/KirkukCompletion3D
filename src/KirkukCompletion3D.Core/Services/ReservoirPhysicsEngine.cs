using KirkukCompletion3D.Core.Models;

namespace KirkukCompletion3D.Core.Services;

/// <summary>
/// Live petroleum engineering telemetry &amp; hydraulic diffusivity calculator
/// grounded in standard reservoir/production engineering equations (Craft &amp; Hawkins / Lee Well Testing).
/// </summary>
public static class ReservoirPhysicsEngine
{
    public readonly record struct EngineeringTelemetry(
        double HydraulicDiffusivityFt2PerHr,
        double HydraulicDiffusivityM2PerSec,
        double RadiusOfInvestigationFt,
        double RadiusOfInvestigationM,
        double ProductivityIndexStbPerDayPsi,
        double EstimatedRateStbPerDay,
        double BottomholeTemperatureC,
        double TubingCapacityBbl,
        double AnnulusCapacityBbl,
        double MinRadialClearanceIn,
        string DiffusivityRegimeLabel);

    public readonly record struct PressureProfilePoint(
        double RadiusMeters,
        double PressurePsi);

    public static EngineeringTelemetry ComputeTelemetry(CompletionPreset preset)
    {
        ArgumentNullException.ThrowIfNull(preset);
        var res = preset.Reservoir;

        double phi = Math.Clamp(res.PorosityPercent / 100.0, 0.01, 0.45);
        double k = Math.Max(0.05, res.PermeabilityMd);
        double mu = Math.Max(0.02, res.ViscosityCp);
        double ct = Math.Max(1.0, res.TotalCompressibilityMicroPsi) * 1e-6; // psi^-1
        double tHours = Math.Max(0.1, res.DiffusivityTimeHours);

        // Hydraulic diffusivity: eta = 0.0002637 * k / (phi * mu * ct)  [ft^2/hr]
        double etaFt2Hr = (0.0002637 * k) / (phi * mu * ct);
        double etaM2Sec = etaFt2Hr * (0.09290304 / 3600.0);

        // Radius of investigation: r_i = sqrt(0.00105 * k * t / (phi * mu * ct)) [ft]
        double riFt = Math.Sqrt((0.00105 * k * tHours) / (phi * mu * ct));
        double riM = riFt * UnitConverter.MetersPerFoot;

        // Darcy steady-state radial productivity index: J = k*h / (141.2 * Bo * mu * ln(re/rw))
        double payThicknessFt = Math.Max(10.0, (preset.ReservoirBottomMeters - preset.ReservoirTopMeters) * UnitConverter.FeetPerMeter);
        double bo = 1.2;
        double reOverRw = Math.Max(10.0, riFt / 0.35);
        double jVertical = (k * payThicknessFt) / (141.2 * bo * mu * Math.Log(reOverRw));
        double horizontalBoost = preset.IsHorizontal ? 2.4 : 1.0;
        double jEst = jVertical * horizontalBoost;

        double drawdown = Math.Max(0.0, res.ReservoirPressurePsi - res.FlowingBhpPsi);
        double qEst = jEst * drawdown;

        // Geothermal temperature estimate (Kirkuk gradient ~28 C/km + 25 C surface)
        double tvdMid = preset.Trajectory.Count > 0
            ? preset.Trajectory.Max(p => p.TrueVerticalDepthMeters)
            : (preset.ReservoirTopMeters + preset.ReservoirBottomMeters) * 0.5;
        double bhtC = 25.0 + 0.028 * Math.Max(0, tvdMid);

        // Tubular & annular volume capacity (bbl = ID_in^2 / 1029.4 * Length_ft)
        double tubingBbl = 0;
        double annulusBbl = 0;
        double minClearance = 99.0;

        var primaryTubing = preset.Elements.FirstOrDefault(e => e.Kind == CompletionElementKind.ProductionTubing);
        var prodCasing = preset.Elements.FirstOrDefault(e => e.Kind == CompletionElementKind.ProductionCasing);

        if (primaryTubing is not null)
        {
            double lenFt = Math.Max(0, (primaryTubing.BottomDepthMeters - primaryTubing.TopDepthMeters) * UnitConverter.FeetPerMeter);
            tubingBbl = (primaryTubing.InnerDiameterInches * primaryTubing.InnerDiameterInches / 1029.4) * lenFt;

            if (prodCasing is not null && prodCasing.InnerDiameterInches > primaryTubing.OuterDiameterInches)
            {
                double annAreaDiff = prodCasing.InnerDiameterInches * prodCasing.InnerDiameterInches
                                   - primaryTubing.OuterDiameterInches * primaryTubing.OuterDiameterInches;
                annulusBbl = (annAreaDiff / 1029.4) * lenFt;
                minClearance = (prodCasing.InnerDiameterInches - primaryTubing.OuterDiameterInches) * 0.5;
            }
        }
        else if (prodCasing is not null)
        {
            // Monobore tubingless well
            double lenFt = Math.Max(0, (prodCasing.BottomDepthMeters - prodCasing.TopDepthMeters) * UnitConverter.FeetPerMeter);
            tubingBbl = (prodCasing.InnerDiameterInches * prodCasing.InnerDiameterInches / 1029.4) * lenFt;
            minClearance = 0.0;
        }

        if (minClearance > 90.0) minClearance = 0.0;

        string regime = etaFt2Hr switch
        {
            >= 50_000 => "Ultra-Fast (Fractured / High-k)",
            >= 10_000 => "Fast Transient Propagation",
            >= 1_500 => "Moderate Diffusivity",
            _ => "Slow Tight-Matrix Transient"
        };

        return new EngineeringTelemetry(
            Math.Round(etaFt2Hr, 1),
            Math.Round(etaM2Sec, 4),
            Math.Round(riFt, 1),
            Math.Round(riM, 1),
            Math.Round(jEst, 2),
            Math.Round(qEst, 0),
            Math.Round(bhtC, 1),
            Math.Round(tubingBbl, 1),
            Math.Round(annulusBbl, 1),
            Math.Round(minClearance, 3),
            regime);
    }

    /// <summary>
    /// Computes logarithmic radial pressure profile P(r) from wellbore radius r_w to radius of investigation r_i.
    /// </summary>
    public static IReadOnlyList<PressureProfilePoint> ComputeRadialPressureProfile(
        CompletionPreset preset,
        int points = 32)
    {
        var tel = ComputeTelemetry(preset);
        var res = preset.Reservoir;

        double rwM = 0.11; // ~8.5" wellbore radius
        double riM = Math.Max(rwM + 5.0, tel.RadiusOfInvestigationM);
        double pr = res.ReservoirPressurePsi;
        double pwf = Math.Min(pr, res.FlowingBhpPsi);

        var curve = new List<PressureProfilePoint>(points);
        double denom = Math.Log(riM / rwM);

        for (int i = 0; i < points; i++)
        {
            // Exponential spacing for smooth near-wellbore pressure funnel
            double u = i / (double)(points - 1);
            double r = rwM * Math.Pow(riM / rwM, u);
            double p = pwf + (pr - pwf) * (Math.Log(r / rwM) / denom);
            curve.Add(new PressureProfilePoint(Math.Round(r, 2), Math.Round(p, 1)));
        }

        return curve;
    }

    /// <summary>
    /// Exports a clean CSV tubular tally sheet for Excel / Word engineering lab reports.
    /// </summary>
    public static string BuildCsvTally(CompletionPreset preset, DepthUnit unit)
    {
        string u = UnitConverter.UnitSuffix(unit);
        var lines = new List<string>
        {
            $"\"Element Name\",\"Category\",\"Top Depth ({u})\",\"Bottom Depth ({u})\",\"Length ({u})\",\"OD (in)\",\"ID (in)\",\"Description\""
        };

        foreach (var el in preset.Elements)
        {
            double top = UnitConverter.ToDisplayDepth(el.TopDepthMeters, unit);
            double bot = UnitConverter.ToDisplayDepth(el.BottomDepthMeters, unit);
            double len = Math.Round(bot - top, 2);
            string escName = el.Name.Replace("\"", "\"\"");
            string escDesc = el.Description.Replace("\"", "\"\"");
            lines.Add($"\"{escName}\",\"{el.Category}\",{top},{bot},{len},{el.OuterDiameterInches:0.###},{el.InnerDiameterInches:0.###},\"{escDesc}\"");
        }

        return string.Join(Environment.NewLine, lines);
    }
}
