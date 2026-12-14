using KirkukCompletion3D.Core.Models;

namespace KirkukCompletion3D.Core.Services;

/// <summary>
/// Interpolates 3D centerline positions and tangent vectors along vertical or deviated/horizontal well trajectories.
/// </summary>
public static class WellTrajectoryInterpolator
{
    public readonly record struct SampledStation(
        double MeasuredDepthMeters,
        double XMeters,
        double YMeters,
        double ZMeters,
        double TangentX,
        double TangentY,
        double TangentZ);

    /// <summary>
    /// Samples the wellbore centerline at a given measured depth (meters).
    /// Coordinate convention: X = horizontal departure (+East), Y = 0, Z = -TVD (downward is negative Z).
    /// </summary>
    public static SampledStation SampleAt(IReadOnlyList<WellTrajectoryPoint> trajectory, double mdMeters)
    {
        if (trajectory.Count < 2)
        {
            return new SampledStation(mdMeters, 0, 0, -mdMeters, 0, 0, -1);
        }

        if (mdMeters <= trajectory[0].MeasuredDepthMeters)
        {
            var (tx, tz) = ComputeNormalizedTangent(trajectory[0], trajectory[1]);
            return new SampledStation(
                mdMeters,
                trajectory[0].HorizontalDisplacementMeters,
                0,
                -trajectory[0].TrueVerticalDepthMeters,
                tx, 0, tz);
        }

        for (int i = 0; i < trajectory.Count - 1; i++)
        {
            var a = trajectory[i];
            var b = trajectory[i + 1];
            if (mdMeters <= b.MeasuredDepthMeters)
            {
                double span = Math.Max(1e-6, b.MeasuredDepthMeters - a.MeasuredDepthMeters);
                double t = (mdMeters - a.MeasuredDepthMeters) / span;
                double x = a.HorizontalDisplacementMeters + t * (b.HorizontalDisplacementMeters - a.HorizontalDisplacementMeters);
                double tvd = a.TrueVerticalDepthMeters + t * (b.TrueVerticalDepthMeters - a.TrueVerticalDepthMeters);
                var (tx, tz) = ComputeNormalizedTangent(a, b);
                return new SampledStation(mdMeters, x, 0, -tvd, tx, 0, tz);
            }
        }

        var prev = trajectory[^2];
        var last = trajectory[^1];
        double extra = mdMeters - last.MeasuredDepthMeters;
        var (ltx, ltz) = ComputeNormalizedTangent(prev, last);
        return new SampledStation(
            mdMeters,
            last.HorizontalDisplacementMeters + ltx * extra,
            0,
            -last.TrueVerticalDepthMeters + ltz * extra,
            ltx, 0, ltz);
    }

    public static IReadOnlyList<SampledStation> SampleInterval(
        IReadOnlyList<WellTrajectoryPoint> trajectory,
        double topMd,
        double bottomMd,
        int segments = 24)
    {
        if (bottomMd <= topMd)
            return [SampleAt(trajectory, topMd)];

        int count = Math.Max(2, segments);
        var result = new List<SampledStation>(count + 1);
        for (int i = 0; i <= count; i++)
        {
            double md = topMd + (bottomMd - topMd) * i / count;
            result.Add(SampleAt(trajectory, md));
        }
        return result;
    }

    private static (double Tx, double Tz) ComputeNormalizedTangent(WellTrajectoryPoint a, WellTrajectoryPoint b)
    {
        double dx = b.HorizontalDisplacementMeters - a.HorizontalDisplacementMeters;
        double dz = -(b.TrueVerticalDepthMeters - a.TrueVerticalDepthMeters);
        double len = Math.Sqrt(dx * dx + dz * dz);
        if (len < 1e-9) return (0, -1);
        return (dx / len, dz / len);
    }
}
