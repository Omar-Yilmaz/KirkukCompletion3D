using System.IO;
using System.Windows.Media.Imaging;

namespace KirkukCompletion3D.App.Services;

/// <summary>
/// Safely loads institutional logos (uok_logo.png, coe_logo.png, mjlis.png)
/// from either the executable directory or the Assets/ subdirectory without crashing if absent.
/// </summary>
public static class AssetLoader
{
    public static BitmapImage? TryLoadLogo(string fileName)
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string[] candidates =
        [
            Path.Combine(baseDir, fileName),
            Path.Combine(baseDir, "Assets", fileName),
            Path.Combine(Environment.CurrentDirectory, fileName),
            Path.Combine(Environment.CurrentDirectory, "Assets", fileName)
        ];

        foreach (string path in candidates)
        {
            if (!File.Exists(path)) continue;
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch (Exception ex) when (ex is IOException or NotSupportedException or UriFormatException)
            {
                System.Diagnostics.Debug.WriteLine($"[AssetLoader] Failed to load '{path}': {ex.Message}");
            }
        }

        return null;
    }
}
