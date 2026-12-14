using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;

namespace KirkukCompletion3D.App.Services;

/// <summary>
/// Exports a high-resolution (2560x1440) branded PNG engineering sheet combining:
/// institutional logos (uok_logo.png, coe_logo.png, mjlis.png), WebGL PBR 3D capture,
/// completion description, reservoir/diffusivity telemetry, color-coded legend, and depth intervals.
/// </summary>
public static class PngCardExporter
{
    public static void ExportBrandedPngFromImage(
        BitmapSource viewportBmp,
        CompletionPreset preset,
        DepthUnit depthUnit,
        string outputFilePath,
        bool isDarkTheme)
    {
        ArgumentNullException.ThrowIfNull(viewportBmp);
        ArgumentNullException.ThrowIfNull(preset);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputFilePath);

        const int width = 2560;
        const int height = 1440;
        const double dpi = 96.0;

        var tel = ReservoirPhysicsEngine.ComputeTelemetry(preset);
        var visual = new DrawingVisual();
        using (DrawingContext dc = visual.RenderOpen())
        {
            var bgBrush = isDarkTheme
                ? new SolidColorBrush(Color.FromRgb(11, 17, 32))
                : new SolidColorBrush(Color.FromRgb(248, 250, 252));
            var cardBrush = isDarkTheme
                ? new SolidColorBrush(Color.FromRgb(17, 24, 39))
                : new SolidColorBrush(Color.FromRgb(255, 255, 255));
            var borderPen = new Pen(
                new SolidColorBrush(isDarkTheme ? Color.FromRgb(51, 65, 85) : Color.FromRgb(203, 213, 225)),
                2.0);
            var accentBrush = new SolidColorBrush(Color.FromRgb(245, 158, 11));
            var cyanBrush = new SolidColorBrush(Color.FromRgb(6, 182, 212));
            var primaryText = isDarkTheme ? Brushes.White : new SolidColorBrush(Color.FromRgb(15, 23, 42));
            var mutedText = isDarkTheme
                ? new SolidColorBrush(Color.FromRgb(148, 163, 184))
                : new SolidColorBrush(Color.FromRgb(71, 85, 105));

            dc.DrawRectangle(bgBrush, null, new Rect(0, 0, width, height));

            // Header bar
            dc.DrawRoundedRectangle(cardBrush, borderPen, new Rect(36, 28, width - 72, 165), 18, 18);

            // Logos: University of Kirkuk (left), College of Engineering + mjlis (right)
            DrawLogoFit(dc, AssetLoader.TryLoadLogo("uok_logo.png"), new Rect(64, 46, 128, 128));
            DrawLogoFit(dc, AssetLoader.TryLoadLogo("coe_logo.png"), new Rect(width - 200, 46, 128, 128));
            DrawLogoFit(dc, AssetLoader.TryLoadLogo("mjlis.png"), new Rect(width - 344, 46, 128, 128));

            DrawText(dc, preset.Name, 36, FontWeights.Bold, primaryText, new Point(220, 48), width - 600);
            DrawText(
                dc,
                $"{preset.FieldName}  •  {preset.RegionTag}  •  Total Depth: {UnitConverter.FormatDepth(preset.TotalDepthMeters, depthUnit)}",
                20, FontWeights.SemiBold, accentBrush, new Point(220, 102), width - 600);
            DrawText(
                dc,
                $"Rock: {preset.Reservoir.RockType} (φ={preset.Reservoir.PorosityPercent:N1}%, k={preset.Reservoir.PermeabilityMd:N1} mD)  •  Diffusivity η={tel.HydraulicDiffusivityFt2PerHr:N0} ft²/hr  •  rᵢ={tel.RadiusOfInvestigationM:N1} m",
                16, FontWeights.SemiBold, cyanBrush, new Point(220, 140), width - 600);

            // Left 3D PBR Viewport Card
            dc.DrawRoundedRectangle(cardBrush, borderPen, new Rect(36, 218, 1590, 1125), 18, 18);
            DrawImageUniform(dc, viewportBmp, new Rect(52, 234, 1558, 1093));

            // Right Engineering Spec & Legend Card
            dc.DrawRoundedRectangle(cardBrush, borderPen, new Rect(1652, 218, 872, 1125), 18, 18);

            double y = 246;
            double x = 1684;
            double colW = 808;

            DrawText(dc, "ENGINEERING DESCRIPTION", 16, FontWeights.Bold, accentBrush, new Point(x, y), colW);
            y += 28;
            y += DrawText(dc, preset.Description, 17.5, FontWeights.Normal, primaryText, new Point(x, y), colW) + 16;

            DrawText(dc, "FORMATION & FIELD CONTEXT", 15, FontWeights.Bold, accentBrush, new Point(x, y), colW);
            y += 26;
            y += DrawText(dc, preset.FormationSummary, 16, FontWeights.SemiBold, primaryText, new Point(x, y), colW) + 8;
            y += DrawText(dc, preset.EngineeringNotes, 14.5, FontWeights.Normal, mutedText, new Point(x, y), colW) + 20;

            DrawText(dc, "ACTIVE COMPLETION ELEMENTS & DEPTHS", 16, FontWeights.Bold, accentBrush, new Point(x, y), colW);
            y += 30;

            foreach (var el in preset.Elements.Where(e => e.IsVisible))
            {
                if (y > 1285) break;
                Color swColor;
                try { swColor = (Color)ColorConverter.ConvertFromString(el.ColorHex); }
                catch (FormatException) { swColor = Colors.SteelBlue; }

                dc.DrawRoundedRectangle(new SolidColorBrush(swColor), null, new Rect(x, y + 4, 22, 22), 5, 5);
                string interval = el.Category == ElementCategory.Wellhead
                    ? "Surface"
                    : UnitConverter.FormatInterval(el.TopDepthMeters, el.BottomDepthMeters, depthUnit);
                string odText = el.OuterDiameterInches > 0 ? $"OD {el.OuterDiameterInches:0.###}\"" : string.Empty;

                DrawText(dc, el.Name, 15.5, FontWeights.SemiBold, primaryText, new Point(x + 34, y + 2), 470);
                DrawText(dc, $"{interval}  {odText}", 14, FontWeights.Normal, mutedText, new Point(x + 515, y + 4), 290);
                y += 33;
            }

            DrawText(
                dc,
                $"University of Kirkuk — College of Engineering, Petroleum Dept.  |  Presented to Dr. Faaiz Hadi  |  Developers: Bilal Rabah Sulaiman & Omar Yilmaz  |  Students: Yara Ahmed, Tasneem Alhadidy, Salawat Ayad, Mohammed",
                14, FontWeights.Normal, mutedText, new Point(44, height - 62), width - 88);
        }

        var finalBmp = new RenderTargetBitmap(width, height, dpi, dpi, PixelFormats.Pbgra32);
        finalBmp.Render(visual);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(finalBmp));

        string? dir = Path.GetDirectoryName(outputFilePath);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

        using var fs = File.Create(outputFilePath);
        encoder.Save(fs);
    }

    public static BitmapImage DecodeBase64Png(string dataUrl)
    {
        int comma = dataUrl.IndexOf(',');
        string b64 = comma >= 0 ? dataUrl[(comma + 1)..] : dataUrl;
        byte[] bytes = Convert.FromBase64String(b64);

        var bmp = new BitmapImage();
        using var ms = new MemoryStream(bytes);
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.StreamSource = ms;
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
    }

    private static void DrawLogoFit(DrawingContext dc, BitmapImage? logo, Rect box)
    {
        if (logo is null || logo.PixelWidth == 0 || logo.PixelHeight == 0) return;
        DrawImageUniform(dc, logo, box);
    }

    private static void DrawImageUniform(DrawingContext dc, ImageSource img, Rect box)
    {
        double scale = Math.Min(box.Width / img.Width, box.Height / img.Height);
        double w = img.Width * scale;
        double h = img.Height * scale;
        dc.DrawImage(img, new Rect(box.X + (box.Width - w) * 0.5, box.Y + (box.Height - h) * 0.5, w, h));
    }

    private static double DrawText(
        DrawingContext dc, string text, double fontSize, FontWeight weight,
        Brush brush, Point origin, double maxWidth)
    {
        var ft = new FormattedText(
            text ?? string.Empty,
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, weight, FontStretches.Normal),
            fontSize, brush, 1.0)
        {
            MaxTextWidth = Math.Max(50, maxWidth),
            Trimming = TextTrimming.CharacterEllipsis
        };
        dc.DrawText(ft, origin);
        return ft.Height;
    }
}
