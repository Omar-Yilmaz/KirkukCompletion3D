[CmdletBinding()]
param(
    [string]$AppProject = "src\KirkukCompletion3D.App\KirkukCompletion3D.App.csproj",
    [string]$AppVersion = "1.0.0",
    [string]$OutputRoot = "dist"
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Write-Step([string]$Message) {
    Write-Host ""
    Write-Host "==> $Message" -ForegroundColor Cyan
}

function Write-Utf8NoBom([string]$Path, [string]$Text) {
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($Path, $Text, $utf8NoBom)
}

$RepoRoot = (Get-Location).Path
$AppProjectFull = Join-Path $RepoRoot $AppProject

if (-not (Test-Path $AppProjectFull)) {
    $foundProj = Get-ChildItem -Path $RepoRoot -Filter "*.App.csproj" -Recurse | Select-Object -First 1
    if ($null -eq $foundProj) {
        throw "Could not find the WPF App .csproj file. Run this script from C:\Users\Bilal\Desktop\KirkukCompletion3D."
    }
    $AppProjectFull = $foundProj.FullName
}

$DistFull     = Join-Path $RepoRoot $OutputRoot
$PortableDir  = Join-Path $DistFull "Portable"
$TempDir      = Join-Path $RepoRoot "build_installer_temp"
$PayloadZip   = Join-Path $TempDir "payload.zip"

Write-Step "Cleaning previous build artifacts..."
if (Test-Path $PortableDir) { Remove-Item $PortableDir -Recurse -Force }
if (Test-Path $TempDir)     { Remove-Item $TempDir -Recurse -Force }
New-Item -ItemType Directory -Path $PortableDir -Force | Out-Null
New-Item -ItemType Directory -Path $TempDir -Force | Out-Null

Write-Step "Publishing standalone self-contained executable (win-x64)..."
& dotnet publish $AppProjectFull `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=none `
    -p:DebugSymbols=false `
    -o $PortableDir

if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed for $AppProjectFull."
}

$BuiltExe = Get-ChildItem -Path $PortableDir -Filter "*.exe" | Select-Object -First 1
if ($null -eq $BuiltExe) {
    throw "No .exe was produced in $PortableDir."
}
$ExeFileName = $BuiltExe.Name
Write-Host "    Built standalone executable: $ExeFileName" -ForegroundColor Green

$LogoCandidates = @(
    (Join-Path $PortableDir "mjlis.png"),
    (Join-Path $RepoRoot "mjlis.png"),
    (Join-Path (Split-Path $AppProjectFull -Parent) "mjlis.png"),
    (Join-Path (Split-Path $AppProjectFull -Parent) "Assets\mjlis.png")
)
$LogoSource = $LogoCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
$HasLogo = $false

if ($null -ne $LogoSource) {
    $TargetLogoInPortable = Join-Path $PortableDir "mjlis.png"
    if ($LogoSource -ne $TargetLogoInPortable) {
        Copy-Item $LogoSource $TargetLogoInPortable -Force
    }
    Copy-Item $LogoSource (Join-Path $TempDir "mjlis.png") -Force
    $HasLogo = $true
    Write-Host "    Bundled College Logo: $LogoSource" -ForegroundColor Green
} else {
    Write-Host "    Warning: mjlis.png not found. Setup Wizard will run without logo badge." -ForegroundColor Yellow
}

Write-Step "Packaging application payload into compressed archive..."
if (Test-Path $PayloadZip) { Remove-Item $PayloadZip -Force }
[System.IO.Compression.ZipFile]::CreateFromDirectory(
    $PortableDir,
    $PayloadZip,
    [System.IO.Compression.CompressionLevel]::Optimal,
    $false
)

Write-Step "Generating branded Windows Installation Wizard project..."

$LogoEmbedXml = ""
if ($HasLogo) {
    $LogoEmbedXml = '<EmbeddedResource Include="mjlis.png" LogicalName="mjlis.png" />'
}

$WizardCsproj = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>enable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <AssemblyName>KirkukCompletion3D_Setup</AssemblyName>
    <Product>Kirkuk Completion 3D Studio Installer</Product>
    <Company>University of Kirkuk - Petroleum Engineering Department</Company>
    <Version>$AppVersion</Version>
  </PropertyGroup>
  <ItemGroup>
    <EmbeddedResource Include="payload.zip" LogicalName="payload.zip" />
    $LogoEmbedXml
  </ItemGroup>
</Project>
"@

Write-Utf8NoBom (Join-Path $TempDir "KirkukCompletion3D.Setup.csproj") $WizardCsproj

$WizardProgramCs = @'
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace KirkukCompletion3D.Setup
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerWizardForm());
        }
    }

    public sealed class InstallerWizardForm : Form
    {
        private const string AppDisplayName = "Kirkuk Completion 3D Studio";
        private const string AppId = "KirkukCompletion3D";
        private const string MainExeName = "__MAIN_EXE_NAME__";
        private const string AppVersion = "__APP_VERSION__";

        private static readonly Color BgDark      = Color.FromArgb(11, 17, 32);
        private static readonly Color SidebarBg   = Color.FromArgb(15, 23, 42);
        private static readonly Color CardBg      = Color.FromArgb(19, 28, 49);
        private static readonly Color BorderCol   = Color.FromArgb(51, 65, 85);
        private static readonly Color AccentCyan  = Color.FromArgb(6, 182, 212);
        private static readonly Color AccentAmber = Color.FromArgb(245, 158, 11);
        private static readonly Color AccentGreen = Color.FromArgb(16, 185, 129);
        private static readonly Color TextPrimary = Color.FromArgb(248, 250, 252);
        private static readonly Color TextMuted   = Color.FromArgb(148, 163, 184);

        private int _step = 0;
        private readonly Panel _contentPanel;
        private readonly Button _btnBack;
        private readonly Button _btnNext;
        private readonly Button _btnCancel;
        private readonly Label[] _stepLabels = new Label[4];

        private readonly TextBox _txtInstallDir;
        private readonly CheckBox _chkDesktop;
        private readonly CheckBox _chkStartMenu;
        private readonly ProgressBar _progressBar;
        private readonly Label _lblInstallStatus;
        private readonly CheckBox _chkLaunchAfter;
        private string _installedExePath = string.Empty;

        public InstallerWizardForm()
        {
            Text = AppDisplayName + " - Setup Wizard";
            Size = new Size(820, 560);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgDark;
            ForeColor = TextPrimary;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 235,
                BackColor = SidebarBg,
                Padding = new Padding(20)
            };
            sidebar.Paint += (s, e) =>
            {
                using var pen = new Pen(BorderCol, 1);
                e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            };

            var picLogo = new PictureBox
            {
                Size = new Size(96, 96),
                Location = new Point(68, 26),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            TryLoadEmbeddedLogo(picLogo);
            sidebar.Controls.Add(picLogo);

            sidebar.Controls.Add(new Label
            {
                Text = "UNIVERSITY OF KIRKUK",
                ForeColor = AccentCyan,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(12, 132, 210, 20)
            });

            sidebar.Controls.Add(new Label
            {
                Text = "College of Engineering\nPetroleum Engineering Dept.",
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 8.5f),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(12, 154, 210, 36)
            });

            string[] stepTitles = { "1. Welcome & Credits", "2. Install Location", "3. Installing Files", "4. Complete" };
            for (int i = 0; i < 4; i++)
            {
                var lbl = new Label
                {
                    Text = stepTitles[i],
                    ForeColor = TextMuted,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                    Bounds = new Rectangle(24, 224 + i * 38, 190, 28),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                _stepLabels[i] = lbl;
                sidebar.Controls.Add(lbl);
            }

            sidebar.Controls.Add(new Label
            {
                Text = "Version " + AppVersion,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8f),
                Bounds = new Rectangle(24, 480, 180, 20)
            });

            var footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 68,
                BackColor = CardBg
            };
            footer.Paint += (s, e) =>
            {
                using var pen = new Pen(BorderCol, 1);
                e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };

            _btnCancel = MakeButton("Cancel", new Point(20, 16), 100, Color.FromArgb(30, 41, 59), TextMuted);
            _btnCancel.Click += (s, e) => Close();

            _btnBack = MakeButton("< Back", new Point(330, 16), 100, Color.FromArgb(30, 41, 59), TextPrimary);
            _btnBack.Click += (s, e) => { if (_step > 0) ShowStep(_step - 1); };

            _btnNext = MakeButton("Next >", new Point(442, 16), 120, AccentCyan, Color.FromArgb(11, 17, 32));
            _btnNext.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnNext.Click += OnNextClicked;

            footer.Controls.AddRange(new Control[] { _btnCancel, _btnBack, _btnNext });

            var rightHost = new Panel { Dock = DockStyle.Fill, BackColor = BgDark };
            _contentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(32, 28, 32, 20), BackColor = BgDark };
            rightHost.Controls.Add(_contentPanel);
            rightHost.Controls.Add(footer);

            Controls.Add(rightHost);
            Controls.Add(sidebar);

            string defaultDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Programs",
                AppId);

            _txtInstallDir = new TextBox
            {
                Text = defaultDir,
                BackColor = CardBg,
                ForeColor = TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10f),
                Width = 390
            };

            _chkDesktop = new CheckBox
            {
                Text = "Create a Desktop shortcut",
                Checked = true,
                ForeColor = TextPrimary,
                AutoSize = true
            };

            _chkStartMenu = new CheckBox
            {
                Text = "Add to Windows Start Menu",
                Checked = true,
                ForeColor = TextPrimary,
                AutoSize = true
            };

            _progressBar = new ProgressBar
            {
                Width = 490,
                Height = 22,
                Style = ProgressBarStyle.Continuous
            };

            _lblInstallStatus = new Label
            {
                Text = "Preparing installation...",
                ForeColor = TextMuted,
                AutoSize = false,
                Width = 490,
                Height = 40
            };

            _chkLaunchAfter = new CheckBox
            {
                Text = "Launch " + AppDisplayName + " now",
                Checked = true,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                AutoSize = true
            };

            ShowStep(0);
        }

        private static Button MakeButton(string text, Point loc, int width, Color bg, Color fg)
        {
            var b = new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(width, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = fg,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = BorderCol;
            b.FlatAppearance.BorderSize = 1;
            return b;
        }

        private static void TryLoadEmbeddedLogo(PictureBox pic)
        {
            try
            {
                using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("mjlis.png");
                if (stream != null)
                {
                    pic.Image = Image.FromStream(stream);
                }
            }
            catch { }
        }

        private void ShowStep(int step)
        {
            _step = step;
            _contentPanel.Controls.Clear();

            for (int i = 0; i < 4; i++)
            {
                _stepLabels[i].ForeColor = i == step ? AccentCyan : (i < step ? AccentGreen : TextMuted);
                _stepLabels[i].Font = new Font("Segoe UI", 9.5f, i == step ? FontStyle.Bold : FontStyle.Regular);
            }

            if (step == 0) BuildWelcomeStep();
            else if (step == 1) BuildOptionsStep();
            else if (step == 2) BuildInstallingStep();
            else BuildFinishStep();
        }

        private void BuildWelcomeStep()
        {
            _btnBack.Enabled = false;
            _btnNext.Enabled = true;
            _btnNext.Text = "Next >";
            _btnCancel.Enabled = true;

            _contentPanel.Controls.Add(new Label
            {
                Text = "Welcome to " + AppDisplayName,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Bounds = new Rectangle(32, 24, 500, 38)
            });

            _contentPanel.Controls.Add(new Label
            {
                Text = "This wizard installs the 3D Well Completion Visualization & Custom Designer desktop application.",
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 10f),
                Bounds = new Rectangle(32, 68, 500, 44)
            });

            var creditCard = new Panel
            {
                BackColor = CardBg,
                Bounds = new Rectangle(32, 126, 500, 275),
                Padding = new Padding(18)
            };
            creditCard.Paint += (s, e) =>
            {
                using var pen = new Pen(BorderCol, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, creditCard.Width - 1, creditCard.Height - 1);
            };

            creditCard.Controls.Add(new Label
            {
                Text = "PRESENTED TO",
                ForeColor = AccentAmber,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Bounds = new Rectangle(18, 16, 460, 18)
            });
            creditCard.Controls.Add(new Label
            {
                Text = "Dr. Faaiz Hadi",
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Bounds = new Rectangle(18, 34, 460, 26)
            });

            creditCard.Controls.Add(new Label
            {
                Text = "SOFTWARE DEVELOPERS",
                ForeColor = AccentCyan,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Bounds = new Rectangle(18, 76, 460, 18)
            });
            creditCard.Controls.Add(new Label
            {
                Text = "Bilal Rabah Sulaiman   |   Omar Yilmaz",
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Bounds = new Rectangle(18, 96, 460, 24)
            });

            creditCard.Controls.Add(new Label
            {
                Text = "PROJECT STUDENTS",
                ForeColor = AccentGreen,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Bounds = new Rectangle(18, 136, 460, 18)
            });
            creditCard.Controls.Add(new Label
            {
                Text = "Yara Ahmed   |   Tasneem Alhadidy\nSalawat Ayad   |   Mohammed",
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 10f),
                Bounds = new Rectangle(18, 156, 460, 44)
            });

            creditCard.Controls.Add(new Label
            {
                Text = "University of Kirkuk - College of Engineering\nPetroleum Engineering Department",
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                Bounds = new Rectangle(18, 214, 460, 40)
            });

            _contentPanel.Controls.Add(creditCard);
        }

        private void BuildOptionsStep()
        {
            _btnBack.Enabled = true;
            _btnNext.Enabled = true;
            _btnNext.Text = "Install";
            _btnCancel.Enabled = true;

            _contentPanel.Controls.Add(new Label
            {
                Text = "Select Destination Folder",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Bounds = new Rectangle(32, 24, 500, 34)
            });

            _contentPanel.Controls.Add(new Label
            {
                Text = "Choose where " + AppDisplayName + " will be installed. No administrator privileges are required for the default location.",
                ForeColor = TextMuted,
                Bounds = new Rectangle(32, 64, 500, 42)
            });

            _contentPanel.Controls.Add(new Label
            {
                Text = "Installation Directory:",
                ForeColor = AccentCyan,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Bounds = new Rectangle(32, 124, 300, 22)
            });

            _txtInstallDir.Location = new Point(32, 150);
            _contentPanel.Controls.Add(_txtInstallDir);

            var btnBrowse = MakeButton("Browse...", new Point(432, 146), 100, CardBg, TextPrimary);
            btnBrowse.Click += (s, e) =>
            {
                using var fbd = new FolderBrowserDialog { SelectedPath = _txtInstallDir.Text };
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    _txtInstallDir.Text = Path.Combine(fbd.SelectedPath, AppId);
                }
            };
            _contentPanel.Controls.Add(btnBrowse);

            _contentPanel.Controls.Add(new Label
            {
                Text = "Shortcuts & Integration:",
                ForeColor = AccentCyan,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Bounds = new Rectangle(32, 214, 300, 22)
            });

            _chkDesktop.Location = new Point(34, 244);
            _chkStartMenu.Location = new Point(34, 276);
            _contentPanel.Controls.Add(_chkDesktop);
            _contentPanel.Controls.Add(_chkStartMenu);
        }

        private void BuildInstallingStep()
        {
            _btnBack.Enabled = false;
            _btnNext.Enabled = false;
            _btnCancel.Enabled = false;

            _contentPanel.Controls.Add(new Label
            {
                Text = "Installing " + AppDisplayName + "...",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Bounds = new Rectangle(32, 32, 500, 36)
            });

            _lblInstallStatus.Location = new Point(32, 92);
            _progressBar.Location = new Point(32, 142);
            _progressBar.Value = 0;

            _contentPanel.Controls.Add(_lblInstallStatus);
            _contentPanel.Controls.Add(_progressBar);

            _ = RunInstallAsync();
        }

        private void BuildFinishStep()
        {
            _btnBack.Enabled = false;
            _btnCancel.Enabled = false;
            _btnNext.Enabled = true;
            _btnNext.Text = "Finish";
            _btnNext.BackColor = AccentGreen;

            _contentPanel.Controls.Add(new Label
            {
                Text = "Installation Complete!",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = AccentGreen,
                Bounds = new Rectangle(32, 32, 500, 38)
            });

            _contentPanel.Controls.Add(new Label
            {
                Text = AppDisplayName + " has been successfully installed to:\n" + _txtInstallDir.Text,
                ForeColor = TextMuted,
                Font = new Font("Segoe UI", 10f),
                Bounds = new Rectangle(32, 84, 500, 56)
            });

            _chkLaunchAfter.Location = new Point(34, 164);
            _contentPanel.Controls.Add(_chkLaunchAfter);
        }

        private void OnNextClicked(object? sender, EventArgs e)
        {
            if (_step == 0) ShowStep(1);
            else if (_step == 1) ShowStep(2);
            else if (_step == 3)
            {
                if (_chkLaunchAfter.Checked && File.Exists(_installedExePath))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = _installedExePath,
                        WorkingDirectory = Path.GetDirectoryName(_installedExePath) ?? "",
                        UseShellExecute = true
                    });
                }
                Close();
            }
        }

        private async Task RunInstallAsync()
        {
            try
            {
                string targetDir = _txtInstallDir.Text.Trim();
                if (string.IsNullOrWhiteSpace(targetDir))
                    throw new InvalidOperationException("Please enter a valid installation directory.");

                Directory.CreateDirectory(targetDir);
                string fullTargetRoot = Path.GetFullPath(targetDir);

                await Task.Run(() =>
                {
                    using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip");
                    if (stream == null)
                        throw new InvalidOperationException("Embedded payload.zip was not found.");

                    using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
                    int total = Math.Max(1, archive.Entries.Count);
                    int current = 0;

                    foreach (var entry in archive.Entries)
                    {
                        current++;
                        string destPath = Path.GetFullPath(Path.Combine(fullTargetRoot, entry.FullName));
                        if (!destPath.StartsWith(fullTargetRoot, StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (string.IsNullOrEmpty(entry.Name))
                        {
                            Directory.CreateDirectory(destPath);
                        }
                        else
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
                            entry.ExtractToFile(destPath, overwrite: true);
                        }

                        int pct = Math.Min(85, (int)(current * 85.0 / total));
                        Invoke(new Action(() =>
                        {
                            _progressBar.Value = pct;
                            _lblInstallStatus.Text = "Extracting: " + entry.FullName;
                        }));
                    }
                });

                _installedExePath = Path.Combine(fullTargetRoot, MainExeName);

                _lblInstallStatus.Text = "Creating shortcuts and uninstaller...";
                _progressBar.Value = 92;

                string desktopShortcut = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    AppDisplayName + ".lnk");

                string startMenuFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                    AppDisplayName);
                string startMenuShortcut = Path.Combine(startMenuFolder, AppDisplayName + ".lnk");

                if (_chkDesktop.Checked)
                    CreateShortcut(desktopShortcut, _installedExePath, fullTargetRoot, AppDisplayName);

                if (_chkStartMenu.Checked)
                {
                    Directory.CreateDirectory(startMenuFolder);
                    CreateShortcut(startMenuShortcut, _installedExePath, fullTargetRoot, AppDisplayName);
                }

                string uninstallBat = Path.Combine(fullTargetRoot, "Uninstall.bat");
                CreateUninstallerAndRegistry(fullTargetRoot, uninstallBat, desktopShortcut, startMenuFolder);

                _progressBar.Value = 100;
                _lblInstallStatus.Text = "Finalizing setup...";
                await Task.Delay(250);
                ShowStep(3);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Installation failed:\n\n" + ex.Message, "Setup Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ShowStep(1);
            }
        }

        private static void CreateShortcut(string shortcutPath, string targetPath, string workingDir, string description)
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object? shell = Activator.CreateInstance(shellType);
            if (shell == null) return;
            object? shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
            if (shortcut == null) return;
            var scType = shortcut.GetType();
            scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
            scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDir });
            scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { description });
            scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath + ",0" });
            scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
        }

        private static void CreateUninstallerAndRegistry(
            string installDir, string uninstallBatPath, string desktopShortcut, string startMenuFolder)
        {
            string regKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\" + AppId;

            string bat =
                "@echo off\r\n" +
                "echo Uninstalling " + AppDisplayName + "...\r\n" +
                "if exist \"" + desktopShortcut + "\" del /f /q \"" + desktopShortcut + "\"\r\n" +
                "if exist \"" + startMenuFolder + "\" rd /s /q \"" + startMenuFolder + "\"\r\n" +
                "reg delete \"HKCU\\" + regKeyPath + "\" /f >nul 2>&1\r\n" +
                "start \"\" /b cmd /c \"ping 127.0.0.1 -n 2 >nul & rd /s /q \\\"" + installDir + "\\\"\"\r\n" +
                "exit\r\n";

            File.WriteAllText(uninstallBatPath, bat);

            using var key = Registry.CurrentUser.CreateSubKey(regKeyPath);
            if (key != null)
            {
                key.SetValue("DisplayName", AppDisplayName);
                key.SetValue("DisplayVersion", AppVersion);
                key.SetValue("Publisher", "University of Kirkuk - Petroleum Engineering Dept. (Bilal Rabah Sulaiman & Omar Yilmaz)");
                key.SetValue("InstallLocation", installDir);
                key.SetValue("DisplayIcon", Path.Combine(installDir, MainExeName));
                key.SetValue("UninstallString", "\"" + uninstallBatPath + "\"");
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }
    }
}
'@

$WizardProgramCs = $WizardProgramCs.Replace("__MAIN_EXE_NAME__", $ExeFileName).Replace("__APP_VERSION__", $AppVersion)
Write-Utf8NoBom (Join-Path $TempDir "Program.cs") $WizardProgramCs

Write-Step "Compiling standalone Setup Wizard (KirkukCompletion3D_Setup.exe)..."
$SetupOutDir = Join-Path $TempDir "setup_out"
& dotnet publish (Join-Path $TempDir "KirkukCompletion3D.Setup.csproj") `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=none `
    -p:DebugSymbols=false `
    -o $SetupOutDir

if ($LASTEXITCODE -ne 0) {
    throw "Failed to compile KirkukCompletion3D_Setup.exe."
}

$FinalSetupExe = Join-Path $DistFull "KirkukCompletion3D_Setup.exe"
Copy-Item (Join-Path $SetupOutDir "KirkukCompletion3D_Setup.exe") $FinalSetupExe -Force

Write-Step "Cleaning temporary build files..."
Remove-Item $TempDir -Recurse -Force

Write-Host ""
Write-Host "================================================================" -ForegroundColor Green
Write-Host " BUILD COMPLETE!" -ForegroundColor Green
Write-Host " 1) Portable Executable : $PortableDir\$ExeFileName" -ForegroundColor White
Write-Host " 2) Installation Wizard : $FinalSetupExe" -ForegroundColor White
Write-Host "================================================================" -ForegroundColor Green