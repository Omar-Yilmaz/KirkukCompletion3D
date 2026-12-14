using System.Globalization;
using System.Windows;
using System.Windows.Media;
using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;

namespace KirkukCompletion3D.App.Controls;

/// <summary>
/// Live depth-synchronized 2D petroleum engineering wellbore schematic paired with the 3D viewport
/// (similar to SLB PIPESIM / Oliasoft WellDesign split-view schematics).
/// </summary>
public sealed class WellSchematic2DControl : FrameworkElement
{
    public CompletionPreset? Preset { get; set; }
    public DepthUnit Unit { get; set; } = DepthUnit.Meters;
    public bool IsDarkTheme { get; set; } = true;
    public CompletionElement? SelectedElement { get; set; }

    public void Refresh(CompletionPreset preset, DepthUnit unit, bool isDarkTheme, CompletionElement? selected)
    {
        Preset = preset;
        Unit = unit;
        IsDarkTheme = isDarkTheme;
        SelectedElement = selected;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        double w = ActualWidth;
        double h = ActualHeight;
        if (w < 60 || h < 120 || Preset is null) return;

        var bg = IsDarkTheme ? Color.FromRgb(11, 17, 32) : Color.FromRgb(248, 250, 252);
        var gridCol = IsDarkTheme ? Color.FromRgb(30, 41, 59) : Color.FromRgb(226, 232, 240);
        var textBrush = IsDarkTheme ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : new SolidColorBrush(Color.FromRgb(51, 65, 85));

        dc.DrawRectangle(new SolidColorBrush(bg), null, new Rect(0, 0, w, h));

        double padTop = 36;
        double padBot = 24;
        double depthTrackX = 56;
        double centerX = depthTrackX + (w - depthTrackX - 16) * 0.5;
        double usableH = Math.Max(80, h - padTop - padBot);
        double maxMd = Math.Max(200, Preset.TotalDepthMeters);

        // Title
        DrawText(dc, "2D SCHEMATIC", 10.5, FontWeights.Bold, new SolidColorBrush(Color.FromRgb(245, 158, 11)), new Point(12, 10));

        // Depth gridlines & ruler
        var gridPen = new Pen(new SolidColorBrush(gridCol), 1.0);
        for (int i = 0; i <= 6; i++)
        {
            double md = maxMd * i / 6.0;
            double y = padTop + (md / maxMd) * usableH;
            dc.DrawLine(gridPen, new Point(depthTrackX, y), new Point(w - 10, y));
            DrawText(dc, $"{UnitConverter.ToDisplayDepth(md, Unit):N0}", 9.5, FontWeights.Normal, textBrush, new Point(8, y - 6));
        }

        // Scale inches to pixel half-width
        double maxOd = Math.Max(20.0, Preset.Elements.Max(e => e.OuterDiameterInches));
        double pxPerInch = Math.Min(5.0, (w - depthTrackX - 40) / (maxOd * 1.15));

        // Draw outer-to-inner
        foreach (var el in Preset.Elements.Where(e => e.IsVisible).OrderByDescending(e => e.OuterDiameterInches))
        {
            double y1 = padTop + Math.Max(0, el.TopDepthMeters / maxMd) * usableH;
            double y2 = padTop + Math.Min(1.0, el.BottomDepthMeters / maxMd) * usableH;
            if (el.Category == ElementCategory.Wellhead)
            {
                y1 = padTop - 16;
                y2 = padTop;
            }
            double rectH = Math.Max(4.0, y2 - y1);

            Color c;
            try { c = (Color)ColorConverter.ConvertFromString(el.ColorHex); }
            catch (FormatException) { c = Colors.SteelBlue; }

            byte a = (byte)Math.Clamp(el.Opacity * 230, 50, 240);
            var fill = new SolidColorBrush(Color.FromArgb(a, c.R, c.G, c.B));
            bool isSel = ReferenceEquals(el, SelectedElement);
            var pen = isSel
                ? new Pen(new SolidColorBrush(Color.FromRgb(251, 191, 36)), 2.0)
                : new Pen(new SolidColorBrush(Color.FromArgb(140, 15, 23, 42)), 0.8);

            double halfOut = Math.Max(2.5, (el.OuterDiameterInches * 0.5) * pxPerInch);
            double offsetPx = el.RadialOffsetInches * pxPerInch * (el.RadialOffsetAngleDeg >= 180 ? -1 : 1);

            if (el.InnerDiameterInches > 0 && el.Category is ElementCategory.Casing or ElementCategory.Cement or ElementCategory.Formation)
            {
                double halfIn = Math.Max(1.5, (el.InnerDiameterInches * 0.5) * pxPerInch);
                double wallW = Math.Max(2.0, halfOut - halfIn);
                // Left & right walls of cross-section
                dc.DrawRectangle(fill, pen, new Rect(centerX + offsetPx - halfOut, y1, wallW, rectH));
                dc.DrawRectangle(fill, pen, new Rect(centerX + offsetPx + halfIn, y1, wallW, rectH));
            }
            else
            {
                dc.DrawRectangle(fill, pen, new Rect(centerX + offsetPx - halfOut, y1, halfOut * 2.0, rectH));
            }
        }
    }

    private static void DrawText(DrawingContext dc, string text, double size, FontWeight weight, Brush brush, Point pt)
    {
        var ft = new FormattedText(
            text,
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, weight, FontStretches.Normal),
            size,
            brush,
            1.0);
        dc.DrawText(ft, pt);
    }
}
