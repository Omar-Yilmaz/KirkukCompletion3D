using System.Globalization;
using System.Windows;
using System.Windows.Media;
using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;

namespace KirkukCompletion3D.App.Controls;

/// <summary>
/// Live 2D Pressure Drawdown Profile P(r) vs Radius (m) showing the hydraulic diffusivity pressure funnel
/// from flowing bottomhole pressure P_wf out to the radius of investigation r_i(t).
/// </summary>
public sealed class PressureProfileChart : FrameworkElement
{
    private IReadOnlyList<ReservoirPhysicsEngine.PressureProfilePoint> _points = [];
    private double _prPsi = 1800;
    private double _pwfPsi = 1200;
    private bool _isDark = true;

    public void UpdateCurve(CompletionPreset preset, bool isDark)
    {
        _points = ReservoirPhysicsEngine.ComputeRadialPressureProfile(preset, 36);
        _prPsi = preset.Reservoir.ReservoirPressurePsi;
        _pwfPsi = preset.Reservoir.FlowingBhpPsi;
        _isDark = isDark;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        double w = ActualWidth;
        double h = ActualHeight;
        if (w < 100 || h < 80 || _points.Count < 2) return;

        var bg = _isDark ? Color.FromRgb(15, 23, 42) : Color.FromRgb(255, 255, 255);
        var axisCol = _isDark ? Color.FromRgb(71, 85, 105) : Color.FromRgb(148, 163, 184);
        var textBrush = _isDark ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : new SolidColorBrush(Color.FromRgb(51, 65, 85));

        dc.DrawRoundedRectangle(new SolidColorBrush(bg), new Pen(new SolidColorBrush(axisCol), 1), new Rect(0, 0, w, h), 8, 8);

        double left = 44, right = 14, top = 22, bottom = 24;
        double plotW = Math.Max(40, w - left - right);
        double plotH = Math.Max(30, h - top - bottom);

        double maxR = Math.Max(1.0, _points[^1].RadiusMeters);
        double minP = Math.Min(_pwfPsi, _prPsi) * 0.92;
        double maxP = Math.Max(_pwfPsi, _prPsi) * 1.04;
        if (Math.Abs(maxP - minP) < 10) maxP = minP + 100;

        // Axes
        var axisPen = new Pen(new SolidColorBrush(axisCol), 1.0);
        dc.DrawLine(axisPen, new Point(left, top), new Point(left, top + plotH));
        dc.DrawLine(axisPen, new Point(left, top + plotH), new Point(left + plotW, top + plotH));

        // Curve geometry
        var geo = new StreamGeometry();
        using (var ctx = geo.Open())
        {
            for (int i = 0; i < _points.Count; i++)
            {
                double x = left + (_points[i].RadiusMeters / maxR) * plotW;
                double y = top + plotH - ((_points[i].PressurePsi - minP) / (maxP - minP)) * plotH;
                if (i == 0) ctx.BeginFigure(new Point(x, y), false, false);
                else ctx.LineTo(new Point(x, y), true, false);
            }
        }
        geo.Freeze();

        var curvePen = new Pen(new SolidColorBrush(Color.FromRgb(6, 182, 212)), 2.2);
        dc.DrawGeometry(null, curvePen, geo);

        // Labels
        DrawText(dc, "P(r) vs Radius — Diffusivity Funnel", 10, FontWeights.Bold, new SolidColorBrush(Color.FromRgb(245, 158, 11)), new Point(left, 5));
        DrawText(dc, $"{maxP:N0}", 9, FontWeights.Normal, textBrush, new Point(4, top - 4));
        DrawText(dc, $"{minP:N0}", 9, FontWeights.Normal, textBrush, new Point(4, top + plotH - 8));
        DrawText(dc, "rw", 9, FontWeights.Normal, textBrush, new Point(left, top + plotH + 4));
        DrawText(dc, $"ri = {maxR:N0} m", 9, FontWeights.SemiBold, new SolidColorBrush(Color.FromRgb(6, 182, 212)), new Point(left + plotW - 64, top + plotH + 4));
    }

    private static void DrawText(DrawingContext dc, string text, double size, FontWeight weight, Brush brush, Point pt)
    {
        var ft = new FormattedText(
            text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, weight, FontStretches.Normal),
            size, brush, 1.0);
        dc.DrawText(ft, pt);
    }
}
