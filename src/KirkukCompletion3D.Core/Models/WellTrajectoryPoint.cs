namespace KirkukCompletion3D.Core.Models;

/// <summary>
/// A directional survey station along a vertical or horizontal wellbore.
/// All values are in meters.
/// </summary>
public readonly record struct WellTrajectoryPoint(
    double MeasuredDepthMeters,
    double TrueVerticalDepthMeters,
    double HorizontalDisplacementMeters);
