namespace KirkukCompletion3D.Core.Models;

/// <summary>
/// Represents a single 3D downhole or surface element within a well completion assembly.
/// All depths are stored canonically in meters (MD) and diameters in inches.
/// </summary>
public sealed class CompletionElement
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ElementCategory Category { get; set; } = ElementCategory.Tubing;
    public CompletionElementKind Kind { get; set; } = CompletionElementKind.ProductionTubing;

    public double TopDepthMeters { get; set; }
    public double BottomDepthMeters { get; set; }

    /// <summary>Outer diameter in inches.</summary>
    public double OuterDiameterInches { get; set; }

    /// <summary>Inner diameter in inches (0 for solid elements).</summary>
    public double InnerDiameterInches { get; set; }

    /// <summary>Optional lateral offset in inches (used for dual-string tubing or ESP cable).</summary>
    public double RadialOffsetInches { get; set; }

    /// <summary>Angle in degrees around wellbore axis for offset components.</summary>
    public double RadialOffsetAngleDeg { get; set; }

    /// <summary>Hex color in #RRGGBB or #AARRGGBB format.</summary>
    public string ColorHex { get; set; } = "#38BDF8";

    /// <summary>Default color used by Reset Colors.</summary>
    public string DefaultColorHex { get; set; } = "#38BDF8";

    public bool IsVisible { get; set; } = true;
    public bool ShowLabel { get; set; } = true;
    public double Opacity { get; set; } = 1.0;

    /// <summary>Whether outer cutaway mode slices this cylinder open (180 degrees).</summary>
    public bool CutawayEligible { get; set; }

    public CompletionElement Clone() => new()
    {
        Id = Guid.NewGuid().ToString("N")[..8],
        Name = Name,
        Description = Description,
        Category = Category,
        Kind = Kind,
        TopDepthMeters = TopDepthMeters,
        BottomDepthMeters = BottomDepthMeters,
        OuterDiameterInches = OuterDiameterInches,
        InnerDiameterInches = InnerDiameterInches,
        RadialOffsetInches = RadialOffsetInches,
        RadialOffsetAngleDeg = RadialOffsetAngleDeg,
        ColorHex = ColorHex,
        DefaultColorHex = DefaultColorHex,
        IsVisible = IsVisible,
        ShowLabel = ShowLabel,
        Opacity = Opacity,
        CutawayEligible = CutawayEligible
    };
}
