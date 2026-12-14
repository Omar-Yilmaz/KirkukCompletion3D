namespace KirkukCompletion3D.Core.Models;

/// <summary>
/// Complete definition of an Iraqi/Kirkuk or user-designed well completion case.
/// </summary>
public sealed class CompletionPreset
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Name { get; set; } = string.Empty;
    public string ShortTitle { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string RegionTag { get; set; } = "Kirkuk, Iraq";
    public string FormationSummary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string EngineeringNotes { get; set; } = string.Empty;
    public string ReferenceCitation { get; set; } = string.Empty;

    public double TotalDepthMeters { get; set; } = 1200;
    public double ReservoirTopMeters { get; set; } = 980;
    public double ReservoirBottomMeters { get; set; } = 1075;
    public bool IsHorizontal { get; set; }
    public bool IsCustomDesign { get; set; }
    public FlowDirectionMode FlowDirection { get; set; } = FlowDirectionMode.ProductionUpward;

    public ReservoirProperties Reservoir { get; set; } = new();
    public List<WellTrajectoryPoint> Trajectory { get; set; } = [];
    public List<CompletionElement> Elements { get; set; } = [];

    public CompletionPreset Clone(string? newName = null, bool markAsCustom = true) => new()
    {
        Id = Guid.NewGuid().ToString("N")[..8],
        Name = newName ?? $"{Name} (Custom)",
        ShortTitle = newName ?? $"{ShortTitle} (Custom)",
        FieldName = FieldName,
        RegionTag = RegionTag,
        FormationSummary = FormationSummary,
        Description = Description,
        EngineeringNotes = EngineeringNotes,
        ReferenceCitation = ReferenceCitation,
        TotalDepthMeters = TotalDepthMeters,
        ReservoirTopMeters = ReservoirTopMeters,
        ReservoirBottomMeters = ReservoirBottomMeters,
        IsHorizontal = IsHorizontal,
        IsCustomDesign = markAsCustom,
        FlowDirection = FlowDirection,
        Reservoir = Reservoir.Clone(),
        Trajectory = [.. Trajectory],
        Elements = Elements.Select(e => e.Clone()).ToList()
    };
}
