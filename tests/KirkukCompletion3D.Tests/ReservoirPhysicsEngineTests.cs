using KirkukCompletion3D.Core.Services;
using Xunit;

namespace KirkukCompletion3D.Tests;

public sealed class ReservoirPhysicsEngineTests
{
    [Fact]
    public void HydraulicDiffusivityAndRadiusOfInvestigation_MatchOilfieldFormula()
    {
        var preset = IraqPresetCatalog.GetDefaultPresets()[0]; // Kirkuk Open-Hole
        preset.Reservoir.PermeabilityMd = 100.0;
        preset.Reservoir.PorosityPercent = 20.0; // 0.20
        preset.Reservoir.ViscosityCp = 1.0;
        preset.Reservoir.TotalCompressibilityMicroPsi = 10.0; // 10e-6
        preset.Reservoir.DiffusivityTimeHours = 24.0;

        var tel = ReservoirPhysicsEngine.ComputeTelemetry(preset);

        // Expected eta = 0.0002637 * 100 / (0.20 * 1.0 * 10e-6) = 13,185 ft^2/hr
        Assert.InRange(tel.HydraulicDiffusivityFt2PerHr, 13180, 13190);

        // Expected r_i = sqrt(0.00105 * 100 * 24 / (0.20 * 1.0 * 10e-6)) = sqrt(1,260,000) = 1122.5 ft
        Assert.InRange(tel.RadiusOfInvestigationFt, 1120, 1125);
    }

    [Fact]
    public void RadialPressureProfile_IsMonotonicallyIncreasingFromPwfToPr()
    {
        var preset = IraqPresetCatalog.GetDefaultPresets()[2]; // Khurmala Horizontal
        var curve = ReservoirPhysicsEngine.ComputeRadialPressureProfile(preset, 20);

        Assert.Equal(20, curve.Count);
        Assert.True(curve[^1].PressurePsi >= curve[0].PressurePsi);
        Assert.True(curve[^1].RadiusMeters > curve[0].RadiusMeters);
    }

    [Fact]
    public void BuildCsvTally_ContainsHeaderAndAllElements()
    {
        var preset = IraqPresetCatalog.GetDefaultPresets()[1]; // Khabaz-34
        string csv = ReservoirPhysicsEngine.BuildCsvTally(preset, Core.Models.DepthUnit.Meters);
        var lines = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(preset.Elements.Count + 1, lines.Length);
        Assert.Contains("Top Depth (m)", lines[0]);
    }
}
