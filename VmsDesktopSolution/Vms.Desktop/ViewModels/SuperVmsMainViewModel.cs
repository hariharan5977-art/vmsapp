using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

using Vms.Core.Services;
using Vms.Core.Models;
using Vms.SdkAdapter.Services;
using Vms.Desktop.Views;

namespace Vms.Desktop.ViewModels
{
    public partial class SuperVmsMainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void LogToFile(string message, string logName = "vms_debug.log")
        {
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logName);
                string logLine = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
                System.IO.File.AppendAllText(path, logLine + Environment.NewLine);
            }
            catch { }
        }

        private string _currentPageTitle = "Live View";
        public string CurrentPageTitle { get => _currentPageTitle; set { _currentPageTitle = value; OnPropertyChanged(); } }

        private object? _currentView;
        public object? CurrentView { get => _currentView; set { _currentView = value; OnPropertyChanged(); } }

        private bool _isAppFullscreen = false;
        public bool IsAppFullscreen { get => _isAppFullscreen; set { _isAppFullscreen = value; OnPropertyChanged(); } }

        private bool _isSidebarMenuVisible = false;
        public bool IsSidebarMenuVisible { get => _isSidebarMenuVisible; set { _isSidebarMenuVisible = value; OnPropertyChanged(); } }

        private bool _isLoggedIn = false;
        public bool IsLoggedIn { get => _isLoggedIn; set { _isLoggedIn = value; OnPropertyChanged(); } }

        private bool _isAppInitialized = false;
        public bool IsAppInitialized { get => _isAppInitialized; set { _isAppInitialized = value; OnPropertyChanged(); } }

        public LoginViewModel LoginViewModel { get; } = new LoginViewModel();
        public StartupViewModel StartupViewModel { get; } = new StartupViewModel();

        public ICommand ToggleSidebarMenuCommand { get; }
        private void ToggleSidebarMenu() => IsSidebarMenuVisible = !IsSidebarMenuVisible;

        private string _selectedDeviceFilter = "All";
        public string SelectedDeviceFilter { get => _selectedDeviceFilter; set { _selectedDeviceFilter = value; OnPropertyChanged(); } }

        private ICollectionView _devicesViewSource;
        public ICollectionView DevicesViewSource => _devicesViewSource;

        public ICommand SetDeviceFilterCommand { get; }
        public void SetDeviceFilter(string filter) { SelectedDeviceFilter = filter; _devicesViewSource.Refresh(); }

        private bool FilterDevices(object obj)
        {
            if (obj is not DeviceNodeViewModel node) return false;
            if (node.Id == "loading") return false; // Hide placeholder loading/empty nodes from the Devices page list

            if (SelectedDeviceFilter == "All") return true;
            bool isNvr = node.Type?.ToLower().Contains("nvr") == true || node.Type?.ToLower().Contains("dvr") == true;
            bool isCamera = node.Type?.ToLower().Contains("camera") == true || node.Type?.ToLower().Contains("ipc") == true || node.Type?.ToLower().Contains("ptz") == true;
            if (SelectedDeviceFilter == "NVR") return isNvr;
            if (SelectedDeviceFilter == "Camera") return isCamera;
            return true;
        }

        private int _totalDevicesCount;
        public int TotalDevicesCount { get => _totalDevicesCount; set { _totalDevicesCount = value; OnPropertyChanged(); } }

        private int _onlineDevicesCount;
        public int OnlineDevicesCount { get => _onlineDevicesCount; set { _onlineDevicesCount = value; OnPropertyChanged(); } }

        private int _offlineDevicesCount;
        public int OfflineDevicesCount { get => _offlineDevicesCount; set { _offlineDevicesCount = value; OnPropertyChanged(); } }

        private void UpdateCounts()
        {
            var realDevices = Devices.Where(d => d.Id != "loading").ToList();
            TotalDevicesCount = realDevices.Count;
            OnlineDevicesCount = realDevices.Count(d => d.IsOnline);
            OfflineDevicesCount = TotalDevicesCount - OnlineDevicesCount;
        }

        public ObservableCollection<NotificationItem> Notifications { get; } = new();
        public int RemainingNotificationsCount => Math.Max(0, Notifications.Count - 3);
        public bool HasNotifications => Notifications.Any();
        public bool HasExtraNotifications => Notifications.Count > 3;

        public ObservableCollection<DeviceNodeViewModel> Devices { get; } = new();

        private readonly LiveView _liveView;
        private readonly PlaybackView _playbackView;
        private readonly AlarmsView _alarmsView;
        private readonly UserManagementView _usersView;
        private readonly DashboardView _dashboardView;
        private readonly DevicesView _devicesView;
        private readonly SettingsView _settingsView;
        public PlaybackViewModel PlaybackViewModel { get; }
        public SettingsViewModel SettingsViewModel { get; } = new SettingsViewModel();
        private readonly AlarmsViewModel _alarmViewModel = new AlarmsViewModel();
        private readonly UserManagementViewModel _usersViewModel = new UserManagementViewModel();
        private readonly DashboardViewModel _dashboardViewModel;
        public LiveViewModel LiveViewModel { get; }
        private readonly IDeviceService _deviceService;
        private readonly IIpCameraProbeService _probeService;
        private string? _currentUserId;

        public ICommand NavigateCommand { get; }
        public ICommand LoadRealDevicesCommand { get; }
        public ICommand ConfigureDeviceCommand { get; }
        public ICommand DeleteDeviceCommand { get; }
        public ICommand QuickPlayDeviceCommand { get; }
        public ICommand ExitFullscreenCommand { get; }
        public ICommand ToggleSidebarMenuCmd { get; }
        public ICommand AddDeviceCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand SyncDeviceCommand { get; }
        public ICommand AddNatDeviceCommand { get; }
        public ICommand AddManualChannelCommand { get; }

        public SuperVmsMainViewModel()
        {
            LogToFile("SuperVmsMainViewModel Constructor START");
            
            LogToFile("Creating LiveViewModel...");
            LiveViewModel = new LiveViewModel(Devices);
            
            LogToFile("Creating PlaybackViewModel...");
            PlaybackViewModel = new PlaybackViewModel(Devices);
            
            LogToFile("Creating DashboardViewModel...");
            _dashboardViewModel = new DashboardViewModel(Devices);

            _probeService = ServiceLocator.ProbeService;
            _deviceService = ServiceLocator.DeviceService;

            _devicesViewSource = System.Windows.Data.CollectionViewSource.GetDefaultView(Devices);
            _devicesViewSource.Filter = FilterDevices;
            _devicesViewSource.SortDescriptions.Add(new System.ComponentModel.SortDescription("Name", System.ComponentModel.ListSortDirection.Ascending));

            _liveView = new LiveView { DataContext = LiveViewModel };
            _playbackView = new PlaybackView { DataContext = PlaybackViewModel };
            _alarmsView = new AlarmsView { DataContext = _alarmViewModel };
            _usersView = new UserManagementView { DataContext = _usersViewModel };
            _dashboardView = new DashboardView { DataContext = _dashboardViewModel };
            _devicesView = new DevicesView { DataContext = this };
            _settingsView = new SettingsView { DataContext = SettingsViewModel };

            LoginViewModel.OnLoginSuccess += (user, apiService) =>
            {
                ServiceLocator.ApiService = apiService;
                
                if (apiService.IsRemoteMode)
                {
                    Vms.Desktop.Entry.App.EnableRemoteServices(apiService);
                }
                else
                {
                    Vms.Desktop.Entry.App.EnableLocalServices();
                }

                IsLoggedIn = true;
                IsAppInitialized = false;

                // Sync initialization readiness
                StartupViewModel.PropertyChanged += (s, e) => {
                    if (e.PropertyName == nameof(StartupViewModel.IsReady) && StartupViewModel.IsReady) {
                        IsAppInitialized = true;
                    }
                };

                // Kick off the professional startup dashboard
                _ = StartupViewModel.RetryCommand.ExecuteAsync(null);

                // Initialize SignalR for local mode if not already started
                if (!apiService.IsRemoteMode)
                {
                    _ = Task.Run(async () => {
                        try {
                            await apiService.SetLocalMode(); // This will trigger ConnectSignalRAsync for local
                        } catch { }
                    });
                }

                // IMPORTANT: Always use the actual user.Id for device scoping.
                // Setting this to null would cause LoadRealDevices() to fetch ALL devices
                // from ALL users (no ?ownerId= on URL), overloading the SDK with connections.
                // The "remote" pseudo-user has Id="remote", so we only show all for that case.
                _currentUserId = (user.Id == "remote") ? null : user.Id;

                // Hook remote SignalR events (only fires when in remote mode)
                apiService.OnAlarmReceived += alarm =>
                {
                    var localAlarm = new Vms.Core.Models.AlarmInfo
                    {
                        DeviceId = alarm.DeviceId,
                        DeviceName = alarm.DeviceId,
                        AlarmType = alarm.AlarmType,
                        Channel = alarm.Channel,
                        Timestamp = alarm.Timestamp
                    };
                    _alarmViewModel.AddAlarm(localAlarm);
                    OnAlarmReceived(localAlarm);
                };

                apiService.OnDeviceStatusChanged += statusDto =>
                {
                    var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
                    dispatcher?.Invoke(() =>
                    {
                        var node = Devices.FirstOrDefault(d => d.Id == statusDto.DeviceId);
                        if (node != null)
                        {
                            bool isOfflineUpdate = statusDto.Status?.ToLower() == "offline";
                            bool isCameraType = node.Type?.ToLower().Contains("camera") == true ||
                                                node.Type?.ToLower().Contains("ipc") == true ||
                                                node.Type?.ToLower().Contains("ptz") == true;

                            if (isOfflineUpdate && isCameraType)
                            {
                                bool localOnlineConfirmed = (node.ParentDevice != null && 
                                                             (node.ParentDevice.SdkSessionId > 0 || 
                                                              node.ParentDevice.SdkSessionId == -3)) || 
                                                            node.IsLivePlaying;
                                if (localOnlineConfirmed)
                                {
                                    System.Diagnostics.Debug.WriteLine($"[StatusChanged] Suppressed offline status change for camera {node.Name} because local connection/streaming is online.");
                                    return;
                                }
                            }

                            node.IsOnline = statusDto.Status?.ToLower() == "online";
                            UpdateCounts();
                            if (!node.IsOnline)
                            {
                                foreach (var ch in node.Channels) ch.IsOnline = false;
                            }
                            
                            UpdateCounts();
                        }
                    });
                };

                apiService.OnDeviceUpdated += updatedDev =>
                {
                    var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
                    dispatcher?.Invoke(() =>
                    {
                        var node = Devices.FirstOrDefault(d => d.Id == updatedDev.Id);
                        if (node != null)
                        {
                            bool isOfflineUpdate = updatedDev.Status?.ToLower() == "offline";
                            bool isCameraType = node.Type?.ToLower().Contains("camera") == true ||
                                                node.Type?.ToLower().Contains("ipc") == true ||
                                                node.Type?.ToLower().Contains("ptz") == true;

                            if (isOfflineUpdate && isCameraType)
                            {
                                bool localOnlineConfirmed = (node.ParentDevice != null && 
                                                             (node.ParentDevice.SdkSessionId > 0 || 
                                                              node.ParentDevice.SdkSessionId == -3)) || 
                                                            node.IsLivePlaying;
                                if (localOnlineConfirmed)
                                {
                                    System.Diagnostics.Debug.WriteLine($"[DeviceUpdated] Suppressed offline status change for camera {node.Name} because local connection/streaming is online.");
                                    
                                    // Update individual channel statuses but force them online
                                    if (updatedDev.ChannelsList != null)
                                    {
                                        foreach (var chData in updatedDev.ChannelsList)
                                        {
                                            var channelNode = node.Channels.FirstOrDefault(c => c.ChannelIndex == chData.ChannelIndex);
                                            if (channelNode != null)
                                            {
                                                channelNode.IsOnline = true;
                                                channelNode.Name = chData.Name;
                                            }
                                            else
                                            {
                                                node.Channels.Add(new ChannelNodeViewModel
                                                {
                                                    Name = chData.Name,
                                                    DeviceId = node.Id,
                                                    ChannelIndex = chData.ChannelIndex,
                                                    Id = chData.Id,
                                                    IsOnline = true,
                                                    ParentDevice = node.ParentDevice
                                                });
                                            }
                                        }
                                    }
                                    return;
                                }
                            }

                            node.IsOnline = updatedDev.Status?.ToLower() == "online";
                            
                            // Update individual channel statuses
                            if (updatedDev.ChannelsList != null)
                            {
                                foreach (var chData in updatedDev.ChannelsList)
                                {
                                    var channelNode = node.Channels.FirstOrDefault(c => c.ChannelIndex == chData.ChannelIndex);
                                    if (channelNode != null)
                                    {
                                        channelNode.IsOnline = chData.IsOnline;
                                        channelNode.Name = chData.Name;
                                    }
                                    else
                                    {
                                        node.Channels.Add(new ChannelNodeViewModel
                                        {
                                            Name = chData.Name,
                                            DeviceId = node.Id,
                                            ChannelIndex = chData.ChannelIndex,
                                            Id = chData.Id,
                                            IsOnline = chData.IsOnline,
                                            ParentDevice = node.ParentDevice
                                        });
                                    }
                                }
                            }
                            UpdateCounts();
                        }
                    });
                };

                apiService.OnBridgeStatusChanged += online =>
                    System.Diagnostics.Debug.WriteLine("[WAN] Bridge: " + (online ? "ONLINE" : "OFFLINE"));

                LoadRealDevices();
            };

            ToggleSidebarMenuCommand = new RelayCommand(ToggleSidebarMenu);
            SetDeviceFilterCommand = new RelayCommand<string>(SetDeviceFilter!);
            NavigateCommand = new RelayCommand<string>(Navigate!);
            LoadRealDevicesCommand = new RelayCommand(LoadRealDevices);
            ConfigureDeviceCommand = new AsyncRelayCommand<DeviceNodeViewModel>(ConfigureDevice!);
            DeleteDeviceCommand = new AsyncRelayCommand<DeviceNodeViewModel>(DeleteDevice!);
            QuickPlayDeviceCommand = new RelayCommand<DeviceNodeViewModel>(QuickPlayDevice!);
            ExitFullscreenCommand = new RelayCommand(ExitFullscreen);
            ToggleSidebarMenuCmd = new RelayCommand(ToggleSidebarMenu);
            AddDeviceCommand = new AsyncRelayCommand(AddDevice);
            SyncDeviceCommand = new AsyncRelayCommand<DeviceNodeViewModel>(SyncDevice!);
            AddNatDeviceCommand = new AsyncRelayCommand(AddNatDevice);
            AddManualChannelCommand = new AsyncRelayCommand<DeviceNodeViewModel>(AddManualChannel!);
            LogoutCommand = new RelayCommand(Logout);

            _deviceService.AlarmReceived += (alarm) =>
            {
                _alarmViewModel.AddAlarm(alarm);
                OnAlarmReceived(alarm);
            };

            LiveViewModel.PropertyChanged += (s, e) => { if (e.PropertyName == nameof(LiveViewModel.IsSidebarVisible)) IsAppFullscreen = !LiveViewModel.IsSidebarVisible; };
            PlaybackViewModel.PropertyChanged += (s, e) => { if (e.PropertyName == nameof(PlaybackViewModel.IsSidebarVisible)) IsAppFullscreen = !PlaybackViewModel.IsSidebarVisible; };

            LiveViewModel.ReloadDevicesRequested += () => LoadRealDevices();
            LiveViewModel.SyncDevicesRequested += async () => await SyncAllDevicesAsync();

            LiveViewModel.RequestPlayback += (channel) =>
            {
                if (channel != null)
                {
                    PlaybackViewModel.SelectedChannel = channel;
                    PlaybackViewModel.CurrentTime = DateTime.Now.AddMinutes(-5);
                    Navigate("Playback");
                    global::System.Windows.Application.Current.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(async () =>
                    {
                        await Task.Delay(400);
                        if (PlaybackViewModel.SearchCommand.CanExecute(null)) PlaybackViewModel.SearchCommand.Execute(null);
                        await Task.Delay(100);
                        if (PlaybackViewModel.PlayCommand.CanExecute(null)) PlaybackViewModel.PlayCommand.Execute(null);
                    }));
                }
                else { Navigate("Playback"); }
            };

            LiveViewModel.RequestFullscreenToggle += () =>
            {
                var win = global::System.Windows.Application.Current.MainWindow;
                if (IsAppFullscreen)
                {
                    // Exit Fullscreen
                    win.ResizeMode = System.Windows.ResizeMode.CanResize;
                    win.WindowStyle = System.Windows.WindowStyle.None;
                    win.WindowState = System.Windows.WindowState.Normal;
                    LiveViewModel.IsSidebarVisible = true;
                    PlaybackViewModel.IsSidebarVisible = true;
                    IsAppFullscreen = false;
                }
                else
                {
                    // Enter Fullscreen
                    win.WindowStyle = System.Windows.WindowStyle.None;
                    win.ResizeMode = System.Windows.ResizeMode.NoResize;
                    win.WindowState = System.Windows.WindowState.Maximized;
                    LiveViewModel.IsSidebarVisible = false;
                    PlaybackViewModel.IsSidebarVisible = false;
                    IsAppFullscreen = true;
                }
            };

            PlaybackViewModel.RequestFullscreenToggle += () => LiveViewModel.ToggleMonitorFullscreen();

            CurrentPageTitle = "Dashboard";
            CurrentView = _dashboardView;

            // NOTE: Do NOT call LoadRealDevices() here — _currentUserId is null before login
            // and would fetch ALL devices. Devices are loaded via OnLoginSuccess callback instead.
        }

        public void LoadRealDevices()
        {
            LogToFile($"LoadRealDevices: START (UserId={_currentUserId ?? "null"}, RemoteMode={ServiceLocator.ApiService.IsRemoteMode})");
            var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
            if (dispatcher == null)
            {
                LogToFile("LoadRealDevices: Dispatcher is null!");
                return;
            }

            // Show loading state
            dispatcher.Invoke(() =>
            {
                Devices.Clear();
                Devices.Add(new DeviceNodeViewModel { Name = "Connecting to Bridge...", Id = "loading", IsOnline = false });
                UpdateCounts();
            });

            Task.Run(async () =>
            {
                List<Vms.Core.Models.DeviceInfo> devicesToLoad = new();
                List<Vms.Desktop.ViewModels.BridgeDeviceStatusDto>? bridgeDevices = null;
                try
                {
                    LogToFile("LoadRealDevices: Fetching from ApiService...");
                    bridgeDevices = await ServiceLocator.ApiService.GetDevices<Vms.Desktop.ViewModels.BridgeDeviceStatusDto>(_currentUserId);
                    LogToFile($"LoadRealDevices: Fetched {bridgeDevices?.Count ?? 0} devices from API.");
                    if (bridgeDevices != null)
                    {
                        foreach (var d in bridgeDevices)
                        {
                            LogToFile($"  Device: ID={d.Id}, Name={d.Name}, Type={d.Type}, Status={d.Status}");
                        }
                    }

                    devicesToLoad = bridgeDevices?.Select(d =>
                        {
                            var dev = new Vms.Core.Models.DeviceInfo
                            {
                                Id = d.Id,
                                Name = d.Name ?? "Unknown Device",
                                IpAddress = d.IpAddress ?? "",
                                CloudId = d.CloudId ?? "",
                                Port = d.Port,
                                Username = d.Username ?? "",
                                Password = d.Password ?? "",
                                Type = d.Type ?? "camera",
                                ChannelCount = d.Channels,
                                Status = d.Status ?? "offline",
                                Storage = d.Storage
                            };

                            // PIPELINE PROTECTION: 
                            // Force SDK login on play (Native pipeline) for ALL TVT devices (NVRs and Standalone Cameras)
                            dev.SdkSessionId = -2;

                            if (d.ChannelsList != null && d.ChannelsList.Count > 0) dev.Tag = d.ChannelsList;
                            return dev;
                        }).ToList() ?? new();
                }
                catch (Exception ex)
                {
                    LogToFile($"LoadRealDevices: EXCEPTION: {ex}");
                    System.Diagnostics.Debug.WriteLine($"[Bridge] Error loading devices: {ex.Message}");
                    Console.WriteLine($"[CRITICAL] Error loading/deserializing devices: {ex}");
                    try { System.IO.File.WriteAllText(@"d:\project - Copy\desktop_deserialize_error.txt", ex.ToString()); } catch { }
                }

                // ── INSTANT UI UPDATE: Render device list immediately, don't block on sync ──
                dispatcher.Invoke(() =>
                {
                    Devices.Clear();
                    if (devicesToLoad.Count > 0)
                    {
                        foreach (var d in devicesToLoad)
                        {
                            var node = CreateDeviceNode(d);
                            // Initial status trust from Bridge 
                            node.IsOnline = d.Status?.ToLower() == "online";
                            Devices.Add(node);
                        }
                    }
                    _devicesViewSource?.Refresh();
                    UpdateCounts();

                    _dashboardViewModel.LoadDataCommand.Execute(_currentUserId);

                    // AUTO-START: Only start the FIRST online device, not all devices at once.
                    // Starting all devices simultaneously overwhelms the bridge with SDK logins.
                    // User can double-click or drag any other device to add more streams.
                    if (LiveViewModel.LiveTiles.All(t => t.ActiveChannel == null))
                    {
                        dispatcher.BeginInvoke(new Action(() =>
                        {
                            AutoStartFirstDevice();
                        }), System.Windows.Threading.DispatcherPriority.Background);
                    }
                });

                // ── BACKGROUND SYNC: Run AFTER devices are already visible in the UI ──
                if (bridgeDevices != null && ServiceLocator.ApiService.IsRemoteMode)
                {
                    try { await ServiceLocator.ApiService.SyncDevicesToLocalBridgeAsync(bridgeDevices); }
                    catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Sync] Background sync failed: {ex.Message}"); }
                }

                // ── LAN WARMUP: Background SDK pre-logins after the list is already visible ──
                if (!ServiceLocator.ApiService.IsRemoteMode)
                {
                    _ = WarmupDevicesAsync();
                }
            });
        }

        /// <summary>
        /// Auto-starts a stream for the FIRST available online device only.
        /// Skips offline devices in order, falling back to first in list if all are offline.
        /// </summary>
        private void AutoStartFirstDevice()
        {
            // Find first online device (skip placeholder loading entries)
            var firstDevice = Devices.FirstOrDefault(d => d.Id != "loading" && d.IsOnline);

            // No online device found — try next device in list until one works
            if (firstDevice == null)
            {
                firstDevice = Devices.FirstOrDefault(d => d.Id != "loading");
            }

            if (firstDevice == null) return;

            System.Diagnostics.Debug.WriteLine($"[AutoStart] Starting stream for first device: {firstDevice.Name} (online={firstDevice.IsOnline})");
            Navigate("Live");

            ChannelNodeViewModel? channelToPlay = null;

            if (firstDevice.Channels.Count > 0)
            {
                // NVR/DVR — pick first online channel, fall back to first channel
                channelToPlay = firstDevice.Channels.FirstOrDefault(c => c.IsOnline)
                             ?? firstDevice.Channels.FirstOrDefault();
            }
            else if (firstDevice.ParentDevice != null)
            {
                // Standalone camera — create channel wrapper
                channelToPlay = new ChannelNodeViewModel
                {
                    Name = firstDevice.Name,
                    ChannelIndex = 0,
                    ParentDevice = firstDevice.ParentDevice,
                    DeviceId = firstDevice.Id,
                    IsOnline = firstDevice.IsOnline
                };
            }

            if (channelToPlay != null)
            {
                LiveViewModel.PlayChannelCommand.Execute(channelToPlay);
            }
        }

        private async Task WarmupDevicesAsync()
        {
            // Gather devices that haven't established an SDK session yet (SdkSessionId <= 0)
            // We now PROBE ALL devices at startup, even if reported as offline by Bridge,
            // because our local multi-port and ONVIF fallback logic is more comprehensive 
            // than the server's heartbeat for complex NAT/P2P setups.
            var nodesToWarmup = Devices.Where(d => 
                d.Id != "loading" && 
                (d.ParentDevice == null || d.ParentDevice.SdkSessionId <= 0)
            ).ToList();
            
            if (nodesToWarmup.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"[Warmup] Initiating background login for {nodesToWarmup.Count} devices...");
                
                // Perform logins in parallel. LoginDeviceInternal handles its own UI dispatching.
                var tasks = nodesToWarmup.Select(node => LoginDeviceInternal(node));
                await Task.WhenAll(tasks);
                
                System.Diagnostics.Debug.WriteLine("[Warmup] Background login sequence complete.");
            }
        }

        private DeviceNodeViewModel CreateDeviceNode(Vms.Core.Models.DeviceInfo device)
        {
            var node = new DeviceNodeViewModel { Name = device.Name, Id = device.Id, IsOnline = false, Ip = device.IpAddress, Type = device.Type, ParentDevice = device };

            bool isNvrOrDvr = device.Type?.ToLower().Contains("nvr") == true || device.Type?.ToLower().Contains("dvr") == true || device.ChannelCount > 1;

            // Populate channels from pre-fetched list in Tag if it exists
            if (device.Tag is List<Vms.Core.Models.ChannelInfo> cachedChannels && cachedChannels.Count > 0)
            {
                if (isNvrOrDvr)
                {
                    foreach (var cId in cachedChannels)
                    {
                        node.Channels.Add(new ChannelNodeViewModel
                        {
                            Name = cId.Name,
                            DeviceId = cId.DeviceId,
                            ChannelIndex = cId.ChannelIndex,
                            Id = cId.Id,
                            IsOnline = cId.IsOnline,
                            ParentDevice = device
                        });
                    }
                }
            }
            else if (isNvrOrDvr)
            {
                // NOTE: We no longer generate hardcoded "Channel X" fallbacks here. 
                // We rely strictly on the Bridge-filtered channel list or the background sync to populate this.
                // This prevents the UI from showing 32 generic offline slots.
            }
            else if (device.Type?.ToLower() == "camera" || device.Type?.ToLower() == "ipc" || device.Type?.ToLower() == "ptz")
            {
                // IPCs: Don't add a sub-child if it's the only channel, so the node stays as a leaf.
                // The parent node itself will be used for Live View.
            }

            if (device.Port == 554) device.Port = 6036;
            node.Ip = device.IpAddress;
            node.PropertyChanged += (s, e) => { if (e.PropertyName == nameof(DeviceNodeViewModel.IsOnline)) UpdateCounts(); };
            return node;
        }

        private async Task LoginDeviceInternal(DeviceNodeViewModel node)
        {
            if (node?.ParentDevice == null) return;
            var device = node.ParentDevice;
            
            // If already logged in (positive session ID), skip
            if (device.SdkSessionId > 0) return;

            var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
            if (dispatcher == null) return;
            
            try
            {
                device.IpAddress = node.Ip;
                device.Type = node.Type;
                
                // Use Task.Run to keep the UI thread absolutely smooth during background login
                bool isOnline = await Task.Run(() => _deviceService.Login(device));
                // Infer type if missing or "unknown"
                if (string.IsNullOrEmpty(node.Type) || node.Type == "unknown")
                {
                    if (device.Port == 9008) node.Type = "camera";
                    else if (device.Port == 6036) node.Type = "nvr";
                }

                bool isCamera = node.Type?.ToLower().Contains("camera") == true ||
                                node.Type?.ToLower().Contains("ipc") == true ||
                                node.Type?.ToLower().Contains("ptz") == true ||
                                device.Port == 9008;

                bool isP2pConnection = device.IpAddress?.ToLower().Contains("p2p") == true;

                if (!isOnline && isCamera && !isP2pConnection)
                {
                    string safeIp = device.IpAddress ?? "";
                    // To prevent false positives where an offline camera's IP answers on port 80 due to routers/web servers, verify ONVIF device info response.
                    var devInfo = await _probeService.FetchDeviceInfoAsync(safeIp, device.Port > 0 ? device.Port : 80, device.Username ?? "admin", device.Password ?? "");
                    if (devInfo == null && device.Port != 80)
                        devInfo = await _probeService.FetchDeviceInfoAsync(safeIp, 80, device.Username ?? "admin", device.Password ?? "");

                    bool isOnvifOk = devInfo != null;
                    // Preserve simple TCP check fallback for known alternate ports or if specifically requested
                    if (!isOnvifOk && (device.Port == 8080 || device.Port == 8000))
                    {
                        isOnvifOk = await _probeService.ProbeOnvifAvailabilityAsync(safeIp, device.Port);
                    }

                    if (isOnvifOk) { isOnline = true; device.SdkSessionId = -3; }
                }

                dispatcher.Invoke(() =>
                {
                    bool isP2p = device.IpAddress?.ToLower().Contains("p2p") == true || !string.IsNullOrEmpty(device.CloudId);
                    bool bridgeReportedOnline = node.IsOnline; // capture what Bridge told us on load
                    bool isCameraType = node.Type?.ToLower().Contains("camera") == true ||
                                        node.Type?.ToLower().Contains("ipc") == true ||
                                        node.Type?.ToLower() == "ptz";

                    if (isOnline)
                    {
                        // SDK or ONVIF probe confirmed online — always trust this
                        node.IsOnline = true;
                    }
                    else if (isP2p || isCameraType)
                    {
                        // For P2P devices and IP cameras: do NOT downgrade status based on a failed
                        // SDK/ONVIF probe. These cameras may stream via RTSP without SDK support.
                        // Keep whatever status the Bridge last reported.
                        // node.IsOnline stays as-is (Bridge value)
                    }
                    else
                    {
                        // For LAN NVR/DVR devices, our local SDK probe is authoritative
                        node.IsOnline = false;
                    }

                    node.Ip = device.IpAddress ?? "";

                    // Sync the single channel sub-node status for standalone IPCs
                    if (node.Channels.Count == 1 && (device.Type?.ToLower() == "camera" || device.Type?.ToLower() == "ipc" || device.Type?.ToLower() == "ptz"))
                    {
                        node.Channels[0].IsOnline = node.IsOnline;
                        node.Channels[0].Name = node.Name;
                    }
                });

                // NOTE: We no longer push status updates back to the Bridge from the Desktop's warmup loop.
                // The Bridge is the source of truth for global status; the Desktop only manages its local session state.
                if (isOnline && (device.Type?.ToLower().Contains("nvr") == true || device.Type?.ToLower().Contains("dvr") == true))
                {
                    bool nodeHasCustomNames = node.Channels.Any(c => 
                        !string.IsNullOrWhiteSpace(c.Name) && 
                        !c.Name.StartsWith("Channel", StringComparison.OrdinalIgnoreCase) && 
                        !c.Name.StartsWith("Loading", StringComparison.OrdinalIgnoreCase) &&
                        !c.Name.StartsWith("Camera", StringComparison.OrdinalIgnoreCase));

                    bool tagHasData = device.Tag is List<Vms.Core.Models.ChannelInfo> list && list.Count > 0;
                    bool alreadyHasBridgeData = tagHasData || nodeHasCustomNames;
                    
                    if (!alreadyHasBridgeData)
                    {
                        dispatcher.Invoke(() => { node.Channels.Clear(); node.Channels.Add(new ChannelNodeViewModel { Name = "Loading channels...", DeviceId = device.Id }); });
                        var channels = _deviceService.GetChannels(device);
                        dispatcher.Invoke(() => { 
                            node.Channels.Clear(); 
                            foreach (var ch in channels) 
                                node.Channels.Add(new ChannelNodeViewModel { Name = ch.Name, DeviceId = ch.DeviceId, ChannelIndex = ch.ChannelIndex, Id = ch.Id, IsOnline = ch.IsOnline, ParentDevice = device }); 
                        });
                    }
                }
            }
            catch { }
        }

        private void Navigate(string target)
        {
            if (target == "Dashboard") { CurrentView = _dashboardView; CurrentPageTitle = "Dashboard"; }
            else if (target == "Live") { CurrentView = _liveView; CurrentPageTitle = "Live View"; }
            else if (target == "Playback") { CurrentView = _playbackView; CurrentPageTitle = "Playback View"; }
            else if (target == "Alarms") { CurrentView = _alarmsView; CurrentPageTitle = "Real-time Alarms"; }
            else if (target == "Users") { CurrentView = _usersView; CurrentPageTitle = "User Management"; }
            else if (target == "Devices") { CurrentView = _devicesView; CurrentPageTitle = "Device Management"; }
            else if (target == "Settings") { SettingsViewModel.LoadSettings(); CurrentView = _settingsView; CurrentPageTitle = "Settings"; }
        }

        public async Task AddDevice()
        {
            var dialog = new Views.Dialogs.AddDeviceDialog();
            if (dialog.ShowDialog() == true && dialog.Result != null)
            {
                var d = dialog.Result;
                try
                {
                    var dto = new Vms.Desktop.ViewModels.BridgeDeviceStatusDto
                    {
                        Name = d.Name,
                        IpAddress = d.IpAddress,
                        Port = d.Port,
                        Username = d.Username,
                        Password = d.Password,
                        CloudId = d.CloudId,
                        Type = d.Type,
                        Channels = d.ChannelCount,
                        // Always use the currently logged-in user's ID.
                        // In remote mode the WAN gateway also injects the JWT userId server-side.
                        // In local mode the bridge falls back to the admin user if null.
                        OwnerId = _currentUserId
                    };
                    var success = await ServiceLocator.ApiService.AddDevice(dto);
                    if (success)
                    {
                        LoadRealDevices();
                        _ = _dashboardViewModel.UpdateStorageStatsAsync();
                        global::System.Windows.MessageBox.Show("Device added successfully.");
                    }
                    else
                    {
                        global::System.Windows.MessageBox.Show("Bridge Error: Could not add device. Please ensure you are logged in as an Admin.");
                    }
                }
                catch (Exception ex)
                {
                    global::System.Windows.MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        public async Task AddNatDevice()
        {
            await Task.CompletedTask;
            var dialog = new Views.Dialogs.AddNatDeviceDialog();
            // Pass the logged-in user's ID. In remote mode the WAN gateway also
            // injects it server-side from the JWT, so this is a belt-and-suspenders guarantee.
            dialog.OwnerId = _currentUserId;
            dialog.Owner = global::System.Windows.Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                LoadRealDevices();
                _ = _dashboardViewModel.UpdateStorageStatsAsync();
                global::System.Windows.MessageBox.Show("Device added and verified successfully.");
            }
        }

        public async Task ConfigureDevice(DeviceNodeViewModel node)
        {
            if (node?.ParentDevice == null) return;
            var d = node.ParentDevice;
            var dialog = new Views.Dialogs.DeviceConfigDialog(d.Name, d.IpAddress, d.Port.ToString(), d.Username, d.Password, d.CloudId);
            dialog.Owner = global::System.Windows.Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var dto = new BridgeDeviceStatusDto
                    {
                        Id = d.Id,
                        Name = dialog.DeviceName,
                        IpAddress = dialog.IpAddress,
                        Port = int.TryParse(dialog.Port, out int p) ? p : d.Port,
                        Username = dialog.Username,
                        Password = dialog.Password,
                        CloudId = dialog.CloudId,
                        Type = d.Type,
                        Channels = d.ChannelCount
                    };
                    // Using UpdateDeviceStatusAsync as a proxy for update or we can add a dedicated method to ApiService
                    // For now, we'll stick to raw HTTP or add the method. 
                    // Let's add UpdateDeviceAsync to ApiService later if needed.
                    // Actually, I'll just fix the URL here to use ServiceLocator.ApiService's base
                    using var http = new HttpClient { BaseAddress = ServiceLocator.ApiService.GetBaseAddress() };
                    if (ServiceLocator.ApiService.IsRemoteMode)
                    {
                        http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ServiceLocator.ApiService.AccessToken);
                    }
                    var json = System.Text.Json.JsonSerializer.Serialize(dto);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                    var response = await http.PutAsync($"device/{d.Id}", content);
                    if (response.IsSuccessStatusCode)
                    {
                        d.Name = dto.Name; d.IpAddress = dto.IpAddress; d.Port = dto.Port; d.Username = dto.Username; d.Password = dto.Password; d.CloudId = dto.CloudId;
                        node.Name = d.Name; node.Ip = d.IpAddress; _ = Task.Run(() => LoginDeviceInternal(node));
                        global::System.Windows.MessageBox.Show("Updated device configuration.");
                    }
                    else
                    {
                        var err = await response.Content.ReadAsStringAsync();
                        System.Diagnostics.Debug.WriteLine($"[Bridge] Update failed ({response.StatusCode}): {err}");
                        global::System.Windows.MessageBox.Show($"Failed to update device on Bridge. Status: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[Bridge] FATAL UPDATE ERR: {ex.Message}");
                    global::System.Windows.MessageBox.Show($"Error connecting to Bridge API: {ex.Message}");
                    _ = Task.Run(() => LoginDeviceInternal(node));
                }
            }
        }

        public async Task DeleteDevice(DeviceNodeViewModel node)
        {
            if (node == null || node.ParentDevice == null) return;

            var result = global::System.Windows.MessageBox.Show(
                $"Are you sure you want to delete '{node.Name}'?\nThis will permanently remove it from the database.",
                "Confirm Delete",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    using var http = new HttpClient { BaseAddress = ServiceLocator.ApiService.GetBaseAddress() };
                    if (ServiceLocator.ApiService.IsRemoteMode)
                    {
                        http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ServiceLocator.ApiService.AccessToken);
                    }
                    var response = await http.DeleteAsync($"device/{node.ParentDevice.Id}");

                    if (response.IsSuccessStatusCode)
                    {
                        global::System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        {
                            Devices.Remove(node);
                            UpdateCounts();
                        });
                        System.Diagnostics.Debug.WriteLine($"[Delete] Successfully removed {node.Name} (ID: {node.ParentDevice.Id}) from DB.");
                    }
                    else
                    {
                        global::System.Windows.MessageBox.Show($"Failed to delete from DB.");
                    }
                }
                catch (Exception ex)
                {
                    global::System.Windows.MessageBox.Show($"Error while deleting: {ex.Message}");
                }
            }
        }

        public async Task SyncDevice(DeviceNodeViewModel node)
        {
            if (node == null || node.ParentDevice == null) return;

            try
            {
                using var http = new HttpClient { BaseAddress = ServiceLocator.ApiService.GetBaseAddress() };
                if (ServiceLocator.ApiService.IsRemoteMode)
                {
                    http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ServiceLocator.ApiService.AccessToken);
                }
                http.Timeout = TimeSpan.FromSeconds(60);
                var url = $"device/{node.ParentDevice.Id}/sync";

                System.Diagnostics.Debug.WriteLine($"[Bridge] Syncing device {node.ParentDevice.Id}: {url}");
                var response = await http.PostAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    System.Windows.MessageBox.Show($"Synchronization successful for '{node.Name}'. Reloading list...", "Success", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    LoadRealDevices();
                }
                else
                {
                    System.Windows.MessageBox.Show($"Failed to synchronize device.", "Sync Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error during sync: {ex.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public void QuickPlayDevice(DeviceNodeViewModel node)
        {
            if (node == null) return;
            bool isStandalone = node.Type?.ToLower().Contains("camera") == true || 
                                node.Type?.ToLower().Contains("ipc") == true || 
                                node.Type?.ToLower().Contains("ptz") == true;
            ChannelNodeViewModel? ch = isStandalone 
                ? new ChannelNodeViewModel { Name = node.Name, ChannelIndex = 0, ParentDevice = node.ParentDevice, DeviceId = node.Id, IsOnline = node.IsOnline } 
                : node.Channels.FirstOrDefault();
            if (ch != null) { Navigate("Live"); global::System.Windows.Application.Current.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() => LiveViewModel.PlayChannel(ch))); }
        }

        public void ExitFullscreen() { var win = global::System.Windows.Application.Current.MainWindow; if (IsAppFullscreen && win != null) { win.ResizeMode = System.Windows.ResizeMode.CanResize; win.WindowStyle = System.Windows.WindowStyle.None; win.WindowState = System.Windows.WindowState.Normal; LiveViewModel.IsSidebarVisible = true; PlaybackViewModel.IsSidebarVisible = true; IsAppFullscreen = false; } }

        private void OnAlarmReceived(AlarmInfo alarm)
        {
            global::System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                // Find device and specific camera name
                var deviceNode = Devices.FirstOrDefault(d => d.Id == alarm.DeviceId);
                string cameraName = alarm.DeviceName;
                bool behavesAsNvr = false;

                if (deviceNode != null)
                {
                    bool isStandaloneCamera = deviceNode.Type?.ToLower().Contains("ipc") == true ||
                                              deviceNode.Type?.ToLower().Contains("camera") == true ||
                                              deviceNode.Type?.ToLower().Contains("ptz") == true;

                    if (!isStandaloneCamera)
                    {
                        behavesAsNvr = deviceNode.Type?.ToLower().Contains("nvr") == true || deviceNode.Type?.ToLower().Contains("dvr") == true || deviceNode.Channels.Count > 1;
                    }

                    var channelNode = deviceNode.Channels.ElementAtOrDefault(alarm.Channel);
                    if (channelNode != null) cameraName = channelNode.Name;
                    else if (!behavesAsNvr) cameraName = deviceNode.Name; // For single IP camera, just use device name
                }

                var notification = new NotificationItem
                {
                    Message = $"{alarm.AlarmType}!",
                    Type = alarm.AlarmType,
                    DeviceId = alarm.DeviceId,
                    DeviceName = alarm.DeviceName,
                    CameraName = cameraName,
                    ChannelIndex = alarm.Channel,
                    Timestamp = alarm.Timestamp,
                    IsPlaybackSupported = behavesAsNvr
                    // Hide playback button for all standalone IP/PTZ cameras as per user request
                };

                Notifications.Insert(0, notification);

                if (Notifications.Count > 10) Notifications.RemoveAt(Notifications.Count - 1);

                OnPropertyChanged(nameof(HasNotifications));
                OnPropertyChanged(nameof(RemainingNotificationsCount));
                OnPropertyChanged(nameof(HasExtraNotifications));

                // Auto-dismiss after 15s to give user time to click playback
                Task.Delay(15000).ContinueWith(_ =>
                {
                    global::System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        Notifications.Remove(notification);
                        OnPropertyChanged(nameof(HasNotifications));
                        OnPropertyChanged(nameof(RemainingNotificationsCount));
                        OnPropertyChanged(nameof(HasExtraNotifications));
                    });
                });
            });
        }

        public NotificationItem? CurrentNotification { get; set; }

        public ICommand ViewPlaybackFromNotificationCommand => new RelayCommand<NotificationItem?>(ViewPlaybackFromNotification);

        private void ViewPlaybackFromNotification(NotificationItem? notification)
        {
            if (notification == null) return;

            var deviceNode = Devices.FirstOrDefault(d => d.Id == notification.DeviceId);
            if (deviceNode == null) return;

            // Find the channel
            var channel = deviceNode.Channels.FirstOrDefault(c => c.ChannelIndex == notification.ChannelIndex);
            if (channel == null && (deviceNode.Type?.ToLower().Contains("camera") == true || 
                                    deviceNode.Type?.ToLower().Contains("ipc") == true || 
                                    deviceNode.Type?.ToLower().Contains("ptz") == true))
                channel = deviceNode.Channels.FirstOrDefault() ?? new ChannelNodeViewModel { Name = deviceNode.Name, ChannelIndex = 0, ParentDevice = deviceNode.ParentDevice };

            if (channel != null)
            {
                Navigate("Playback");

                // 1. Prepare configuration with a small delay to ensure page is mapped
                global::System.Windows.Application.Current.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new Action(async () =>
                {
                    await Task.Delay(500); // Wait for transition

                    PlaybackViewModel.SelectedDate = notification.Timestamp.Date;
                    PlaybackViewModel.CurrentTime = notification.Timestamp;

                    // 2. Target the channel to a tile
                    PlaybackViewModel.PlayChannel(channel);

                    await Task.Delay(1000); // Wait for tile setup and HWND initialization

                    // 3. Force search and wait for recordings to be indexed for navigation
                    if (PlaybackViewModel.SearchCommand.CanExecute(null))
                        await PlaybackViewModel.SearchAsync();

                    int retries = 0;
                    while (PlaybackViewModel.Segments.Count == 0 && retries < 15)
                    {
                        await Task.Delay(200);
                        retries++;
                    }

                    // 4. Final synchronization: ensure time is correct and trigger play
                    PlaybackViewModel.CurrentTime = notification.Timestamp;

                    // Small buffer for SDK resources to settle after search
                    await Task.Delay(500);

                    // 5. Explicitly trigger playback for the active channel/tile using PlayAllSync
                    if (PlaybackViewModel.PlayCommand.CanExecute(null))
                        await PlaybackViewModel.PlayCommand.ExecuteAsync(null);
                }));
            }
        }

        private void Logout()
        {
            System.Diagnostics.Debug.WriteLine("Logout requested. Redirecting to Login portal.");

            // Set first to ensure UI switch starts
            IsLoggedIn = false;

            // Clear credentials
            if (LoginViewModel != null)
            {
                LoginViewModel.IsLoginBoxVisible = false;
                LoginViewModel.Username = "";
                LoginViewModel.Password = "";
                System.Diagnostics.Debug.WriteLine("Credentials cleared.");
            }
        }

        private void ShowToast(string title, string message, string type = "Info", bool canPlayback = false)
        {
            global::System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var notification = new NotificationItem
                {
                    CameraName = title,
                    Message = message,
                    Type = type,
                    Timestamp = DateTime.Now,
                    IsPlaybackSupported = canPlayback
                };

                Notifications.Insert(0, notification);
                if (Notifications.Count > 10) Notifications.RemoveAt(Notifications.Count - 1);

                OnPropertyChanged(nameof(HasNotifications));
                OnPropertyChanged(nameof(RemainingNotificationsCount));
                OnPropertyChanged(nameof(HasExtraNotifications));

                Task.Delay(8000).ContinueWith(_ =>
                {
                    global::System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        Notifications.Remove(notification);
                        OnPropertyChanged(nameof(HasNotifications));
                        OnPropertyChanged(nameof(RemainingNotificationsCount));
                        OnPropertyChanged(nameof(HasExtraNotifications));
                    });
                });
            });
        }

        public async Task AddManualChannel(DeviceNodeViewModel node)
        {
            if (node == null || node.ParentDevice == null) return;

            try
            {
                // 1. Fetch current device data from Bridge to get existing whitelist
                using var http = new HttpClient { BaseAddress = ServiceLocator.ApiService.GetBaseAddress() };
                if (ServiceLocator.ApiService.IsRemoteMode)
                {
                    http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ServiceLocator.ApiService.AccessToken);
                }
                var getResponse = await http.GetAsync($"device/{node.ParentDevice.Id}");
                if (!getResponse.IsSuccessStatusCode)
                {
                    ShowToast("System Error", "Failed to fetch device state from Bridge.", "Error");
                    return;
                }

                var jsonString = await getResponse.Content.ReadAsStringAsync();
                var deviceDto = System.Text.Json.JsonSerializer.Deserialize<BridgeDeviceStatusDto>(jsonString, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (deviceDto == null) return;

                // 2. Open management dialog
                var dialog = new Views.Dialogs.ManualChannelDialog(deviceDto.WhitelistedChannelIndices ?? new List<int>());
                dialog.Owner = global::System.Windows.Application.Current.MainWindow;
                
                if (dialog.ShowDialog() == true && dialog.WasUpdated)
                {
                    // 3. Update whitelist
                    deviceDto.WhitelistedChannelIndices = dialog.WhitelistedIndices.ToList();

                    // 4. Send update to Bridge
                    var updateJson = System.Text.Json.JsonSerializer.Serialize(deviceDto);
                    var content = new StringContent(updateJson, System.Text.Encoding.UTF8, "application/json");
                    var putResponse = await http.PutAsync($"device/{node.ParentDevice.Id}", content);

                    if (putResponse.IsSuccessStatusCode)
                    {
                        ShowToast(node.Name, "Hardware channel overrides updated successfully.", "Success");
                        await SyncDevice(node);
                    }
                    else
                    {
                        ShowToast("Bridge Error", "Failed to update whitelist on Bridge.", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowToast("Error", ex.Message, "Error");
            }
        }

        public async Task SyncAllDevicesAsync()
        {
            var nodesToSync = Devices.Where(d => d.Id != "loading" && (d.Type?.ToLower().Contains("nvr") == true || d.Type?.ToLower().Contains("dvr") == true)).ToList();
            if (nodesToSync.Count == 0)
            {
                LoadRealDevices();
                return;
            }

            foreach (var node in nodesToSync)
            {
                await SyncDevice(node);
            }
            // SyncDevice already calls LoadRealDevices() on success.
        }
    }

    public class NotificationItem
    {
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string CameraName { get; set; } = string.Empty;
        public int ChannelIndex { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsPlaybackSupported { get; set; }
        public string DisplayTime => Timestamp.ToString("HH:mm:ss");
    }
}
