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
        public static Vms.Core.Services.IPlaybackService PlaybackService { get; } = new Vms.SdkAdapter.Services.PlaybackStreamService(DeviceService);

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
            System.Diagnostics.Debug.WriteLine("[App] Configured TRUE Remote mode (Using WebSockets via Cloud Gateway / Render).");
        }

        public static void EnableLocalServices()
        {
            ServiceLocator.LiveService = LiveService;
            ServiceLocator.PlaybackService = PlaybackService;
            System.Diagnostics.Debug.WriteLine("[App] Switched to LOCAL services.");
        }

        private static void SafeLog(string message)
        {
            try
            {
                var logDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ColorOnVms", "Logs");
                if (!System.IO.Directory.Exists(logDir))
                {
                    System.IO.Directory.CreateDirectory(logDir);
                }
                var logPath = System.IO.Path.Combine(logDir, "startup.log");
                System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}\n");
            }
            catch { }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            AppDomain.CurrentDomain.UnhandledException += (s, ev) =>
            {
                var ex = ev.ExceptionObject as Exception;
                SafeLog($"[UNHANDLED AppDomain] {DateTime.Now}: {ex}");
                MessageBox.Show($"Application Error: {ex?.Message}\n\n{ex}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            };

            this.DispatcherUnhandledException += (s, ev) =>
            {
                SafeLog($"[UNHANDLED Dispatcher] {DateTime.Now}: {ev.Exception}");
                MessageBox.Show($"Application UI Exception: {ev.Exception.Message}\n\n{ev.Exception}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                ev.Handled = true;
            };

            this.ShutdownMode = ShutdownMode.OnMainWindowClose;

            try {
                SafeLog("App Initializing...");
                System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.Default;
                
                SafeLog("Applying Theme...");
                try {
                    var settings = Vms.Desktop.Services.SettingsService.Instance.Current;
                    ApplyTheme(settings.Theme);
                } catch (Exception ex) {
                    SafeLog("Theme Apply Error: " + ex.ToString());
                }

                Vms.Desktop.Services.ApiService.EnsureBridgeRunning();

                SafeLog("Initializing SDK...");
                DeviceService.InitSdk();
                
                SafeLog("Creating MainWindow...");
                var window = new MainWindow();
                
                SafeLog("Showing MainWindow...");
                window.Show();
                
                SafeLog("App Ready.");
                base.OnStartup(e);
            } catch (Exception ex) {
                SafeLog("CRASH: " + ex.ToString());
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

                SafeLog($"ApplyTheme: themeName={themeName}");

                string themeUri = string.Equals(themeName, "Light", StringComparison.OrdinalIgnoreCase) 
                    ? "pack://application:,,,/Vms.Desktop;component/Resources/LightTheme.xaml" 
                    : "pack://application:,,,/Vms.Desktop;component/Resources/DarkTheme.xaml";

                SafeLog($"ApplyTheme: themeUri={themeUri}");

                var dicts = Application.Current.Resources.MergedDictionaries;
                
                SafeLog($"ApplyTheme BEFORE UPDATE: MergedDictionaries count={dicts.Count}");
                for (int i = 0; i < dicts.Count; i++)
                {
                    SafeLog($"  Dict {i}: Source={dicts[i].Source}");
                }

                var themeUriObj = new Uri(themeUri, UriKind.RelativeOrAbsolute);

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
                        SafeLog($"ApplyTheme: Theme {themeName} is already applied at index {themeIndex}. Skipping.");
                        return;
                    }
                    SafeLog($"ApplyTheme: Replacing theme dictionary at index {themeIndex}");
                    dicts[themeIndex] = new ResourceDictionary { Source = themeUriObj };
                }
                else
                {
                    SafeLog($"ApplyTheme: Inserting theme dictionary at index 0");
                    dicts.Insert(0, new ResourceDictionary { Source = themeUriObj });
                }

                SafeLog($"ApplyTheme AFTER UPDATE: MergedDictionaries count={dicts.Count}");
                for (int i = 0; i < dicts.Count; i++)
                {
                    SafeLog($"  Dict {i}: Source={dicts[i].Source}");
                }

                try
                {
                    var bgBrush = Application.Current.Resources["BgDarkBrush"] as System.Windows.Media.SolidColorBrush;
                    var textColor = Application.Current.Resources["TextPrimaryBrush"] as System.Windows.Media.SolidColorBrush;
                    SafeLog($"DIAGNOSTIC: BgDarkBrush Color={bgBrush?.Color}, TextPrimaryBrush Color={textColor?.Color}");
                }
                catch (Exception diagEx)
                {
                    SafeLog($"DIAGNOSTIC ERROR: {diagEx.Message}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying theme: {ex.Message}");
                SafeLog($"ApplyTheme Error: {ex}");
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
                SafeLog($"GetWindowsSystemTheme Error: {ex}");
            }
            return "Dark";
        }
    }
}
