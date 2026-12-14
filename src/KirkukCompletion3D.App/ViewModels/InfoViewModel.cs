using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using KirkukCompletion3D.App.Services;

namespace KirkukCompletion3D.App.ViewModels;

public sealed partial class InfoViewModel : ObservableObject
{
    public BitmapImage? UniversityLogo { get; }
    public BitmapImage? CollegeLogo { get; }
    public BitmapImage? MajlisLogo { get; }

    public bool HasUniversityLogo => UniversityLogo is not null;
    public bool HasCollegeLogo => CollegeLogo is not null;
    public bool HasMajlisLogo => MajlisLogo is not null;

    public string UniversityName => "University of Kirkuk";
    public string CollegeName => "College of Engineering — Petroleum Engineering Department";
    public string PresentedTo => "Dr. Faaiz Hadi";

    public IReadOnlyList<string> Developers { get; } =
    [
        "Bilal Rabah Sulaiman",
        "Omar Yilmaz",
        "Ahmed Al-Fateh"
    ];

    public IReadOnlyList<string> Students { get; } =
    [
        "Tasneem Alhadidy",
        "Yara Ahmed",
        "Salawat Ayad",
        "Ali ABdul-Hussaein"
    ];

    public string AppSummary =>
        "Interactive 3D Well Completion Visualizer & Custom Completion Designer tailored for Kirkuk and Iraqi oilfield completion case studies (Baba, Avanah, Khurmala, Khabaz, Bai Hassan, Jambour, Kor Mor, Tawke, Rumaila, and Zubair).";

    public InfoViewModel()
    {
        UniversityLogo = AssetLoader.TryLoadLogo("uok_logo.png");
        CollegeLogo = AssetLoader.TryLoadLogo("coe_logo.png");
        MajlisLogo = AssetLoader.TryLoadLogo("mjlis.png");
    }
}
