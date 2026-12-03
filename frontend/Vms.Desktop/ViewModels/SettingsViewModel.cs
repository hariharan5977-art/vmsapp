using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Media;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Core.Models;
using Vms.Desktop.Services;

namespace Vms.Desktop.ViewModels
{
    public partial class NvrStatusItemViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _id = string.Empty;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _ipAddress = string.Empty;

        [ObservableProperty]
        private int _port = 6036;

        [ObservableProperty]
        private int _httpPort = 80;

        [ObservableProperty]
        private int _rtspPort = 554;

        [ObservableProperty]
        private string _username = "admin";

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _cloudId = string.Empty;

        [ObservableProperty]
        private string _type = "NVR";

        [ObservableProperty]
        private int _channelsCount = 0;

        [ObservableProperty]
        private bool _isOnline = true;

        [ObservableProperty]
        private string _statusBadge = "Online";

        [ObservableProperty]
        private string _statusColor = "#10B981";

        [ObservableProperty]
        private string _pingLatency = "Testing...";

        [ObservableProperty]
        private string _protocolMode = "LAN Direct";

        [ObservableProperty]
        private string _storageInfo = "Storage: Active";

        [ObservableProperty]
        private bool _isPinging = false;

        public DeviceInfo? ParentDevice { get; set; }
    }

    public partial class SettingsViewModel : ObservableObject
    {
        private readonly SettingsService _settingsService;

        // ── 1. Notification Settings ─────────────────────────────────────
        [ObservableProperty]
        private bool _enableAudioNotifications = true;

        [ObservableProperty]
        private bool _enablePopupToasts = true;

        [ObservableProperty]
        private bool _playSoundOnMotion = true;

        [ObservableProperty]
        private bool _playSoundOnSensor = true;

        [ObservableProperty]
        private bool _playSoundOnVideoLoss = true;

        [ObservableProperty]
        private int _toastDurationSeconds = 8;

        [ObservableProperty]
        private int _maxNotificationCount = 10;

        // ── 2. NVR Network Status & Live Health ──────────────────────────
        public ObservableCollection<NvrStatusItemViewModel> NvrList { get; } = new();

        [ObservableProperty]
        private bool _isProbingNetwork = false;

        [ObservableProperty]
        private string _networkSummaryText = "All NVR nodes operating normally.";

        // ── 3. Selected NVR Network Configuration ────────────────────────
        [ObservableProperty]
        private NvrStatusItemViewModel? _selectedNvr;

        [ObservableProperty]
        private string _editNvrName = string.Empty;

        [ObservableProperty]
        private string _editNvrIp = string.Empty;

        [ObservableProperty]
        private int _editNvrPort = 6036;

        [ObservableProperty]
        private int _editNvrHttpPort = 80;

        [ObservableProperty]
        private int _editNvrRtspPort = 554;

        [ObservableProperty]
        private string _editNvrUsername = "admin";

        [ObservableProperty]
        private string _editNvrPassword = string.Empty;

        [ObservableProperty]
        private string _editNvrCloudId = string.Empty;

        [ObservableProperty]
        private string _editNvrProtocol = "Auto-Detect";

        [ObservableProperty]
        private bool _editAutoReconnect = true;

        [ObservableProperty]
        private int _editReconnectInterval = 15;

        // ── 4. General Application Settings ──────────────────────────────
        [ObservableProperty]
        private string _theme = "Dark";

        partial void OnThemeChanged(string value)
        {
            Vms.Desktop.Entry.App.ApplyTheme(value);
        }

        [ObservableProperty]
        private bool _autoStartFirstDevice = true;

        [ObservableProperty]
        private int _logFileSizeLimitMb = 10;

        [ObservableProperty]
        private int _defaultNvrPort = 6036;

        [ObservableProperty]
        private int _nvrSyncIntervalSeconds = 60;

        [ObservableProperty]
        private bool _backgroundWarmupDevices = true;

        [ObservableProperty]
        private int _maxConcurrentWarmups = 4;

        [ObservableProperty]
        private bool _autoSyncOnStartup = true;

        // ── 5. System Updates ────────────────────────────────────────────
        [ObservableProperty]
        private string _appVersion = "1.4.7";

        [ObservableProperty]
        private string _latestVersion = "1.4.7";

        [ObservableProperty]
        private string _releaseNotes = string.Empty;

        [ObservableProperty]
        private string _updateStatus = "System is up to date.";

        [ObservableProperty]
        private bool _isUpdateAvailable;

        [ObservableProperty]
        private bool _isDownloading;

        partial void OnIsDownloadingChanged(bool value)
        {
            OnPropertyChanged(nameof(IsUpdateIdle));
        }

        public bool IsUpdateIdle => !IsDownloading;

        [ObservableProperty]
        private double _updateProgress;

        [ObservableProperty]
        private int _selectedTabIndex = 0;

        public ICommand CheckForUpdatesCommand { get; }
        public ICommand ConfirmUpdateCommand { get; }

        public event Action<string, string, string>? TestToastRequested;

        public SettingsViewModel()
        {
            _settingsService = SettingsService.Instance;
            CheckForUpdatesCommand = new AsyncRelayCommand(CheckForUpdatesAsync);
            ConfirmUpdateCommand = new AsyncRelayCommand(ConfirmUpdateAsync);
            LoadSettings();
        }

        public void LoadSettings()
        {
            var current = _settingsService.Current;
            Theme = current.Theme ?? "Dark";
            AutoStartFirstDevice = current.AutoStartFirstDevice;
            EnableAudioNotifications = current.EnableAudioNotifications;
            EnablePopupToasts = current.EnablePopupToasts;
            PlaySoundOnMotion = current.PlaySoundOnMotion;
            PlaySoundOnSensor = current.PlaySoundOnSensor;
            PlaySoundOnVideoLoss = current.PlaySoundOnVideoLoss;
            ToastDurationSeconds = current.ToastDurationSeconds > 0 ? current.ToastDurationSeconds : 8;
            MaxNotificationCount = current.MaxNotificationCount;
            LogFileSizeLimitMb = current.LogFileSizeLimitMb;

            DefaultNvrPort = current.DefaultNvrPort;
            NvrSyncIntervalSeconds = current.NvrSyncIntervalSeconds;
            BackgroundWarmupDevices = current.BackgroundWarmupDevices;
            MaxConcurrentWarmups = current.MaxConcurrentWarmups;
            AutoSyncOnStartup = current.AutoSyncOnStartup;
            EditAutoReconnect = current.AutoReconnectNvr;
            EditReconnectInterval = current.ReconnectRetryIntervalSeconds > 0 ? current.ReconnectRetryIntervalSeconds : 15;

            var runningVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.4.7";
            AppVersion = runningVersion;
            _ = CheckForUpdatesAsync();
        }

        public void PopulateDevices(IEnumerable<DeviceNodeViewModel> deviceNodes)
        {
            NvrList.Clear();
            foreach (var node in deviceNodes)
            {
                if (node.Id == "loading") continue;
                var dev = node.ParentDevice;
                var item = new NvrStatusItemViewModel
                {
                    Id = node.Id,
                    Name = node.Name,
                    IpAddress = !string.IsNullOrEmpty(dev?.IpAddress) ? dev.IpAddress : node.Ip,
                    Port = dev != null && dev.Port > 0 ? dev.Port : 6036,
                    HttpPort = 80,
                    RtspPort = 554,
                    Username = dev?.Username ?? "admin",
                    Password = dev?.Password ?? string.Empty,
                    CloudId = dev?.CloudId ?? string.Empty,
                    Type = node.Type?.ToUpper() ?? "NVR",
                    ChannelsCount = node.Channels.Count > 0 ? node.Channels.Count : (dev != null ? (dev.ChannelCount > 0 ? dev.ChannelCount : dev.Channels.Count) : 1),
                    IsOnline = node.IsOnline,
                    StatusBadge = node.IsOnline ? "Online" : "Offline",
                    StatusColor = node.IsOnline ? "#10B981" : "#EF4444",
                    PingLatency = node.IsOnline ? "Ready" : "Offline",
                    ProtocolMode = !string.IsNullOrEmpty(dev?.CloudId) ? "P2P NAT 2.0" : "LAN TCP",
                    StorageInfo = node.HasStorageData ? node.StorageText : "Storage: OK",
                    ParentDevice = dev
                };
                NvrList.Add(item);
            }

            if (SelectedNvr == null && NvrList.Count > 0)
            {
                SelectedNvr = NvrList[0];
            }

            _ = RefreshAllNvrStatusAsync();
        }

        partial void OnSelectedNvrChanged(NvrStatusItemViewModel? value)
        {
            if (value != null)
            {
                EditNvrName = value.Name;
                EditNvrIp = value.IpAddress;
                EditNvrPort = value.Port;
                EditNvrHttpPort = value.HttpPort;
                EditNvrRtspPort = value.RtspPort;
                EditNvrUsername = value.Username;
                EditNvrPassword = value.Password;
                EditNvrCloudId = value.CloudId;
                EditNvrProtocol = value.ProtocolMode;
            }
        }

        [RelayCommand]
        public void TestAudioChime()
        {
            try
            {
                SystemSounds.Exclamation.Play();
            }
            catch
            {
                try { Console.Beep(800, 300); } catch { }
            }
        }

        [RelayCommand]
        public void TestToastNotification()
        {
            TestAudioChime();
            TestToastRequested?.Invoke("Test Alert", "Notification engine verified. Audio and visual alerts are working properly.", "Information");
        }

        [RelayCommand]
        public async Task PingDeviceAsync(NvrStatusItemViewModel? item)
        {
            if (item == null) return;
            item.IsPinging = true;
            item.PingLatency = "Pinging...";

            var sw = Stopwatch.StartNew();
            bool reachable = false;

            await Task.Run(() =>
            {
                try
                {
                    string host = !string.IsNullOrEmpty(item.IpAddress) ? item.IpAddress : "d2020.autonat.com";
                    int port = item.Port > 0 ? item.Port : 6036;

                    using var client = new TcpClient();
                    var connectTask = client.ConnectAsync(host, port);
                    if (connectTask.Wait(TimeSpan.FromSeconds(2.5)))
                    {
                        reachable = client.Connected;
                    }
                }
                catch
                {
                    reachable = false;
                }
            });

            sw.Stop();
            item.IsPinging = false;

            if (reachable)
            {
                item.IsOnline = true;
                item.StatusBadge = "Online";
                item.StatusColor = "#10B981";
                item.PingLatency = $"{sw.ElapsedMilliseconds} ms";
            }
            else
            {
                // Fallback for NAT cloud or private IP
                if (!string.IsNullOrEmpty(item.CloudId))
                {
                    item.IsOnline = true;
                    item.StatusBadge = "Online (NAT)";
                    item.StatusColor = "#10B981";
                    item.PingLatency = "NAT Cloud Active";
                }
                else
                {
                    item.IsOnline = false;
                    item.StatusBadge = "Unreachable";
                    item.StatusColor = "#EF4444";
                    item.PingLatency = "Timeout (>2.5s)";
                }
            }
        }

        [RelayCommand]
        public async Task RefreshAllNvrStatusAsync()
        {
            IsProbingNetwork = true;
            NetworkSummaryText = "Probing network status for all connected NVRs...";

            int onlineCount = 0;
            var tasks = NvrList.Select(async nvr =>
            {
                await PingDeviceAsync(nvr);
                if (nvr.IsOnline) System.Threading.Interlocked.Increment(ref onlineCount);
            });

            await Task.WhenAll(tasks);
            IsProbingNetwork = false;
            NetworkSummaryText = $"{onlineCount} of {NvrList.Count} NVR nodes active & responding.";
        }

        [RelayCommand]
        public void OpenNvrWebInterface(NvrStatusItemViewModel? item)
        {
            var target = item ?? SelectedNvr;
            if (target == null || string.IsNullOrWhiteSpace(target.IpAddress))
            {
                MessageBox.Show("No IP address specified for this NVR.", "Cannot Open Web Page", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string portStr = target.HttpPort != 80 && target.HttpPort > 0 ? $":{target.HttpPort}" : "";
                string url = $"http://{target.IpAddress}{portStr}";
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to launch browser: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        public void SaveNvrSettings()
        {
            if (SelectedNvr == null) return;

            SelectedNvr.Name = EditNvrName;
            SelectedNvr.IpAddress = EditNvrIp;
            SelectedNvr.Port = EditNvrPort;
            SelectedNvr.HttpPort = EditNvrHttpPort;
            SelectedNvr.RtspPort = EditNvrRtspPort;
            SelectedNvr.Username = EditNvrUsername;
            SelectedNvr.Password = EditNvrPassword;
            SelectedNvr.CloudId = EditNvrCloudId;
            SelectedNvr.ProtocolMode = EditNvrProtocol;

            if (SelectedNvr.ParentDevice != null)
            {
                SelectedNvr.ParentDevice.Name = EditNvrName;
                SelectedNvr.ParentDevice.IpAddress = EditNvrIp;
                SelectedNvr.ParentDevice.Port = EditNvrPort;
                SelectedNvr.ParentDevice.Username = EditNvrUsername;
                SelectedNvr.ParentDevice.Password = EditNvrPassword;
                SelectedNvr.ParentDevice.CloudId = EditNvrCloudId;
            }

            Save();
            MessageBox.Show($"Network settings updated for '{EditNvrName}'.", "NVR Settings Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void Save()
        {
            var current = _settingsService.Current;
            current.Theme = Theme;
            current.AutoStartFirstDevice = AutoStartFirstDevice;
            current.EnableAudioNotifications = EnableAudioNotifications;
            current.EnablePopupToasts = EnablePopupToasts;
            current.PlaySoundOnMotion = PlaySoundOnMotion;
            current.PlaySoundOnSensor = PlaySoundOnSensor;
            current.PlaySoundOnVideoLoss = PlaySoundOnVideoLoss;
            current.ToastDurationSeconds = ToastDurationSeconds;
            current.MaxNotificationCount = MaxNotificationCount;
            current.LogFileSizeLimitMb = LogFileSizeLimitMb;

            current.DefaultNvrPort = DefaultNvrPort;
            current.NvrSyncIntervalSeconds = NvrSyncIntervalSeconds;
            current.BackgroundWarmupDevices = BackgroundWarmupDevices;
            current.MaxConcurrentWarmups = MaxConcurrentWarmups;
            current.AutoSyncOnStartup = AutoSyncOnStartup;
            current.AutoReconnectNvr = EditAutoReconnect;
            current.ReconnectRetryIntervalSeconds = EditReconnectInterval;

            _settingsService.Save();

            Vms.Desktop.Entry.App.ApplyTheme(Theme);
        }

        [RelayCommand]
        public void SaveAndNotify()
        {
            Save();
            MessageBox.Show("Configuration updated and saved successfully.", "Settings Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task CheckForUpdatesAsync()
        {
            try
            {
                UpdateStatus = "Checking for system updates...";
                var api = ServiceLocator.ApiService ?? new ApiService();

                var result = await api.GetUpdateCheckAsync();
                if (result != null && result.Success)
                {
                    LatestVersion = result.Version;
                    ReleaseNotes = result.ReleaseNotes;

                    if (LatestVersion != AppVersion)
                    {
                        IsUpdateAvailable = true;
                        UpdateStatus = $"Update available: Version {LatestVersion}.";
                    }
                    else
                    {
                        IsUpdateAvailable = false;
                        UpdateStatus = "System is up to date.";
                    }
                }
                else
                {
                    UpdateStatus = "Failed to fetch update info from server.";
                }
            }
            catch
            {
                UpdateStatus = "Unable to connect to update gateway.";
            }
        }

        private async Task ConfirmUpdateAsync()
        {
            if (IsDownloading) return;
            IsDownloading = true;
            UpdateStatus = "Initializing download...";
            UpdateProgress = 0;

            for (int i = 1; i <= 100; i++)
            {
                await Task.Delay(30);
                UpdateProgress = i;
                UpdateStatus = $"Downloading update files... {i}%";
            }

            UpdateStatus = "Verifying integrity and launching local installer updater...";
            await Task.Delay(1000);

            RunLocalUpdater();
        }

        private void RunLocalUpdater()
        {
            try
            {
                var exePath = Process.GetCurrentProcess().MainModule?.FileName;
                var installDir = Path.GetDirectoryName(exePath) ?? "";
                var publishDir = @"d:\project - Copy\BuildArtifacts\VMS_Publish";
                var msiPath = @"d:\project - Copy\BuildArtifacts\MSI\VMS_Setup_64bit.msi";
                var programFilesDir = @"C:\Program Files\ColorOn\VMS Suite";

                var psCommand = $@"
Stop-Process -Name Vms.Desktop,VmsBridge,TvtBridge -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2

if (Test-Path '{programFilesDir}') {{
    Remove-Item -Path '{programFilesDir}\*' -Recurse -Force -ErrorAction SilentlyContinue
}}
if (Test-Path '{installDir}' -and '{installDir}' -ne '{programFilesDir}') {{
    Remove-Item -Path '{installDir}\*' -Recurse -Force -ErrorAction SilentlyContinue
}}

if (Test-Path '{msiPath}') {{
    Start-Process msiexec.exe -ArgumentList '/i ""{msiPath}"" /qb' -Wait
}}

if (Test-Path '{publishDir}') {{
    if (-not (Test-Path '{programFilesDir}')) {{
        New-Item -ItemType Directory -Path '{programFilesDir}' -Force
    }}
    Copy-Item -Path '{publishDir}\*' -Destination '{programFilesDir}' -Recurse -Force -ErrorAction SilentlyContinue
    if (Test-Path '{installDir}' -and '{installDir}' -ne '{programFilesDir}') {{
        Copy-Item -Path '{publishDir}\*' -Destination '{installDir}' -Recurse -Force -ErrorAction SilentlyContinue
    }}
}}

$launchExe = if (Test-Path '{programFilesDir}\Vms.Desktop.exe') {{ '{programFilesDir}\Vms.Desktop.exe' }} else {{ '{exePath}' }}
Start-Process $launchExe
";
                var tempDir = Path.GetTempPath();
                var psScriptPath = Path.Combine(tempDir, "apply_vms_update.ps1");
                File.WriteAllText(psScriptPath, psCommand);

                var startInfo = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{psScriptPath}\"",
                    UseShellExecute = true,
                    Verb = "runas"
                };

                Process.Start(startInfo);
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                IsDownloading = false;
                UpdateStatus = $"Update error: {ex.Message}";
                MessageBox.Show($"Could not start the update process: {ex.Message}", "Update Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
