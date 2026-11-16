using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Input;
using Vms.Core.Services;
using Vms.Core.Models;

namespace Vms.Desktop.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _totalDevices;

        [ObservableProperty]
        private int _onlineDevices;

        [ObservableProperty]
        private int _offlineDevices;

        [ObservableProperty]
        private int _totalNvrs;

        [ObservableProperty]
        private int _totalCameras;

        [ObservableProperty]
        private int _todayEvents;

        [ObservableProperty]
        private string _storageUsage = "0 GB / 0 GB";

        [ObservableProperty]
        private double _storagePercentage;

        [ObservableProperty]
        private string _storageColor = "#10B981"; // Green (Default Good)

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _isUpdateAvailable;

        [ObservableProperty]
        private string _updateVersion = string.Empty;

        [ObservableProperty]
        private string _updateReleaseNotes = string.Empty;

        public ICommand NavigateToUpdatesCommand { get; }

        public ObservableCollection<DeviceNodeViewModel> Devices { get; }
        public ObservableCollection<RecentEventViewModel> RecentEvents { get; }
        public ObservableCollection<NvrStorageViewModel> NvrStorages { get; } = new();

        public DashboardViewModel(ObservableCollection<DeviceNodeViewModel> devices, Action navigateToUpdates)
        {
            Devices = devices;
            NavigateToUpdatesCommand = new RelayCommand(navigateToUpdates);

            Devices.CollectionChanged += (s, e) => {
                if (e.NewItems != null) {
                    foreach (var item in e.NewItems.Cast<DeviceNodeViewModel>())
                        item.PropertyChanged += (s2, e2) => { if (e2.PropertyName == nameof(DeviceNodeViewModel.IsOnline)) OnDeviceStatusChanged(item); };
                }
                UpdateDashboardStats();
            };
            
            // Initial wireup for existing items
            foreach (var item in Devices)
                item.PropertyChanged += (s, e) => { if (e.PropertyName == nameof(DeviceNodeViewModel.IsOnline)) OnDeviceStatusChanged(item); };
            
            RecentEvents = new ObservableCollection<RecentEventViewModel>();
            UpdateDashboardStats();
            // NOTE: Do NOT call LoadDataAsync() here without an ownerId — doing so would
            // fetch ALL devices before the user is logged in. Stats are loaded by
            // SuperVmsMainViewModel.LoadRealDevices() which calls LoadDataCommand.Execute(_currentUserId)
            // after login is complete.

            // Listen for global alarms for the "Recent Events" section
            ServiceLocator.DeviceService.AlarmReceived += OnAlarmReceived;
        }

        public void TriggerUpdateNotification(string version, string releaseNotes)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                UpdateVersion = version;
                UpdateReleaseNotes = releaseNotes;
                IsUpdateAvailable = true;
            });
        }


        public void OnAlarmReceived(AlarmInfo alarm)
        {
            global::System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                var deviceNode = Devices.FirstOrDefault(d => 
                    d.Id == alarm.DeviceId || 
                    d.Name.Equals(alarm.DeviceName, StringComparison.OrdinalIgnoreCase) ||
                    d.ParentDevice?.Id == alarm.DeviceId ||
                    d.ParentDevice?.CloudId == alarm.DeviceId ||
                    d.ParentDevice?.IpAddress == alarm.DeviceId)
                    ?? Devices.FirstOrDefault(d => d.Id.Contains(alarm.DeviceId) || (d.ParentDevice?.CloudId?.Contains(alarm.DeviceId) == true));

                string deviceName = deviceNode?.Name ?? alarm.DeviceName;
                if (string.IsNullOrWhiteSpace(deviceName) || deviceName == alarm.DeviceId || deviceName.Contains("-4e90-") || deviceName.Contains("-d5d13"))
                    deviceName = deviceNode?.Name ?? "NVR Device";

                bool isStandaloneCamera = false;
                string channelName = "";

                if (deviceNode != null)
                {
                    var chNode = deviceNode.Channels.FirstOrDefault(c => c.ChannelIndex == alarm.Channel)
                                 ?? deviceNode.Channels.ElementAtOrDefault(alarm.Channel);
                    if (chNode != null && !string.IsNullOrWhiteSpace(chNode.Name))
                        channelName = chNode.Name;
                    else if (deviceNode.Channels.Count > 1)
                        channelName = $"Channel {alarm.Channel + 1}";

                    isStandaloneCamera = deviceNode.Type?.ToLower().Contains("ipc") == true || 
                                         deviceNode.Type?.ToLower().Contains("camera") == true || 
                                         deviceNode.Type?.ToLower().Contains("ptz") == true;
                    if (!isStandaloneCamera && !string.IsNullOrWhiteSpace(deviceNode.Name))
                    {
                        string nameLower = deviceNode.Name.ToLower();
                        if (nameLower.Contains("ptz") || nameLower.Contains("ipc") || nameLower.Contains("camera"))
                            isStandaloneCamera = true;
                    }
                }

                var targetDeviceId = deviceNode?.Id ?? alarm.DeviceId;
                var existing = RecentEvents.FirstOrDefault(e => e.DeviceId == targetDeviceId && e.ChannelIndex == alarm.Channel && e.Type == alarm.AlarmType && Math.Abs((e.Timestamp - alarm.Timestamp).TotalSeconds) < 2);
                if (existing == null)
                {
                    RecentEvents.Insert(0, new RecentEventViewModel
                    {
                        Type = alarm.AlarmType,
                        DeviceId = targetDeviceId,
                        DeviceName = deviceName,
                        ChannelIndex = alarm.Channel,
                        ChannelName = channelName,
                        Timestamp = alarm.Timestamp,
                        Severity = alarm.AlarmType == "Motion" ? "Medium" : "High",
                        IsPlaybackSupported = !isStandaloneCamera
                    });
                    
                    while (RecentEvents.Count > 10) RecentEvents.RemoveAt(RecentEvents.Count - 1);
                }
                
                TodayEvents = Math.Max(TodayEvents + 1, RecentEvents.Count);
            });
        }

        public void SyncFromAlarmLogs(IEnumerable<AlarmEventViewModel> alarmLogs)
        {
            global::System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                foreach (var log in alarmLogs)
                {
                    var deviceNode = Devices.FirstOrDefault(d => 
                        d.Name.Equals(log.DeviceName, StringComparison.OrdinalIgnoreCase) || 
                        d.Id == log.DeviceName ||
                        d.ParentDevice?.CloudId == log.DeviceName)
                        ?? Devices.FirstOrDefault(d => log.DeviceName.Contains("-4e90-") || log.DeviceName.Contains("-d5d13"));

                    string deviceName = deviceNode?.Name ?? log.DeviceName;
                    if (string.IsNullOrWhiteSpace(deviceName) || deviceName.Contains("-4e90-") || deviceName.Contains("-d5d13"))
                        deviceName = deviceNode?.Name ?? "NVR Device";

                    string channelName = log.ChannelName;
                    if (string.IsNullOrWhiteSpace(channelName) && deviceNode != null && deviceNode.Channels.Count > 0)
                        channelName = deviceNode.Channels.FirstOrDefault()?.Name ?? "Channel 1";

                    if (!RecentEvents.Any(e => e.DeviceName == deviceName && e.Type == log.AlarmType && Math.Abs((e.Timestamp - log.Timestamp).TotalSeconds) < 2))
                    {
                        RecentEvents.Add(new RecentEventViewModel
                        {
                            Type = log.AlarmType,
                            DeviceId = deviceNode?.Id ?? "",
                            DeviceName = deviceName,
                            ChannelName = channelName,
                            Timestamp = log.Timestamp,
                            Severity = log.Severity,
                            IsPlaybackSupported = true
                        });
                    }
                }
                TodayEvents = Math.Max(TodayEvents, RecentEvents.Count);
            });
        }

        private void OnDeviceStatusChanged(DeviceNodeViewModel device)
        {
            UpdateDashboardStats();
            // If an NVR just came online, trigger a storage refresh
            if (device.IsOnline && (device.Type?.ToLower().Contains("nvr") == true || device.Name?.ToLower().Contains("nvr") == true))
            {
                _ = UpdateStorageStatsAsync();
            }
        }

        private void UpdateDashboardStats()
        {
            if (Devices == null) return;

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher != null && !dispatcher.CheckAccess())
            {
                dispatcher.Invoke(UpdateDashboardStats);
                return;
            }

            var realDevices = Devices.Where(d => d.Id != "loading").ToList();
            TotalDevices = realDevices.Count;
            OnlineDevices = realDevices.Count(d => d.IsOnline); 
            OfflineDevices = TotalDevices - OnlineDevices;
            TotalNvrs = realDevices.Count(d => (d.Type != null && d.Type.ToLower() == "nvr") || d.Name.ToLower().Contains("nvr") || d.ParentDevice?.ChannelCount > 1); 
            TotalCameras = TotalDevices - TotalNvrs;
        }

        private bool _isUpdatingStorage;
        public async Task UpdateStorageStatsAsync()
        {
            if (_isUpdatingStorage) return;
            _isUpdatingStorage = true;
            try
            {
                // Small delay to allow multiple online events to batch
                await Task.Delay(2000);
                
                long totalCap = 0;
                long totalFree = 0;
                bool foundNvr = false;

                var tempStorages = new List<NvrStorageViewModel>();

                foreach (var devNode in Devices.ToList())
                {
                    if (devNode.IsOnline && (devNode.Type?.ToLower().Contains("nvr") == true || devNode.Name?.ToLower().Contains("nvr") == true))
                    {
                        foundNvr = true;
                        
                        // Priority 1: Use cached storage from Bridge load if available
                        var storage = devNode.ParentDevice?.Storage;
                        
                        // Priority 2: Fetch if not available or forced
                        if (storage == null || storage.TotalCapacityBytes <= 0)
                        {
                            storage = await ServiceLocator.DeviceService.GetStorageInfoAsync(devNode.ParentDevice!);
                        }

                        if (storage != null)
                        {
                            if (storage.TotalCapacityBytes > 0)
                            {
                                totalCap += storage.TotalCapacityBytes;
                                totalFree += storage.FreeSpaceBytes;
                                
                                // Update individual node for UI display on Device Cards
                                devNode.StoragePercentage = storage.UsedPercentage;
                                double gb_used = (storage.TotalCapacityBytes - storage.FreeSpaceBytes) / (1024.0 * 1024 * 1024);
                                double gb_total = storage.TotalCapacityBytes / (1024.0 * 1024 * 1024);
                                devNode.StorageText = $"{gb_used:F1} / {gb_total:F0} GB";
                                devNode.HasStorageData = true;

                                // Create separate NVR item
                                double capBytes = storage.TotalCapacityBytes;
                                double freeBytes = storage.FreeSpaceBytes;
                                double usedBytes = capBytes - freeBytes;
                                double pct = storage.UsedPercentage;

                                string usageStr;
                                if (capBytes >= (1024L * 1024 * 1024 * 1024))
                                {
                                    double totalTb = capBytes / (1024.0 * 1024.0 * 1024.0 * 1024.0);
                                    double usedTb = usedBytes / (1024.0 * 1024.0 * 1024.0 * 1024.0);
                                    usageStr = $"{usedTb:F1} TB / {totalTb:F1} TB ({pct:F0}%)";
                                }
                                else
                                {
                                    double totalGb = capBytes / (1024.0 * 1024.0 * 1024.0);
                                    double usedGb = usedBytes / (1024.0 * 1024.0 * 1024.0);
                                    usageStr = $"{usedGb:F1} GB / {totalGb:F1} GB ({pct:F0}%)";
                                }

                                string col = pct < 80 ? "#10B981" : (pct < 95 ? "#F59E0B" : "#EF4444");

                                tempStorages.Add(new NvrStorageViewModel
                                {
                                    NvrName = string.IsNullOrWhiteSpace(devNode.Name) ? "NVR Device" : devNode.Name,
                                    StorageUsage = usageStr,
                                    StoragePercentage = pct,
                                    StorageColor = col
                                });
                            }
                            else
                            {
                                // Device is online but has no HDD/storage capacity
                                devNode.StoragePercentage = 0;
                                devNode.StorageText = "No Disk";
                                devNode.HasStorageData = true;

                                tempStorages.Add(new NvrStorageViewModel
                                {
                                    NvrName = string.IsNullOrWhiteSpace(devNode.Name) ? "NVR Device" : devNode.Name,
                                    StorageUsage = "No Disk / 0 GB (0%)",
                                    StoragePercentage = 0,
                                    StorageColor = "#EF4444" // Red indicator for lack of recording capacity
                                });
                            }
                        }
                    }
                }

                global::System.Windows.Application.Current?.Dispatcher?.Invoke(() =>
                {
                    NvrStorages.Clear();
                    if (tempStorages.Count > 0)
                    {
                        foreach (var item in tempStorages) NvrStorages.Add(item);
                    }
                    else if (foundNvr)
                    {
                        NvrStorages.Add(new NvrStorageViewModel { NvrName = "Synchronizing NVRs...", StorageUsage = "Synchronizing Data...", StoragePercentage = 0, StorageColor = "#3B82F6" });
                    }
                    else
                    {
                        NvrStorages.Add(new NvrStorageViewModel { NvrName = "No Disk Data", StorageUsage = "No NVR Disks Available", StoragePercentage = 0, StorageColor = "#64748B" });
                    }
                });

                if (totalCap > 0)
                {
                    double totalTb = totalCap / (1024.0 * 1024.0 * 1024.0 * 1024.0);
                    double usedTb = (totalCap - totalFree) / (1024.0 * 1024.0 * 1024.0 * 1024.0);
                    double pct = (usedTb / totalTb) * 100.0;
                    
                    StoragePercentage = pct;
                    
                    // Smart Unit Display: Show TB if >= 1TB, else GB
                    if (totalCap >= (1024L * 1024 * 1024 * 1024))
                    {
                        StorageUsage = $"{usedTb:F1} TB / {totalTb:F1} TB ({pct:F0}%)";
                    }
                    else
                    {
                        double totalGb = totalCap / (1024.0 * 1024.0 * 1024.0);
                        double usedGb = (totalCap - totalFree) / (1024.0 * 1024.0 * 1024.0);
                        StorageUsage = $"{usedGb:F1} GB / {totalGb:F1} GB ({pct:F0}%)";
                    }

                    if (pct < 80) StorageColor = "#10B981"; 
                    else if (pct < 95) StorageColor = "#F59E0B"; 
                    else StorageColor = "#EF4444"; 
                }
                else if (foundNvr)
                {
                    // If NVRs are found but storage is still zero, show synchronizing state instead of fake data
                    StorageUsage = "Synchronizing Data...";
                    StoragePercentage = 0;
                    StorageColor = "#3B82F6"; // Enterprise Information Blue
                }
                else
                {
                    StorageUsage = "No Disk Data";
                    StoragePercentage = 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Dashboard] Storage Update Error: {ex.Message}");
            }
            finally
            {
                _isUpdatingStorage = false;
            }
        }

        private void LoadMockEvents()
        {
            RecentEvents.Clear();
            RecentEvents.Add(new RecentEventViewModel { Type = "Motion Detection", DeviceName = "Front Door", Timestamp = DateTime.Now.AddMinutes(-5), Severity = "Low" });
            RecentEvents.Add(new RecentEventViewModel { Type = "Line Crossing", DeviceName = "Parking Area", Timestamp = DateTime.Now.AddMinutes(-12), Severity = "Medium" });
            RecentEvents.Add(new RecentEventViewModel { Type = "Device Offline", DeviceName = "NVR East", Timestamp = DateTime.Now.AddMinutes(-34), Severity = "High" });
            TodayEvents = 24;
            StorageUsage = "1.2 TB / 4.0 TB";
            StoragePercentage = 30;

            NvrStorages.Clear();
            NvrStorages.Add(new NvrStorageViewModel { NvrName = "Main NVR (HQ)", StorageUsage = "1.2 TB / 2.0 TB (60%)", StoragePercentage = 60, StorageColor = "#10B981" });
            NvrStorages.Add(new NvrStorageViewModel { NvrName = "Backup NVR (East)", StorageUsage = "1.8 TB / 2.0 TB (90%)", StoragePercentage = 90, StorageColor = "#F59E0B" });
        }

        [RelayCommand]
        public async Task LoadDataAsync(string? ownerId = null)
        {
            IsLoading = true;
            try
            {
                UpdateDashboardStats();
                await UpdateStorageStatsAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Dashboard] Error: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void ViewPlayback(RecentEventViewModel incident)
        {
            if (incident == null) return;
            
            System.Windows.Application.Current.Dispatcher.BeginInvoke(() => {
                var mainVm = System.Windows.Application.Current.MainWindow.DataContext as SuperVmsMainViewModel;
                if (mainVm != null)
                {
                    var notification = new NotificationItem {
                        DeviceId = incident.DeviceId,
                        ChannelIndex = incident.ChannelIndex,
                        Timestamp = incident.Timestamp,
                        CameraName = incident.DeviceName
                    };
                    if (mainVm.ViewPlaybackFromNotificationCommand.CanExecute(notification))
                        mainVm.ViewPlaybackFromNotificationCommand.Execute(notification);
                }
            });
        }
    }

    public partial class RecentEventViewModel : ObservableObject
    {
        public string Type { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public int ChannelIndex { get; set; }
        public string ChannelName { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Severity { get; set; } = string.Empty;
        public bool IsPlaybackSupported { get; set; } = true;
        
        public string TimeLabel => Timestamp.ToString("HH:mm:ss");

        public string DeviceDisplayInfo
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ChannelName)) return DeviceName;
                return $"{DeviceName} - {ChannelName}";
            }
        }
    }

    public partial class NvrStorageViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _nvrName = string.Empty;

        [ObservableProperty]
        private string _storageUsage = string.Empty;

        [ObservableProperty]
        private double _storagePercentage;

        [ObservableProperty]
        private string _storageColor = "#10B981";
    }
}
