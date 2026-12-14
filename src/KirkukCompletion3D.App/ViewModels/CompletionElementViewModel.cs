using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;

namespace KirkukCompletion3D.App.ViewModels;

/// <summary>
/// Full power-user ViewModel for an individual 3D completion element:
/// RGB color sliders, hex color, opacity, visibility, label toggle, cutaway toggle,
/// depth/OD/ID, radial offset/angle, and dynamic kind switching.
/// </summary>
public sealed partial class CompletionElementViewModel : ObservableObject
{
    private readonly Action _onChanged;
    private DepthUnit _unit;

    public CompletionElement Model { get; }

    public CompletionElementViewModel(CompletionElement model, DepthUnit unit, Action onChanged)
    {
        Model = model;
        _unit = unit;
        _onChanged = onChanged;
    }

    public string Name
    {
        get => Model.Name;
        set { if (Model.Name == value) return; Model.Name = value; OnPropertyChanged(); _onChanged(); }
    }

    public string Description
    {
        get => Model.Description;
        set { if (Model.Description == value) return; Model.Description = value; OnPropertyChanged(); _onChanged(); }
    }

    public ElementCategory Category
    {
        get => Model.Category;
        set { if (Model.Category == value) return; Model.Category = value; OnPropertyChanged(); _onChanged(); }
    }

    public CompletionElementKind Kind
    {
        get => Model.Kind;
        set { if (Model.Kind == value) return; Model.Kind = value; OnPropertyChanged(); _onChanged(); }
    }

    public bool CutawayEligible
    {
        get => Model.CutawayEligible;
        set { if (Model.CutawayEligible == value) return; Model.CutawayEligible = value; OnPropertyChanged(); _onChanged(); }
    }

    public string ColorHex
    {
        get => Model.ColorHex;
        set
        {
            if (Model.ColorHex == value) return;
            Model.ColorHex = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ColorR));
            OnPropertyChanged(nameof(ColorG));
            OnPropertyChanged(nameof(ColorB));
            _onChanged();
        }
    }

    public byte ColorR
    {
        get => ParseColor().R;
        set { var c = ParseColor(); ColorHex = $"#{value:X2}{c.G:X2}{c.B:X2}"; }
    }

    public byte ColorG
    {
        get => ParseColor().G;
        set { var c = ParseColor(); ColorHex = $"#{c.R:X2}{value:X2}{c.B:X2}"; }
    }

    public byte ColorB
    {
        get => ParseColor().B;
        set { var c = ParseColor(); ColorHex = $"#{c.R:X2}{c.G:X2}{value:X2}"; }
    }

    public bool IsVisible
    {
        get => Model.IsVisible;
        set { if (Model.IsVisible == value) return; Model.IsVisible = value; OnPropertyChanged(); _onChanged(); }
    }

    public bool ShowLabel
    {
        get => Model.ShowLabel;
        set { if (Model.ShowLabel == value) return; Model.ShowLabel = value; OnPropertyChanged(); _onChanged(); }
    }

    public double Opacity
    {
        get => Model.Opacity;
        set
        {
            double clamped = Math.Clamp(value, 0.15, 1.0);
            if (Math.Abs(Model.Opacity - clamped) < 0.005) return;
            Model.Opacity = clamped;
            OnPropertyChanged();
            _onChanged();
        }
    }

    public double TopDepthDisplay
    {
        get => UnitConverter.ToDisplayDepth(Model.TopDepthMeters, _unit);
        set
        {
            Model.TopDepthMeters = UnitConverter.FromDisplayDepth(value, _unit);
            OnPropertyChanged();
            OnPropertyChanged(nameof(DepthBadge));
            _onChanged();
        }
    }

    public double BottomDepthDisplay
    {
        get => UnitConverter.ToDisplayDepth(Model.BottomDepthMeters, _unit);
        set
        {
            Model.BottomDepthMeters = UnitConverter.FromDisplayDepth(value, _unit);
            OnPropertyChanged();
            OnPropertyChanged(nameof(DepthBadge));
            _onChanged();
        }
    }

    public double OuterDiameterInches
    {
        get => Model.OuterDiameterInches;
        set
        {
            if (Math.Abs(Model.OuterDiameterInches - value) < 0.001) return;
            Model.OuterDiameterInches = Math.Max(0.1, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public double InnerDiameterInches
    {
        get => Model.InnerDiameterInches;
        set
        {
            if (Math.Abs(Model.InnerDiameterInches - value) < 0.001) return;
            Model.InnerDiameterInches = Math.Max(0.0, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public double RadialOffsetInches
    {
        get => Model.RadialOffsetInches;
        set
        {
            if (Math.Abs(Model.RadialOffsetInches - value) < 0.01) return;
            Model.RadialOffsetInches = Math.Clamp(value, 0.0, 12.0);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public double RadialOffsetAngleDeg
    {
        get => Model.RadialOffsetAngleDeg;
        set
        {
            if (Math.Abs(Model.RadialOffsetAngleDeg - value) < 0.5) return;
            Model.RadialOffsetAngleDeg = Math.Clamp(value, 0.0, 360.0);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public string DepthBadge => Model.Category == ElementCategory.Wellhead
        ? "Surface"
        : UnitConverter.FormatInterval(Model.TopDepthMeters, Model.BottomDepthMeters, _unit);

    public void ResetColor() => ColorHex = Model.DefaultColorHex;

    public void UpdateUnit(DepthUnit newUnit)
    {
        _unit = newUnit;
        OnPropertyChanged(nameof(TopDepthDisplay));
        OnPropertyChanged(nameof(BottomDepthDisplay));
        OnPropertyChanged(nameof(DepthBadge));
    }

    private Color ParseColor()
    {
        try { return (Color)ColorConverter.ConvertFromString(Model.ColorHex); }
        catch (FormatException) { return Colors.SteelBlue; }
    }
}
