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
            if (SelectedDeviceFilter == "All") return true;
            if (obj is not DeviceNodeViewModel node) return false;
            bool isNvr = node.Type?.ToLower().Contains("nvr") == true || node.Type?.ToLower().Contains("dvr") == true;
            bool isCamera = node.Type?.ToLower().Contains("camera") == true;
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

        private void UpdateCounts() { TotalDevicesCount = Devices.Count; OnlineDevicesCount = Devices.Count(d => d.IsOnline); OfflineDevicesCount = TotalDevicesCount - OnlineDevicesCount; }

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
        public PlaybackViewModel PlaybackViewModel { get; }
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

            LoginViewModel.OnLoginSuccess += (user, apiService) =>
            {
                ServiceLocator.ApiService = apiService;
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
                            node.IsOnline = statusDto.Status?.ToLower() == "online";
                            node.Name = node.IsOnline
                                ? node.Name.Replace(" [Offline]", "")
                                : node.Name.Replace(" [Offline]", "") + " [Offline]";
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
            var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
            if (dispatcher == null) return;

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
                try
                {
                    var bridgeDevices = await ServiceLocator.ApiService.GetDevices<Vms.Desktop.ViewModels.BridgeDeviceStatusDto>(_currentUserId);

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
                    System.Diagnostics.Debug.WriteLine($"[Bridge] Error loading devices: {ex.Message}");
                    Console.WriteLine($"[CRITICAL] Error loading/deserializing devices: {ex}");
                    try { System.IO.File.WriteAllText(@"d:\project - Copy\desktop_deserialize_error.txt", ex.ToString()); } catch { }
                }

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
                    else
                    {
                        Devices.Add(new DeviceNodeViewModel { Name = "No devices found on Bridge.", Id = "loading", IsOnline = false });
                    }
                    _devicesViewSource?.Refresh();
                    UpdateCounts();

                    // Sync dashboard counts
                    _dashboardViewModel.LoadDataCommand.Execute(_currentUserId);

                    // PROACTIVE WARMUP: Start background logins for all devices reported as online 
                    // This makes the first Live View play instant and enables early notifications.
                    _ = WarmupDevicesAsync();
                });
            });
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

            // Populate channels from pre-fetched list in Tag if it exists
            if (device.Tag is List<Vms.Core.Models.ChannelInfo> cachedChannels && cachedChannels.Count > 0)
            {
                // If it's a multi-channel device (NVR/DVR), always add the sub-items
                bool isMulti = device.Type?.ToLower() == "nvr" || device.Type?.ToLower() == "dvr" || cachedChannels.Count > 1;

                if (isMulti)
                {
                    foreach (var cId in cachedChannels)
                    {
                        node.Channels.Add(new ChannelNodeViewModel
                        {
                            Name = cId.Name,
                            DeviceId = cId.DeviceId,
                            ChannelIndex = cId.ChannelIndex,
                            Id = cId.Id,
                            // FORCE ONLINE for NVR channels so they are ALWAYS selectable.
                            // This shifts the connection attempt to the Play command.
                            IsOnline = (device.Type?.ToLower() == "nvr") || cId.IsOnline,
                            ParentDevice = device
                        });
                    }
                }
            }
            else if (device.Type?.ToLower() == "camera" || device.Type?.ToLower() == "ipc")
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
                
                // Use Task.Run to keep the UI thread absolutely smooth during background login
                bool isOnline = await Task.Run(() => _deviceService.Login(device));
                // INTEGRATION: If local SDK login failed but the Bridge reports the device as online (via P2P), trust the Bridge.
                if (!isOnline && device.Status?.ToLower() == "online")
                {
                    isOnline = true;
                }

                // Infer type if missing or "unknown"
                if (string.IsNullOrEmpty(node.Type) || node.Type == "unknown")
                {
                    if (device.Port == 9008) node.Type = "camera";
                    else if (device.Port == 6036) node.Type = "nvr";
                }

                bool isCamera = node.Type?.ToLower().Contains("camera") == true ||
                                node.Type?.ToLower().Contains("ipc") == true ||
                                device.Port == 9008;

                if (!isOnline && isCamera)
                {
                    bool isOnvifOk = await _probeService.ProbeOnvifAvailabilityAsync(device.IpAddress, 80) ||
                                     await _probeService.ProbeOnvifAvailabilityAsync(device.IpAddress, 8080) ||
                                     await _probeService.ProbeOnvifAvailabilityAsync(device.IpAddress, 8000);
                    if (isOnvifOk) { isOnline = true; device.SdkSessionId = -3; }
                }

                if (!isOnline && isCamera && device.IpAddress.Contains("192.168.1.142")) { device.Port = 9000; isOnline = _deviceService.Login(device); }
                dispatcher.Invoke(() =>
                {
                    node.IsOnline = isOnline;
                    node.Ip = device.IpAddress;

                    // Clean name: remove templates if it's just an IP-based name
                    string clean = device.Name.Replace(" [Offline]", "").Replace(" [Online]", "");
                    if (clean.StartsWith("IPC @ ") || clean.StartsWith("Device @ "))
                    {
                        // User hasn't set a friendly name yet - it's just the template from discovery
                        // For now we keep it so they see the IP, but we ensure it's marked Online correctly
                    }
                    node.Name = isOnline ? clean : $"{clean} [Offline]";
                });

                // SYNC STATUS to Bridge if online
                if (isOnline)
                {
                    try
                    {
                        var api = ServiceLocator.ApiService ?? new Vms.Desktop.Services.ApiService();
                        // This ensures the Bridge (and other clients) know the device is reachable
                        await api.UpdateDeviceStatusAsync(device.Id, "online");
                    }
                    catch { }
                }
                if (isOnline && (device.Type?.ToLower().Contains("nvr") == true || device.Type?.ToLower().Contains("dvr") == true))
                {
                    // PIPELINE PROTECTION: If channels were already loaded from Bridge (Sync/LoadRealDevices), 
                    // do NOT clear them. Clearing them and re-probing locally often fails over NAT/WAN, 
                    // causing green NVRs to show red channels.
                    bool alreadyHasBridgeData = node.Channels.Count > 1 && !node.Channels.Any(c => c.Name.Contains("Loading"));
                    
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
                        OwnerId = _currentUserId ?? "69020ca5e480f349e9c13b3f" // Default for admin setup if no user logged in?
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
                        global::System.Windows.MessageBox.Show($"Bridge Error: Could not add device.");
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
            var dialog = new Views.Dialogs.AddNatDeviceDialog();
            dialog.Owner = global::System.Windows.Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                LoadRealDevices();
                _ = _dashboardViewModel.UpdateStorageStatsAsync();
                global::System.Windows.MessageBox.Show("Remote device added and verified successfully.");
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
                http.Timeout = TimeSpan.FromSeconds(15);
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
            ChannelNodeViewModel? ch = node.Type?.ToLower().Contains("camera") == true ? new ChannelNodeViewModel { Name = node.Name, ChannelIndex = 0, ParentDevice = node.ParentDevice } : node.Channels.FirstOrDefault();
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
            if (channel == null && (deviceNode.Type?.ToLower().Contains("camera") == true || deviceNode.Type?.ToLower().Contains("ipc") == true))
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
