using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;
using Microsoft.Win32;

namespace KirkukCompletion3D.App.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    public event Action? SceneInvalidated;
    public event Action<string>? CameraPresetRequested;
    public event Action<CompletionElement>? FocusElementRequested;
    public event Action<string>? ExportPngRequested;

    public ObservableCollection<CompletionPreset> Presets { get; } = [];
    public ObservableCollection<CompletionElementViewModel> Elements { get; } = [];
    public ObservableCollection<ValidationWarning> ValidationWarnings { get; } = [];

    public InfoViewModel Info { get; } = new();

    public IReadOnlyList<string> QuickColorSwatches { get; } =
    [
        "#F59E0B", "#EF4444", "#10B981", "#06B6D4",
        "#3B82F6", "#8B5CF6", "#EC4899", "#F97316",
        "#64748B", "#94A3B8", "#CBD5E1", "#FACC15",
        "#14B8A6", "#6366F1", "#D97706", "#22C55E"
    ];

    public IReadOnlyList<ReservoirRockType> RockTypes { get; } = Enum.GetValues<ReservoirRockType>();
    public IReadOnlyList<FlowDirectionMode> FlowModes { get; } = Enum.GetValues<FlowDirectionMode>();
    public IReadOnlyList<CompletionElementKind> AllElementKinds { get; } = Enum.GetValues<CompletionElementKind>();

    [ObservableProperty] private CompletionPreset _activePreset;
    [ObservableProperty] private CompletionElementViewModel? _selectedElement;
    [ObservableProperty] private CompletionElementKind _selectedToolboxKind = CompletionElementKind.ProductionPacker;

    [ObservableProperty] private bool _isInfoPageOpen;
    [ObservableProperty] private bool _isDarkTheme = true;
    [ObservableProperty] private bool _cutawayEnabled = true;
    [ObservableProperty] private bool _smartScaleEnabled = true;
    [ObservableProperty] private bool _showAllLabels = true;
    [ObservableProperty] private bool _animateFlow = true;
    [ObservableProperty] private bool _showDiffusivityWaves = true;
    [ObservableProperty] private bool _showSplit2DSchematic = true;
    [ObservableProperty] private bool _turntableAutoRotate;
    [ObservableProperty] private double _radialMagnification = 1.60;
    [ObservableProperty] private double _explodedViewFactor;
    [ObservableProperty] private DepthUnit _depthUnit = DepthUnit.Meters;
    [ObservableProperty] private string _statusBanner = "Ready — Click any 3D element or label to edit; zero-glitch HUD labels active.";

    [ObservableProperty] private ReservoirPhysicsEngine.EngineeringTelemetry _telemetry;

    public string UnitLabel => UnitConverter.UnitSuffix(DepthUnit);

    // --- Editable Preset Metadata & Trajectory Controls ---
    public string ActivePresetName
    {
        get => ActivePreset.Name;
        set { if (ActivePreset.Name == value) return; ActivePreset.Name = value; OnPropertyChanged(); }
    }

    public string ActivePresetField
    {
        get => ActivePreset.FieldName;
        set { if (ActivePreset.FieldName == value) return; ActivePreset.FieldName = value; OnPropertyChanged(); }
    }

    public FlowDirectionMode ActiveFlowDirection
    {
        get => ActivePreset.FlowDirection;
        set { if (ActivePreset.FlowDirection == value) return; ActivePreset.FlowDirection = value; OnPropertyChanged(); RefreshTelemetryAndScene(); }
    }

    public double HorizontalLateralMeters
    {
        get => ActivePreset.IsHorizontal && ActivePreset.Trajectory.Count >= 2
            ? Math.Round(ActivePreset.Trajectory[^1].HorizontalDisplacementMeters, 0)
            : 0.0;
        set
        {
            double lateral = Math.Clamp(value, 0.0, 1200.0);
            if (lateral < 50.0)
            {
                ActivePreset.IsHorizontal = false;
                ActivePreset.Trajectory.Clear();
            }
            else
            {
                ActivePreset.IsHorizontal = true;
                double td = Math.Max(400.0, ActivePreset.TotalDepthMeters);
                double kop = Math.Round(td * 0.45, 0);
                double tvd = Math.Round(td * 0.62, 0);
                double heelMd = Math.Round(kop + (tvd - kop) * 1.45, 0);
                double newTd = Math.Round(heelMd + lateral, 0);
                ActivePreset.TotalDepthMeters = newTd;
                ActivePreset.Trajectory =
                [
                    new(0, 0, 0),
                    new(kop, kop, 0),
                    new(Math.Round(kop + (heelMd - kop) * 0.45), Math.Round(kop + (tvd - kop) * 0.60), Math.Round(lateral * 0.12)),
                    new(heelMd, tvd, Math.Round(lateral * 0.30)),
                    new(newTd, tvd, lateral)
                ];
            }
            OnPropertyChanged();
            OnPropertyChanged(nameof(TotalDepthDisplay));
            RefreshTelemetryAndScene();
        }
    }

    // --- Reservoir & Diffusivity Bindings ---
    public ReservoirRockType SelectedRockType
    {
        get => ActivePreset.Reservoir.RockType;
        set { if (ActivePreset.Reservoir.RockType == value) return; ActivePreset.Reservoir.RockType = value; OnPropertyChanged(); RefreshTelemetryAndScene(); }
    }

    public double PorosityPercent
    {
        get => ActivePreset.Reservoir.PorosityPercent;
        set
        {
            double clamped = Math.Round(Math.Clamp(value, 1.0, 40.0), 1);
            if (Math.Abs(ActivePreset.Reservoir.PorosityPercent - clamped) < 0.05) return;
            ActivePreset.Reservoir.PorosityPercent = clamped;
            OnPropertyChanged();
            RefreshTelemetryAndScene();
        }
    }

    public double PermeabilityMd
    {
        get => ActivePreset.Reservoir.PermeabilityMd;
        set
        {
            double clamped = Math.Round(Math.Clamp(value, 0.5, 3000.0), 1);
            if (Math.Abs(ActivePreset.Reservoir.PermeabilityMd - clamped) < 0.05) return;
            ActivePreset.Reservoir.PermeabilityMd = clamped;
            OnPropertyChanged();
            RefreshTelemetryAndScene();
        }
    }

    public double ViscosityCp
    {
        get => ActivePreset.Reservoir.ViscosityCp;
        set
        {
            double clamped = Math.Round(Math.Clamp(value, 0.02, 50.0), 2);
            if (Math.Abs(ActivePreset.Reservoir.ViscosityCp - clamped) < 0.01) return;
            ActivePreset.Reservoir.ViscosityCp = clamped;
            OnPropertyChanged();
            RefreshTelemetryAndScene();
        }
    }

    public double TotalCompressibilityMicroPsi
    {
        get => ActivePreset.Reservoir.TotalCompressibilityMicroPsi;
        set
        {
            double clamped = Math.Round(Math.Clamp(value, 3.0, 250.0), 1);
            if (Math.Abs(ActivePreset.Reservoir.TotalCompressibilityMicroPsi - clamped) < 0.1) return;
            ActivePreset.Reservoir.TotalCompressibilityMicroPsi = clamped;
            OnPropertyChanged();
            RefreshTelemetryAndScene();
        }
    }

    public double DiffusivityTimeHours
    {
        get => ActivePreset.Reservoir.DiffusivityTimeHours;
        set
        {
            double clamped = Math.Round(Math.Clamp(value, 1.0, 720.0), 0);
            if (Math.Abs(ActivePreset.Reservoir.DiffusivityTimeHours - clamped) < 0.5) return;
            ActivePreset.Reservoir.DiffusivityTimeHours = clamped;
            OnPropertyChanged();
            RefreshTelemetryAndScene();
        }
    }

    public double ReservoirPressurePsi
    {
        get => ActivePreset.Reservoir.ReservoirPressurePsi;
        set
        {
            double clamped = Math.Round(Math.Clamp(value, 300.0, 9000.0), 0);
            if (Math.Abs(ActivePreset.Reservoir.ReservoirPressurePsi - clamped) < 1.0) return;
            ActivePreset.Reservoir.ReservoirPressurePsi = clamped;
            OnPropertyChanged();
            RefreshTelemetryAndScene();
        }
    }

    public double FlowingBhpPsi
    {
        get => ActivePreset.Reservoir.FlowingBhpPsi;
        set
        {
            double clamped = Math.Round(Math.Clamp(value, 100.0, 8500.0), 0);
            if (Math.Abs(ActivePreset.Reservoir.FlowingBhpPsi - clamped) < 1.0) return;
            ActivePreset.Reservoir.FlowingBhpPsi = clamped;
            OnPropertyChanged();
            RefreshTelemetryAndScene();
        }
    }

    // --- Depth Scaling Bindings ---
    public double TotalDepthDisplay
    {
        get => UnitConverter.ToDisplayDepth(ActivePreset.TotalDepthMeters, DepthUnit);
        set
        {
            double newMeters = Math.Max(150.0, UnitConverter.FromDisplayDepth(value, DepthUnit));
            if (Math.Abs(ActivePreset.TotalDepthMeters - newMeters) < 0.01) return;

            double ratio = newMeters / Math.Max(1.0, ActivePreset.TotalDepthMeters);
            ActivePreset.TotalDepthMeters = newMeters;
            ActivePreset.ReservoirTopMeters *= ratio;
            ActivePreset.ReservoirBottomMeters *= ratio;

            foreach (var el in ActivePreset.Elements)
            {
                if (el.Category == ElementCategory.Wellhead) continue;
                el.TopDepthMeters = Math.Round(el.TopDepthMeters * ratio, 1);
                el.BottomDepthMeters = Math.Round(el.BottomDepthMeters * ratio, 1);
            }

            if (ActivePreset.Trajectory.Count > 1)
            {
                ActivePreset.Trajectory = ActivePreset.Trajectory
                    .Select(p => new WellTrajectoryPoint(
                        Math.Round(p.MeasuredDepthMeters * ratio, 1),
                        Math.Round(p.TrueVerticalDepthMeters * ratio, 1),
                        Math.Round(p.HorizontalDisplacementMeters * ratio, 1)))
                    .ToList();
            }

            foreach (var vm in Elements) vm.UpdateUnit(DepthUnit);
            OnPropertyChanged();
            OnPropertyChanged(nameof(ReservoirTopDisplay));
            OnPropertyChanged(nameof(ReservoirBottomDisplay));
            RefreshTelemetryAndScene();
        }
    }

    public double ReservoirTopDisplay
    {
        get => UnitConverter.ToDisplayDepth(ActivePreset.ReservoirTopMeters, DepthUnit);
        set { ActivePreset.ReservoirTopMeters = Math.Max(0, UnitConverter.FromDisplayDepth(value, DepthUnit)); OnPropertyChanged(); RefreshTelemetryAndScene(); }
    }

    public double ReservoirBottomDisplay
    {
        get => UnitConverter.ToDisplayDepth(ActivePreset.ReservoirBottomMeters, DepthUnit);
        set { ActivePreset.ReservoirBottomMeters = Math.Max(ActivePreset.ReservoirTopMeters + 5, UnitConverter.FromDisplayDepth(value, DepthUnit)); OnPropertyChanged(); RefreshTelemetryAndScene(); }
    }

    public MainViewModel()
    {
        foreach (var preset in IraqPresetCatalog.GetDefaultPresets())
            Presets.Add(preset);

        _activePreset = Presets[0];
        LoadPresetIntoWorkspace(_activePreset);
    }

    partial void OnActivePresetChanged(CompletionPreset value)
    {
        if (value is null) return;
        IsInfoPageOpen = false;
        LoadPresetIntoWorkspace(value);
        CameraPresetRequested?.Invoke("Isometric");
    }

    partial void OnSelectedElementChanged(CompletionElementViewModel? value) => SceneInvalidated?.Invoke();
    partial void OnCutawayEnabledChanged(bool value) => SceneInvalidated?.Invoke();
    partial void OnSmartScaleEnabledChanged(bool value) => SceneInvalidated?.Invoke();
    partial void OnShowAllLabelsChanged(bool value) => SceneInvalidated?.Invoke();
    partial void OnRadialMagnificationChanged(double value) => SceneInvalidated?.Invoke();
    partial void OnExplodedViewFactorChanged(double value) => SceneInvalidated?.Invoke();
    partial void OnAnimateFlowChanged(bool value) => SceneInvalidated?.Invoke();
    partial void OnShowDiffusivityWavesChanged(bool value) => SceneInvalidated?.Invoke();

    partial void OnIsDarkThemeChanged(bool value)
    {
        if (Application.Current is App app) app.SetTheme(value);
        SceneInvalidated?.Invoke();
    }

    partial void OnDepthUnitChanged(DepthUnit value)
    {
        foreach (var el in Elements) el.UpdateUnit(value);
        OnPropertyChanged(nameof(UnitLabel));
        OnPropertyChanged(nameof(TotalDepthDisplay));
        OnPropertyChanged(nameof(ReservoirTopDisplay));
        OnPropertyChanged(nameof(ReservoirBottomDisplay));
        SceneInvalidated?.Invoke();
    }

    public void SelectElementFrom3D(CompletionElement model)
    {
        var match = Elements.FirstOrDefault(e => ReferenceEquals(e.Model, model));
        if (match is not null)
        {
            SelectedElement = match;
            StatusBanner = $"Selected: {match.Name} ({match.DepthBadge})";
        }
    }

    private void LoadPresetIntoWorkspace(CompletionPreset preset)
    {
        Elements.Clear();
        foreach (var el in preset.Elements)
            Elements.Add(new CompletionElementViewModel(el, DepthUnit, RefreshTelemetryAndScene));

        SelectedElement = Elements.FirstOrDefault();
        OnPropertyChanged(nameof(ActivePresetName));
        OnPropertyChanged(nameof(ActivePresetField));
        OnPropertyChanged(nameof(ActiveFlowDirection));
        OnPropertyChanged(nameof(HorizontalLateralMeters));
        OnPropertyChanged(nameof(TotalDepthDisplay));
        OnPropertyChanged(nameof(ReservoirTopDisplay));
        OnPropertyChanged(nameof(ReservoirBottomDisplay));
        OnPropertyChanged(nameof(SelectedRockType));
        OnPropertyChanged(nameof(PorosityPercent));
        OnPropertyChanged(nameof(PermeabilityMd));
        OnPropertyChanged(nameof(ViscosityCp));
        OnPropertyChanged(nameof(TotalCompressibilityMicroPsi));
        OnPropertyChanged(nameof(DiffusivityTimeHours));
        OnPropertyChanged(nameof(ReservoirPressurePsi));
        OnPropertyChanged(nameof(FlowingBhpPsi));

        StatusBanner = $"Loaded: {preset.Name} ({preset.FieldName})";
        RefreshTelemetryAndScene();
    }

    private void RefreshTelemetryAndScene()
    {
        ValidationWarnings.Clear();
        foreach (var w in CompletionValidator.Validate(ActivePreset))
            ValidationWarnings.Add(w);
        Telemetry = ReservoirPhysicsEngine.ComputeTelemetry(ActivePreset);
        SceneInvalidated?.Invoke();
    }

    [RelayCommand] private void SetUnit(string unitName) => DepthUnit = string.Equals(unitName, "Feet", StringComparison.OrdinalIgnoreCase) ? DepthUnit.Feet : DepthUnit.Meters;
    [RelayCommand] private void ToggleTheme() => IsDarkTheme = !IsDarkTheme;
    [RelayCommand] private void OpenInfoPage() => IsInfoPageOpen = !IsInfoPageOpen;
    [RelayCommand] private void RequestCamera(string presetName) => CameraPresetRequested?.Invoke(presetName);

    [RelayCommand]
    private void FocusSelectedElement()
    {
        if (SelectedElement is not null) FocusElementRequested?.Invoke(SelectedElement.Model);
    }

    [RelayCommand]
    private void ApplySwatchColor(string hex)
    {
        if (SelectedElement is not null && !string.IsNullOrWhiteSpace(hex))
            SelectedElement.ColorHex = hex;
    }

    [RelayCommand]
    private void ResetAllColors()
    {
        foreach (var el in Elements) el.ResetColor();
        StatusBanner = "Restored default engineering colors.";
    }

    [RelayCommand]
    private void ShowAllElements()
    {
        foreach (var el in Elements) el.IsVisible = true;
    }

    [RelayCommand]
    private void StartNewCustomDesign()
    {
        var custom = IraqPresetCatalog.CreateBlankCustomTemplate();
        Presets.Add(custom);
        ActivePreset = custom;
        StatusBanner = "Created blank Custom Completion Design.";
    }

    [RelayCommand]
    private void CloneCurrentAsCustom()
    {
        var clone = ActivePreset.Clone($"{ActivePreset.ShortTitle} — Custom", markAsCustom: true);
        Presets.Add(clone);
        ActivePreset = clone;
        StatusBanner = $"Cloned '{clone.Name}' for custom editing.";
    }

    [RelayCommand]
    private void AddToolboxElement()
    {
        var el = CreateDefaultElementForKind(SelectedToolboxKind, ActivePreset.TotalDepthMeters);
        ActivePreset.Elements.Add(el);
        var vm = new CompletionElementViewModel(el, DepthUnit, RefreshTelemetryAndScene);
        Elements.Add(vm);
        SelectedElement = vm;
        StatusBanner = $"Added {el.Name}.";
        RefreshTelemetryAndScene();
    }

    [RelayCommand]
    private void DuplicateSelectedElement()
    {
        if (SelectedElement is null) return;
        var copy = SelectedElement.Model.Clone();
        copy.Name = $"{copy.Name} (Copy)";
        copy.TopDepthMeters += 25;
        copy.BottomDepthMeters += 25;
        ActivePreset.Elements.Add(copy);
        var vm = new CompletionElementViewModel(copy, DepthUnit, RefreshTelemetryAndScene);
        Elements.Add(vm);
        SelectedElement = vm;
        StatusBanner = $"Duplicated '{copy.Name}'.";
        RefreshTelemetryAndScene();
    }

    [RelayCommand]
    private void MoveSelectedElementUp()
    {
        if (SelectedElement is null) return;
        int idx = Elements.IndexOf(SelectedElement);
        if (idx <= 0) return;
        Elements.Move(idx, idx - 1);
        var m = ActivePreset.Elements[idx];
        ActivePreset.Elements.RemoveAt(idx);
        ActivePreset.Elements.Insert(idx - 1, m);
        SceneInvalidated?.Invoke();
    }

    [RelayCommand]
    private void MoveSelectedElementDown()
    {
        if (SelectedElement is null) return;
        int idx = Elements.IndexOf(SelectedElement);
        if (idx < 0 || idx >= Elements.Count - 1) return;
        Elements.Move(idx, idx + 1);
        var m = ActivePreset.Elements[idx];
        ActivePreset.Elements.RemoveAt(idx);
        ActivePreset.Elements.Insert(idx + 1, m);
        SceneInvalidated?.Invoke();
    }

    [RelayCommand]
    private void RemoveSelectedElement()
    {
        if (SelectedElement is null) return;
        string removedName = SelectedElement.Name;
        ActivePreset.Elements.Remove(SelectedElement.Model);
        Elements.Remove(SelectedElement);
        SelectedElement = Elements.FirstOrDefault();
        StatusBanner = $"Removed '{removedName}'.";
        RefreshTelemetryAndScene();
    }

    [RelayCommand]
    private void ExportPng()
    {
        string safeName = string.Join("_", ActivePreset.Name.Split(System.IO.Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        var dlg = new SaveFileDialog
        {
            Title = "Export Branded 4K Engineering Sheet (PNG)",
            Filter = "PNG Image (*.png)|*.png",
            FileName = $"{safeName}_{ActivePreset.TotalDepthMeters:0}m.png"
        };

        if (dlg.ShowDialog() == true)
            ExportPngRequested?.Invoke(dlg.FileName);
    }

    [RelayCommand]
    private void ExportCsvTally()
    {
        string safeName = string.Join("_", ActivePreset.Id.Split(System.IO.Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        var dlg = new SaveFileDialog
        {
            Title = "Export Tubular Tally Sheet (CSV for Excel)",
            Filter = "CSV File (*.csv)|*.csv",
            FileName = $"{safeName}_tally.csv"
        };

        if (dlg.ShowDialog() != true) return;
        try
        {
            string csv = ReservoirPhysicsEngine.BuildCsvTally(ActivePreset, DepthUnit);
            System.IO.File.WriteAllText(dlg.FileName, csv);
            StatusBanner = $"Exported CSV Tally: {System.IO.Path.GetFileName(dlg.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not export CSV tally:\n{ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private async Task SaveCustomJsonAsync()
    {
        var dlg = new SaveFileDialog
        {
            Title = "Save Completion Design Template (JSON)",
            Filter = "JSON Completion Template (*.json)|*.json",
            FileName = $"{ActivePreset.Id}.json"
        };

        if (dlg.ShowDialog() != true) return;
        try
        {
            await JsonCompletionStore.SaveAsync(dlg.FileName, ActivePreset);
            StatusBanner = $"Saved template: {System.IO.Path.GetFileName(dlg.FileName)}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not save completion template:\n{ex.Message}", "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private async Task LoadCustomJsonAsync()
    {
        var dlg = new OpenFileDialog
        {
            Title = "Load Completion Design Template (JSON)",
            Filter = "JSON Completion Template (*.json)|*.json"
        };

        if (dlg.ShowDialog() != true) return;
        try
        {
            var loaded = await JsonCompletionStore.LoadAsync(dlg.FileName);
            loaded.IsCustomDesign = true;
            Presets.Add(loaded);
            ActivePreset = loaded;
            StatusBanner = $"Loaded custom completion: {loaded.Name}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load completion template:\n{ex.Message}", "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static CompletionElement CreateDefaultElementForKind(CompletionElementKind kind, double td) => kind switch
    {
        CompletionElementKind.ChristmasTree => new() { Name = "Christmas Tree", Description = "Surface wellhead & valves", Category = ElementCategory.Wellhead, Kind = kind, TopDepthMeters = -35, BottomDepthMeters = 0, OuterDiameterInches = 18.0, InnerDiameterInches = 4.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
        CompletionElementKind.SurfaceCasing => new() { Name = "Surface Casing (13-3/8\")", Description = "13-3/8\" surface casing", Category = ElementCategory.Casing, Kind = kind, TopDepthMeters = 0, BottomDepthMeters = Math.Round(td * 0.22), OuterDiameterInches = 13.375, InnerDiameterInches = 12.415, ColorHex = "#475569", DefaultColorHex = "#475569", CutawayEligible = true },
        CompletionElementKind.IntermediateCasing => new() { Name = "Intermediate Casing (9-5/8\")", Description = "9-5/8\" intermediate casing", Category = ElementCategory.Casing, Kind = kind, TopDepthMeters = 0, BottomDepthMeters = Math.Round(td * 0.65), OuterDiameterInches = 9.625, InnerDiameterInches = 8.681, ColorHex = "#64748B", DefaultColorHex = "#64748B", CutawayEligible = true },
        CompletionElementKind.ProductionCasing => new() { Name = "Production Casing (7\")", Description = "7\" production casing", Category = ElementCategory.Casing, Kind = kind, TopDepthMeters = 0, BottomDepthMeters = Math.Round(td * 0.95), OuterDiameterInches = 7.0, InnerDiameterInches = 6.184, ColorHex = "#94A3B8", DefaultColorHex = "#94A3B8", CutawayEligible = true },
        CompletionElementKind.CementSheath => new() { Name = "Cement Sheath", Description = "Annular isolation cement", Category = ElementCategory.Cement, Kind = kind, TopDepthMeters = 0, BottomDepthMeters = Math.Round(td * 0.95), OuterDiameterInches = 8.5, InnerDiameterInches = 7.0, ColorHex = "#CBD5E1", DefaultColorHex = "#CBD5E1", Opacity = 0.85, CutawayEligible = true },
        CompletionElementKind.LinerHanger => new() { Name = "Liner Hanger", Description = "7\" x 4-1/2\" liner hanger", Category = ElementCategory.Liner, Kind = kind, TopDepthMeters = Math.Round(td * 0.78), BottomDepthMeters = Math.Round(td * 0.78) + 16, OuterDiameterInches = 6.1, InnerDiameterInches = 4.5, ColorHex = "#8B5CF6", DefaultColorHex = "#8B5CF6" },
        CompletionElementKind.ProductionLiner => new() { Name = "Production Liner (4-1/2\")", Description = "4-1/2\" cemented liner", Category = ElementCategory.Liner, Kind = kind, TopDepthMeters = Math.Round(td * 0.78), BottomDepthMeters = td, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#7C3AED", DefaultColorHex = "#7C3AED", CutawayEligible = true },
        CompletionElementKind.SlottedLiner => new() { Name = "Slotted Liner (4-1/2\")", Description = "4-1/2\" slotted production liner", Category = ElementCategory.Liner, Kind = kind, TopDepthMeters = Math.Round(td * 0.82), BottomDepthMeters = td, OuterDiameterInches = 4.5, InnerDiameterInches = 3.958, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
        CompletionElementKind.ProductionTubing => new() { Name = "Production Tubing (3-1/2\")", Description = "3-1/2\" production tubing", Category = ElementCategory.Tubing, Kind = kind, TopDepthMeters = 0, BottomDepthMeters = Math.Round(td * 0.86), OuterDiameterInches = 3.5, InnerDiameterInches = 2.992, ColorHex = "#F59E0B", DefaultColorHex = "#F59E0B" },
        CompletionElementKind.SecondaryTubing => new() { Name = "Secondary Tubing (2-3/8\")", Description = "Parallel dual-string short tubing", Category = ElementCategory.Tubing, Kind = kind, TopDepthMeters = 0, BottomDepthMeters = Math.Round(td * 0.72), OuterDiameterInches = 2.375, InnerDiameterInches = 1.995, RadialOffsetInches = 1.4, RadialOffsetAngleDeg = 180, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
        CompletionElementKind.BlastJoint => new() { Name = "Blast Joint", Description = "Thick-wall erosion shield sleeve", Category = ElementCategory.FlowControl, Kind = kind, TopDepthMeters = Math.Round(td * 0.70), BottomDepthMeters = Math.Round(td * 0.76), OuterDiameterInches = 4.1, InnerDiameterInches = 2.99, ColorHex = "#A855F7", DefaultColorHex = "#A855F7" },
        CompletionElementKind.ProductionPacker or CompletionElementKind.DualPacker or CompletionElementKind.SwellablePacker or CompletionElementKind.SumpPacker => new() { Name = $"{kind}", Description = "Downhole isolation packer", Category = ElementCategory.Packer, Kind = kind, TopDepthMeters = Math.Round(td * 0.82), BottomDepthMeters = Math.Round(td * 0.82) + 16, OuterDiameterInches = 6.1, InnerDiameterInches = 3.5, ColorHex = "#10B981", DefaultColorHex = "#10B981" },
        CompletionElementKind.SlidingSideDoor => new() { Name = "Sliding Side-Door (SSD)", Description = "Wireline circulation/zonal sleeve", Category = ElementCategory.FlowControl, Kind = kind, TopDepthMeters = Math.Round(td * 0.78), BottomDepthMeters = Math.Round(td * 0.78) + 15, OuterDiameterInches = 4.2, InnerDiameterInches = 2.99, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
        CompletionElementKind.LandingNipple => new() { Name = "Landing Nipple", Description = "Wireline plug/gauge profile nipple", Category = ElementCategory.FlowControl, Kind = kind, TopDepthMeters = Math.Round(td * 0.85), BottomDepthMeters = Math.Round(td * 0.85) + 10, OuterDiameterInches = 4.1, InnerDiameterInches = 2.81, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
        CompletionElementKind.SubsurfaceSafetyValve => new() { Name = "SCSSV Safety Valve", Description = "Fail-safe subsurface safety valve", Category = ElementCategory.FlowControl, Kind = kind, TopDepthMeters = 150, BottomDepthMeters = 175, OuterDiameterInches = 5.2, InnerDiameterInches = 3.0, ColorHex = "#EF4444", DefaultColorHex = "#EF4444" },
        CompletionElementKind.GasLiftMandrel => new() { Name = "Gas-Lift Mandrel (SPM)", Description = "Side-pocket gas-lift valve mandrel", Category = ElementCategory.ArtificialLift, Kind = kind, TopDepthMeters = Math.Round(td * 0.62), BottomDepthMeters = Math.Round(td * 0.62) + 20, OuterDiameterInches = 5.1, InnerDiameterInches = 2.99, ColorHex = "#38BDF8", DefaultColorHex = "#38BDF8" },
        CompletionElementKind.PerforationZone => new() { Name = "Perforation Zone", Description = "Shaped-charge radial perforations", Category = ElementCategory.Perforation, Kind = kind, TopDepthMeters = Math.Round(td * 0.88), BottomDepthMeters = Math.Round(td * 0.94), OuterDiameterInches = 14.5, InnerDiameterInches = 7.0, ColorHex = "#F97316", DefaultColorHex = "#F97316" },
        CompletionElementKind.WireWrappedScreen => new() { Name = "Wire-Wrapped Screen", Description = "12-ga stainless sand screen", Category = ElementCategory.SandControl, Kind = kind, TopDepthMeters = Math.Round(td * 0.88), BottomDepthMeters = Math.Round(td * 0.95), OuterDiameterInches = 4.2, InnerDiameterInches = 3.0, ColorHex = "#06B6D4", DefaultColorHex = "#06B6D4" },
        CompletionElementKind.GravelPack => new() { Name = "20/40 Gravel Pack", Description = "Annular quartz sand-control pack", Category = ElementCategory.SandControl, Kind = kind, TopDepthMeters = Math.Round(td * 0.87), BottomDepthMeters = Math.Round(td * 0.96), OuterDiameterInches = 6.1, InnerDiameterInches = 4.2, ColorHex = "#FDE047", DefaultColorHex = "#FDE047", Opacity = 0.72, CutawayEligible = true },
        CompletionElementKind.EspPump or CompletionElementKind.EspGasSeparator or CompletionElementKind.EspSeal or CompletionElementKind.EspMotor or CompletionElementKind.DownholeSensor => new() { Name = $"{kind}", Description = "ESP artificial-lift downhole module", Category = ElementCategory.ArtificialLift, Kind = kind, TopDepthMeters = Math.Round(td * 0.83), BottomDepthMeters = Math.Round(td * 0.87), OuterDiameterInches = 4.7, InnerDiameterInches = 0, ColorHex = "#3B82F6", DefaultColorHex = "#3B82F6" },
        CompletionElementKind.EspPowerCable => new() { Name = "ESP Power Cable", Description = "Armored 3-phase power cable", Category = ElementCategory.ArtificialLift, Kind = kind, TopDepthMeters = 0, BottomDepthMeters = Math.Round(td * 0.85), OuterDiameterInches = 0.85, InnerDiameterInches = 0, RadialOffsetInches = 2.25, RadialOffsetAngleDeg = 45, ColorHex = "#FACC15", DefaultColorHex = "#FACC15" },
        _ => new() { Name = "Reservoir Formation", Description = "Hydrocarbon-bearing pay zone", Category = ElementCategory.Formation, Kind = kind, TopDepthMeters = Math.Round(td * 0.87), BottomDepthMeters = Math.Round(td * 0.96), OuterDiameterInches = 22.0, InnerDiameterInches = 8.5, ColorHex = "#D97706", DefaultColorHex = "#D97706", Opacity = 0.48, CutawayEligible = true }
    };
}
