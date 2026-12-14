using KirkukCompletion3D.Core.Models;

namespace KirkukCompletion3D.Core.Services;

/// <summary>
/// Deterministic length and depth unit conversions between SI (meters) and Oilfield (feet).
/// </summary>
public static class UnitConverter
{
    public const double FeetPerMeter = 3.280839895013123;
    public const double MetersPerFoot = 0.3048;

    public static double ToDisplayDepth(double meters, DepthUnit unit) => unit switch
    {
        DepthUnit.Meters => Math.Round(meters, 2),
        DepthUnit.Feet => Math.Round(meters * FeetPerMeter, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported depth unit.")
    };

    public static double FromDisplayDepth(double displayValue, DepthUnit unit) => unit switch
    {
        DepthUnit.Meters => displayValue,
        DepthUnit.Feet => displayValue * MetersPerFoot,
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported depth unit.")
    };

    public static string UnitSuffix(DepthUnit unit) => unit switch
    {
        DepthUnit.Meters => "m",
        DepthUnit.Feet => "ft",
        _ => "m"
    };

    public static string FormatDepth(double meters, DepthUnit unit) =>
        $"{ToDisplayDepth(meters, unit):N1} {UnitSuffix(unit)}";

    public static string FormatInterval(double topMeters, double bottomMeters, DepthUnit unit) =>
        $"{ToDisplayDepth(topMeters, unit):N0}–{ToDisplayDepth(bottomMeters, unit):N0} {UnitSuffix(unit)}";
}
