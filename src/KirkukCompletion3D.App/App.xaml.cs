using System.Windows;

namespace KirkukCompletion3D.App;

public partial class App : Application
{
    private bool _isDarkTheme = true;

    public void SetTheme(bool darkTheme)
    {
        if (_isDarkTheme == darkTheme) return;
        _isDarkTheme = darkTheme;

        var targetUri = new Uri(
            darkTheme ? "Resources/DarkTheme.xaml" : "Resources/LightTheme.xaml",
            UriKind.Relative);

        var merged = Resources.MergedDictionaries;
        if (merged.Count > 0)
        {
            merged[0] = new ResourceDictionary { Source = targetUri };
        }
    }
}
