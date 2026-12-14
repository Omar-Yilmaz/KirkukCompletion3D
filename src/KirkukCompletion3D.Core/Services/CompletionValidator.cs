using KirkukCompletion3D.Core.Models;

namespace KirkukCompletion3D.Core.Services;

/// <summary>
/// Mechanical clearance and depth-integrity validator for well completions.
/// Surfaces actionable engineering warnings without silently swallowing invalid geometry.
/// </summary>
public static class CompletionValidator
{
    public static IReadOnlyList<ValidationWarning> Validate(CompletionPreset preset)
    {
        ArgumentNullException.ThrowIfNull(preset);
        var warnings = new List<ValidationWarning>();

        if (preset.TotalDepthMeters <= 0)
        {
            warnings.Add(new ValidationWarning(
                "TD_INVALID",
                ValidationSeverity.Error,
                "Wellbore",
                "Total Measured Depth (MD) must be greater than 0."));
        }

        if (preset.ReservoirBottomMeters <= preset.ReservoirTopMeters)
        {
            warnings.Add(new ValidationWarning(
                "RES_INTERVAL",
                ValidationSeverity.Warning,
                "Reservoir",
                "Reservoir bottom depth should be deeper than reservoir top depth."));
        }

        var casings = preset.Elements
            .Where(e => e.Category is ElementCategory.Casing or ElementCategory.Liner && e.InnerDiameterInches > 0)
            .ToList();

        var packers = preset.Elements
            .Where(e => e.Category == ElementCategory.Packer)
            .ToList();

        foreach (var el in preset.Elements)
        {
            if (el.TopDepthMeters < 0 && el.Category != ElementCategory.Wellhead)
            {
                warnings.Add(new ValidationWarning(
                    "DEPTH_NEG",
                    ValidationSeverity.Error,
                    el.Name,
                    "Top depth cannot be negative for downhole elements."));
            }

            if (el.BottomDepthMeters < el.TopDepthMeters)
            {
                warnings.Add(new ValidationWarning(
                    "DEPTH_INVERTED",
                    ValidationSeverity.Error,
                    el.Name,
                    $"Bottom depth ({el.BottomDepthMeters:N1} m) is shallower than top depth ({el.TopDepthMeters:N1} m)."));
            }

            if (el.BottomDepthMeters > preset.TotalDepthMeters + 5.0)
            {
                warnings.Add(new ValidationWarning(
                    "DEPTH_EXCEEDS_TD",
                    ValidationSeverity.Warning,
                    el.Name,
                    $"Bottom depth ({el.BottomDepthMeters:N1} m) exceeds Total Depth ({preset.TotalDepthMeters:N1} m)."));
            }

            if (el.InnerDiameterInches >= el.OuterDiameterInches && el.OuterDiameterInches > 0 && el.InnerDiameterInches > 0)
            {
                warnings.Add(new ValidationWarning(
                    "ID_GE_OD",
                    ValidationSeverity.Error,
                    el.Name,
                    $"Inner diameter ({el.InnerDiameterInches:N2}\") must be smaller than outer diameter ({el.OuterDiameterInches:N2}\")."));
            }

            // Tubing OD vs enclosing Casing/Liner ID clearance check
            if (el.Category == ElementCategory.Tubing && el.OuterDiameterInches > 0)
            {
                var overlappingCasings = casings
                    .Where(c => c.TopDepthMeters < el.BottomDepthMeters && c.BottomDepthMeters > el.TopDepthMeters)
                    .ToList();

                if (overlappingCasings.Count > 0)
                {
                    double minCasingId = overlappingCasings.Min(c => c.InnerDiameterInches);
                    if (el.OuterDiameterInches >= minCasingId)
                    {
                        warnings.Add(new ValidationWarning(
                            "CLEARANCE_TUBING_CASING",
                            ValidationSeverity.Error,
                            el.Name,
                            $"Tubing OD ({el.OuterDiameterInches:N2}\") meets or exceeds enclosing casing/liner ID ({minCasingId:N2}\")."));
                    }
                }
            }

            // Packer must sit inside a cased interval (except open-hole swellable packers)
            if (el.Category == ElementCategory.Packer && el.Kind != CompletionElementKind.SwellablePacker)
            {
                double mid = (el.TopDepthMeters + el.BottomDepthMeters) / 2.0;
                bool insideCasing = casings.Any(c => mid >= c.TopDepthMeters && mid <= c.BottomDepthMeters);
                if (!insideCasing)
                {
                    warnings.Add(new ValidationWarning(
                        "PACKER_OUTSIDE_CASING",
                        ValidationSeverity.Warning,
                        el.Name,
                        $"Packer at {mid:N1} m is set outside any cased/lined interval."));
                }
            }

            // Perforations should generally be below the uppermost production packer
            if (el.Category == ElementCategory.Perforation && packers.Count > 0)
            {
                double shallowestPacker = packers.Min(p => p.TopDepthMeters);
                if (el.TopDepthMeters < shallowestPacker)
                {
                    warnings.Add(new ValidationWarning(
                        "PERF_ABOVE_PACKER",
                        ValidationSeverity.Warning,
                        el.Name,
                        $"Perforation top ({el.TopDepthMeters:N1} m) is shallower than the uppermost packer ({shallowestPacker:N1} m)."));
                }
            }
        }

        return warnings;
    }
}
