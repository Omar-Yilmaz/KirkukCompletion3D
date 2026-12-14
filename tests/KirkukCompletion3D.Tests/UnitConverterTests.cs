using KirkukCompletion3D.Core.Models;
using KirkukCompletion3D.Core.Services;
using Xunit;

namespace KirkukCompletion3D.Tests;

public sealed class UnitConverterTests
{
    [Fact]
    public void MetersToFeetAndBack_RoundTripsAccurately()
    {
        double meters = 1000.0;
        double feet = UnitConverter.ToDisplayDepth(meters, DepthUnit.Feet);
        Assert.InRange(feet, 3280.7, 3281.0);

        double backMeters = UnitConverter.FromDisplayDepth(feet, DepthUnit.Feet);
        Assert.InRange(backMeters, 999.9, 1000.1);
    }

    [Fact]
    public void FormatInterval_ProducesExpectedUnitSuffix()
    {
        string text = UnitConverter.FormatInterval(980, 1075, DepthUnit.Meters);
        Assert.Contains("980", text);
        Assert.Contains("1,075", text);
        Assert.EndsWith("m", text);
    }
}
