using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Application = System.Windows.Application;

namespace Vms.Desktop.Entry
{
    public partial class App : System.Windows.Application
    {
        public static Vms.Core.Services.IDeviceService DeviceService { get; } = new Vms.SdkAdapter.Services.TvtDeviceService();
        public static Vms.Core.Services.IOnvifService OnvifService { get; } = new Vms.SdkAdapter.Services.GenericOnvifService();
        public static Vms.Core.Services.IIpCameraProbeService ProbeService { get; } = new Vms.SdkAdapter.Services.IpCameraProbeService();
        public static Vms.Core.Services.ILiveService LiveService { get; } = new Vms.SdkAdapter.Unified.FinalUnifiedLiveService(OnvifService, DeviceService);
        public static Vms.Core.Services.IPlaybackService PlaybackService { get; } = new Vms.SdkAdapter.Services.PlaybackStreamService();

        public App()
        {
            ServiceLocator.DeviceService = DeviceService;
            ServiceLocator.OnvifService = OnvifService;
            ServiceLocator.ProbeService = ProbeService;
            ServiceLocator.LiveService = LiveService;
            ServiceLocator.PlaybackService = PlaybackService;
        }

        public static void EnableRemoteServices(Vms.Desktop.Services.ApiService api)
        {
            ServiceLocator.LiveService = new Vms.Desktop.Wan.RemoteLiveService(api);
            ServiceLocator.PlaybackService = new Vms.Desktop.Wan.RemotePlaybackService(api);
            System.Diagnostics.Debug.WriteLine("[App] Configured TRUE Remote mode (Using WebSockets via AWS Gateway).");
        }

        public static void EnableLocalServices()
        {
            ServiceLocator.LiveService = LiveService;
            ServiceLocator.PlaybackService = PlaybackService;
            System.Diagnostics.Debug.WriteLine("[App] Switched to LOCAL services.");
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            try {
                System.IO.File.WriteAllText("startup.log", "App Initializing...\n");
                System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
                
                System.IO.File.AppendAllText("startup.log", "Applying Theme...\n");
                try {
                    var settings = Vms.Desktop.Services.SettingsService.Instance.Current;
                    ApplyTheme(settings.Theme);
                } catch (Exception ex) {
                    System.IO.File.AppendAllText("startup.log", "Theme Apply Error: " + ex.ToString() + "\n");
                }

                Vms.Desktop.Services.ApiService.EnsureBridgeRunning();

                System.IO.File.AppendAllText("startup.log", "Initializing SDK...\n");
                DeviceService.InitSdk();
                
                System.IO.File.AppendAllText("startup.log", "Creating MainWindow...\n");
                var window = new MainWindow();
                
                System.IO.File.AppendAllText("startup.log", "Showing MainWindow...\n");
                window.Show();
                
                System.IO.File.AppendAllText("startup.log", "App Ready.\n");
                base.OnStartup(e);
            } catch (Exception ex) {
                System.IO.File.AppendAllText("startup.log", "CRASH: " + ex.ToString() + "\n");
                MessageBox.Show("Startup Crash: " + ex.Message);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            DeviceService.CleanupSdk();
            base.OnExit(e);
        }

        public static void ApplyTheme(string themeName)
        {
            try
            {
                if (string.IsNullOrEmpty(themeName))
                {
                    themeName = "Dark";
                }

                if (string.Equals(themeName, "System", StringComparison.OrdinalIgnoreCase))
                {
                    themeName = GetWindowsSystemTheme();
                }

                System.IO.File.AppendAllText("startup.log", $"ApplyTheme: themeName={themeName}\n");

                string themeUri = string.Equals(themeName, "Light", StringComparison.OrdinalIgnoreCase) 
                    ? "pack://application:,,,/Vms.Desktop;component/Resources/LightTheme.xaml" 
                    : "pack://application:,,,/Vms.Desktop;component/Resources/DarkTheme.xaml";

                System.IO.File.AppendAllText("startup.log", $"ApplyTheme: themeUri={themeUri}\n");

                var dicts = Application.Current.Resources.MergedDictionaries;
                
                System.IO.File.AppendAllText("startup.log", $"ApplyTheme BEFORE UPDATE: MergedDictionaries count={dicts.Count}\n");
                for (int i = 0; i < dicts.Count; i++)
                {
                    System.IO.File.AppendAllText("startup.log", $"  Dict {i}: Source={dicts[i].Source}\n");
                }

                var themeUriObj = new Uri(themeUri, UriKind.RelativeOrAbsolute);

                // Find if we already have a theme dictionary loaded.
                // We identify the theme dictionary by checking if its Source contains "LightTheme" or "DarkTheme".
                int themeIndex = -1;
                for (int i = 0; i < dicts.Count; i++)
                {
                    var src = dicts[i].Source?.OriginalString;
                    if (src != null && (src.Contains("LightTheme.xaml") || src.Contains("DarkTheme.xaml")))
                    {
                        themeIndex = i;
                        break;
                    }
                }

                if (themeIndex >= 0)
                {
                    if (dicts[themeIndex].Source != null && 
                        (dicts[themeIndex].Source == themeUriObj || 
                         dicts[themeIndex].Source.OriginalString.Equals(themeUri, StringComparison.OrdinalIgnoreCase) ||
                         dicts[themeIndex].Source.OriginalString.EndsWith(themeUri.Split('/').Last(), StringComparison.OrdinalIgnoreCase)))
                    {
                        System.IO.File.AppendAllText("startup.log", $"ApplyTheme: Theme {themeName} is already applied at index {themeIndex}. Skipping.\n");
                        return;
                    }
                    System.IO.File.AppendAllText("startup.log", $"ApplyTheme: Replacing theme dictionary at index {themeIndex}\n");
                    dicts[themeIndex] = new ResourceDictionary { Source = themeUriObj };
                }
                else
                {
                    System.IO.File.AppendAllText("startup.log", $"ApplyTheme: Inserting theme dictionary at index 0\n");
                    dicts.Insert(0, new ResourceDictionary { Source = themeUriObj });
                }

                System.IO.File.AppendAllText("startup.log", $"ApplyTheme AFTER UPDATE: MergedDictionaries count={dicts.Count}\n");
                for (int i = 0; i < dicts.Count; i++)
                {
                    System.IO.File.AppendAllText("startup.log", $"  Dict {i}: Source={dicts[i].Source}\n");
                }

                try
                {
                    var bgBrush = Application.Current.Resources["BgDarkBrush"] as System.Windows.Media.SolidColorBrush;
                    var textColor = Application.Current.Resources["TextPrimaryBrush"] as System.Windows.Media.SolidColorBrush;
                    System.IO.File.AppendAllText("startup.log", $"DIAGNOSTIC: BgDarkBrush Color={bgBrush?.Color}, TextPrimaryBrush Color={textColor?.Color}\n");
                }
                catch (Exception diagEx)
                {
                    System.IO.File.AppendAllText("startup.log", $"DIAGNOSTIC ERROR: {diagEx.Message}\n");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying theme: {ex.Message}");
                try
                {
                    System.IO.File.AppendAllText("startup.log", $"ApplyTheme Error: {ex}\n");
                }
                catch { }
            }
        }

        private static string GetWindowsSystemTheme()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var value = key?.GetValue("AppsUseLightTheme");
                    if (value != null && (int)value == 1)
                    {
                        return "Light";
                    }
                }
            }
            catch (Exception ex)
            {
                try
                {
                    System.IO.File.AppendAllText("startup.log", $"GetWindowsSystemTheme Error: {ex}\n");
                }
                catch { }
            }
            return "Dark";
        }
    }
}
