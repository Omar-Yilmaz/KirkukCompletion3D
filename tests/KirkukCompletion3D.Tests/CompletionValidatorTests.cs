using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;
using Xunit;

namespace KirkukCompletion3D.Tests;

public sealed class CompletionValidatorTests
{
    [Fact]
    public void All12IraqiPresets_HaveZeroErrors()
    {
        var presets = IraqPresetCatalog.GetDefaultPresets();
        Assert.Equal(12, presets.Count);

        foreach (var preset in presets)
        {
            var warnings = CompletionValidator.Validate(preset);
            Assert.DoesNotContain(warnings, w => w.Severity == ValidationSeverity.Error);
        }
    }

    [Fact]
    public void TubingLargerThanCasingId_TriggersClearanceError()
    {
        var custom = IraqPresetCatalog.CreateBlankCustomTemplate();
        var tubing = custom.Elements.First(e => e.Category == ElementCategory.Tubing);
        tubing.OuterDiameterInches = 7.5; // Exceeds 7" casing ID (6.184")

        var warnings = CompletionValidator.Validate(custom);
        Assert.Contains(warnings, w => w.Code == "CLEARANCE_TUBING_CASING" && w.Severity == ValidationSeverity.Error);
    }

    [Fact]
    public void InvertedElementDepth_TriggersDepthError()
    {
        var custom = IraqPresetCatalog.CreateBlankCustomTemplate();
        var packer = custom.Elements.First(e => e.Category == ElementCategory.Packer);
        packer.TopDepthMeters = 1350;
        packer.BottomDepthMeters = 1300;

        var warnings = CompletionValidator.Validate(custom);
        Assert.Contains(warnings, w => w.Code == "DEPTH_INVERTED" && w.Severity == ValidationSeverity.Error);
    }
}
