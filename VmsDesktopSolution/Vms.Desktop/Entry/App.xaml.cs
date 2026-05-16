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
            // Swap global service implementations
            ServiceLocator.LiveService = new Vms.Desktop.Wan.RemoteLiveService(api);
            ServiceLocator.PlaybackService = new Vms.Desktop.Wan.RemotePlaybackService(api);
            System.Diagnostics.Debug.WriteLine("[App] Switched to REMOTE services.");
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
                
                EnsureBridgeRunning();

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

        private void EnsureBridgeRunning()
        {
            try
            {
                var processes = System.Diagnostics.Process.GetProcessesByName("TvtBridge");
                if (processes.Length == 0)
                {
                    string bridgePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TvtBridge.exe");
                    if (System.IO.File.Exists(bridgePath))
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = bridgePath,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        });
                        System.IO.File.AppendAllText("startup.log", "Started TvtBridge process.\n");
                    }
                    else
                    {
                        System.IO.File.AppendAllText("startup.log", "TvtBridge.exe not found at " + bridgePath + "\n");
                    }
                }
                else
                {
                    System.IO.File.AppendAllText("startup.log", "TvtBridge is already running.\n");
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("startup.log", "Failed to start bridge: " + ex.Message + "\n");
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            DeviceService.CleanupSdk();
            base.OnExit(e);
        }
    }
}
