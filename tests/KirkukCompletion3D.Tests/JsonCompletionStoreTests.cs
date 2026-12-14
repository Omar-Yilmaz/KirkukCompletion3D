using KirkukCompletion3D.Core.Services;
using Xunit;

namespace KirkukCompletion3D.Tests;

public sealed class JsonCompletionStoreTests
{
    [Fact]
    public async Task SaveAndLoad_RoundTripsPresetWithElementsAndTrajectory()
    {
        var original = IraqPresetCatalog.GetDefaultPresets().First(p => p.IsHorizontal);
        string tempPath = Path.Combine(Path.GetTempPath(), $"kirkuk_test_{Guid.NewGuid():N}.json");

        try
        {
            await JsonCompletionStore.SaveAsync(tempPath, original);
            var loaded = await JsonCompletionStore.LoadAsync(tempPath);

            Assert.Equal(original.Name, loaded.Name);
            Assert.Equal(original.TotalDepthMeters, loaded.TotalDepthMeters);
            Assert.Equal(original.Elements.Count, loaded.Elements.Count);
            Assert.Equal(original.Trajectory.Count, loaded.Trajectory.Count);
        }
        finally
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }
    }
}
