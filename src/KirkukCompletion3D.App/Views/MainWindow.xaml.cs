using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using KirkukCompletion3D.App.Services;
using KirkukCompletion3D.App.ViewModels;
using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;
using Microsoft.Web.WebView2.Core;

namespace KirkukCompletion3D.App.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();
    private bool _webViewportReady;
    private string? _lastPresetId;

    private static readonly JsonSerializerOptions JsJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;

        _vm.SceneInvalidated += () => _ = PushSceneToWebViewportAsync(resetCamera: false);
        _vm.CameraPresetRequested += name => _ = RunJsAsync($"window.setCameraPreset({JsonSerializer.Serialize(name)}, false);");
        _vm.FocusElementRequested += el => _ = RunJsAsync($"window.focusElementById({JsonSerializer.Serialize(el.Id)});");
        _vm.ExportPngRequested += path => _ = HandleExportPngAsync(path);

        Loaded += OnWindowLoaded;
    }

    private async void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        Schematic2D.Refresh(_vm.ActivePreset, _vm.DepthUnit, _vm.IsDarkTheme, _vm.SelectedElement?.Model);
        DiffusivityChart.UpdateCurve(_vm.ActivePreset, _vm.IsDarkTheme);

        try
        {
            await WebViewport.EnsureCoreWebView2Async();
            string assetsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Viewport3D");
            if (!Directory.Exists(assetsFolder))
            {
                throw new DirectoryNotFoundException($"3D viewport assets folder missing: {assetsFolder}");
            }

            WebViewport.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            WebViewport.CoreWebView2.Settings.IsStatusBarEnabled = false;
            WebViewport.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "kirkuk3d.local",
                assetsFolder,
                CoreWebView2HostResourceAccessKind.Allow);

            WebViewport.CoreWebView2.WebMessageReceived += OnWebMessageReceived;
            WebViewport.CoreWebView2.Navigate("https://kirkuk3d.local/viewport.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not initialize WebView2 3D PBR Viewport:\n{ex.Message}\n\nMake sure Microsoft Edge WebView2 Runtime is installed.",
                "3D Engine Initialization Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            string raw = e.TryGetWebMessageAsString();
            using var doc = JsonDocument.Parse(raw);
            string? type = doc.RootElement.GetProperty("type").GetString();

            if (type == "ready")
            {
                _webViewportReady = true;
                _ = PushSceneToWebViewportAsync(resetCamera: true);
            }
            else if (type == "selectElement" && doc.RootElement.TryGetProperty("id", out var idProp))
            {
                string? id = idProp.GetString();
                var match = _vm.ActivePreset.Elements.FirstOrDefault(x => x.Id == id);
                if (match is not null)
                {
                    Dispatcher.Invoke(() => _vm.SelectElementFrom3D(match));
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[WebView2] Message parse error: {ex.Message}");
        }
    }

    private async Task PushSceneToWebViewportAsync(bool resetCamera)
    {
        Schematic2D.Refresh(_vm.ActivePreset, _vm.DepthUnit, _vm.IsDarkTheme, _vm.SelectedElement?.Model);
        DiffusivityChart.UpdateCurve(_vm.ActivePreset, _vm.IsDarkTheme);

        if (!_webViewportReady || WebViewport.CoreWebView2 is null) return;

        bool presetSwitched = _lastPresetId != _vm.ActivePreset.Id;
        _lastPresetId = _vm.ActivePreset.Id;

        var payload = new
        {
            isDarkTheme = _vm.IsDarkTheme,
            totalDepthMeters = _vm.ActivePreset.TotalDepthMeters,
            reservoirTopMeters = _vm.ActivePreset.ReservoirTopMeters,
            reservoirBottomMeters = _vm.ActivePreset.ReservoirBottomMeters,
            isHorizontal = _vm.ActivePreset.IsHorizontal,
            smartScale = _vm.SmartScaleEnabled,
            cutawayEnabled = _vm.CutawayEnabled,
            showAllLabels = _vm.ShowAllLabels,
            animateFlow = _vm.AnimateFlow,
            showDiffusivityWaves = _vm.ShowDiffusivityWaves,
            turntableAutoRotate = _vm.TurntableAutoRotate,
            radialMagnification = _vm.RadialMagnification,
            explodedViewFactor = _vm.ExplodedViewFactor,
            depthUnit = _vm.DepthUnit.ToString(),
            flowDirection = _vm.ActivePreset.FlowDirection.ToString(),
            selectedElementId = _vm.SelectedElement?.Model.Id,
            diffusivityFt2Hr = _vm.Telemetry.HydraulicDiffusivityFt2PerHr,
            radiusOfInvestigationM = _vm.Telemetry.RadiusOfInvestigationM,
            reservoir = new
            {
                rockType = _vm.ActivePreset.Reservoir.RockType.ToString(),
                porosityPercent = _vm.ActivePreset.Reservoir.PorosityPercent,
                permeabilityMd = _vm.ActivePreset.Reservoir.PermeabilityMd
            },
            trajectory = _vm.ActivePreset.Trajectory.Select(t => new
            {
                md = t.MeasuredDepthMeters,
                tvd = t.TrueVerticalDepthMeters,
                hd = t.HorizontalDisplacementMeters
            }),
            elements = _vm.ActivePreset.Elements.Select(el => new
            {
                id = el.Id,
                name = el.Name,
                category = el.Category.ToString(),
                kind = el.Kind.ToString(),
                topDepthMeters = el.TopDepthMeters,
                bottomDepthMeters = el.BottomDepthMeters,
                outerDiameterInches = el.OuterDiameterInches,
                innerDiameterInches = el.InnerDiameterInches,
                radialOffsetInches = el.RadialOffsetInches,
                radialOffsetAngleDeg = el.RadialOffsetAngleDeg,
                colorHex = el.ColorHex,
                isVisible = el.IsVisible,
                showLabel = el.ShowLabel,
                opacity = el.Opacity,
                cutawayEligible = el.CutawayEligible,
                depthBadge = el.Category == ElementCategory.Wellhead
                    ? "Surface"
                    : UnitConverter.FormatInterval(el.TopDepthMeters, el.BottomDepthMeters, _vm.DepthUnit)
            })
        };

        string json = JsonSerializer.Serialize(payload, JsJsonOptions);
        await RunJsAsync($"window.loadCompletionScene({json}, {(resetCamera || presetSwitched ? "true" : "false")});");
    }

    private async Task RunJsAsync(string script)
    {
        if (!_webViewportReady || WebViewport.CoreWebView2 is null) return;
        try
        {
            await WebViewport.ExecuteScriptAsync(script);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[WebView2 JS Error] {ex.Message}");
        }
    }

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.FocusedElement is System.Windows.Controls.TextBox) return;
        switch (e.Key)
        {
            case Key.C: _vm.CutawayEnabled = !_vm.CutawayEnabled; break;
            case Key.L: _vm.ShowAllLabels = !_vm.ShowAllLabels; break;
            case Key.F: _vm.AnimateFlow = !_vm.AnimateFlow; break;
            case Key.D: _vm.ShowDiffusivityWaves = !_vm.ShowDiffusivityWaves; break;
            case Key.T: _vm.TurntableAutoRotate = !_vm.TurntableAutoRotate; break;
            case Key.R: _ = RunJsAsync("window.setCameraPreset('Isometric', false);"); break;
        }
    }

    private async Task HandleExportPngAsync(string filePath)
    {
        if (!_webViewportReady || WebViewport.CoreWebView2 is null) return;
        try
        {
            string rawJson = await WebViewport.ExecuteScriptAsync("window.captureSnapshot()");
            string? dataUrl = JsonSerializer.Deserialize<string>(rawJson);
            if (string.IsNullOrWhiteSpace(dataUrl))
                throw new InvalidOperationException("3D viewport returned an empty snapshot.");

            var bmp = PngCardExporter.DecodeBase64Png(dataUrl);
            PngCardExporter.ExportBrandedPngFromImage(
                bmp, _vm.ActivePreset, _vm.DepthUnit, filePath, _vm.IsDarkTheme);

            _vm.StatusBanner = $"Exported 4K PBR Engineering Sheet: {Path.GetFileName(filePath)}";
            MessageBox.Show(
                $"High-resolution 4K PBR PNG saved successfully:\n{filePath}",
                "Export Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to export PNG:\n{ex.Message}",
                "Export Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
