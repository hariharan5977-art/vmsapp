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

        public ObservableCollection<DeviceNodeViewModel> Devices { get; }
        public ObservableCollection<RecentEventViewModel> RecentEvents { get; }

        public DashboardViewModel(ObservableCollection<DeviceNodeViewModel> devices)
        {
            Devices = devices;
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

        private void OnAlarmReceived(AlarmInfo alarm)
        {
            global::System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var deviceNode = Devices.FirstOrDefault(d => d.Id == alarm.DeviceId);
                bool isStandaloneCamera = false;
                
                string channelName = "";
                if (deviceNode != null)
                {
                    var chNode = deviceNode.Channels.FirstOrDefault(c => c.ChannelIndex == alarm.Channel);
                    if (chNode != null && !string.IsNullOrWhiteSpace(chNode.Name))
                        channelName = chNode.Name;

                    isStandaloneCamera = deviceNode.Type?.ToLower().Contains("ipc") == true || 
                                         deviceNode.Type?.ToLower().Contains("camera") == true || 
                                         deviceNode.Type?.ToLower().Contains("ptz") == true;
                    // Additional safety check based on device name itself containing the word ptz or camera
                    if (!isStandaloneCamera && !string.IsNullOrWhiteSpace(deviceNode.Name))
                    {
                        string nameLower = deviceNode.Name.ToLower();
                        if (nameLower.Contains("ptz") || nameLower.Contains("ipc") || nameLower.Contains("camera"))
                            isStandaloneCamera = true;
                    }
                }

                RecentEvents.Insert(0, new RecentEventViewModel
                {
                    Type = alarm.AlarmType,
                    DeviceId = alarm.DeviceId,
                    DeviceName = alarm.DeviceName,
                    ChannelIndex = alarm.Channel,
                    ChannelName = channelName,
                    Timestamp = alarm.Timestamp,
                    Severity = alarm.AlarmType == "Motion" ? "Medium" : "High",
                    IsPlaybackSupported = !isStandaloneCamera
                });
                
                // Keep only last 10
                while (RecentEvents.Count > 10) RecentEvents.RemoveAt(RecentEvents.Count - 1);
                TodayEvents++;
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

            TotalDevices = Devices.Count;
            OnlineDevices = Devices.Count(d => d.IsOnline); 
            OfflineDevices = TotalDevices - OnlineDevices;
            TotalNvrs = Devices.Count(d => (d.Type != null && d.Type.ToLower() == "nvr") || d.Name.ToLower().Contains("nvr")); 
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

                        if (storage != null && storage.TotalCapacityBytes > 0)
                        {
                            totalCap += storage.TotalCapacityBytes;
                            totalFree += storage.FreeSpaceBytes;
                            
                            // Update individual node for UI display on Device Cards
                            devNode.StoragePercentage = storage.UsedPercentage;
                            double gb_used = (storage.TotalCapacityBytes - storage.FreeSpaceBytes) / (1024.0 * 1024 * 1024);
                            double gb_total = storage.TotalCapacityBytes / (1024.0 * 1024 * 1024);
                            devNode.StorageText = $"{gb_used:F1} / {gb_total:F0} GB";
                            devNode.HasStorageData = true;
                        }
                    }
                }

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
        }

        [RelayCommand]
        public async Task LoadDataAsync(string? ownerId = null)
        {
            IsLoading = true;
            try
            {
                var bridgeDevices = await ServiceLocator.ApiService.GetDevices<Vms.Desktop.ViewModels.BridgeDeviceStatusDto>(ownerId);

                // SYNC Logic: If the API returned nothing (maybe due to ownerId filtering) 
                // but the Sidebar HAS devices, we use the local collection to compute stats.
                if (bridgeDevices.Count == 0 && Devices.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine("[Dashboard] API returned nothing, using local device collection for stats.");
                    TotalDevices = Devices.Count;
                    TotalNvrs = Devices.Count(d => d.Type?.ToLower().Contains("nvr") == true || d.ParentDevice?.ChannelCount > 1);
                    TotalCameras = TotalDevices - TotalNvrs;
                    OnlineDevices = Devices.Count(d => d.IsOnline);
                    OfflineDevices = TotalDevices - OnlineDevices;
                }
                else if (bridgeDevices.Count > 0)
                {
                    TotalDevices = bridgeDevices.Count;
                    TotalNvrs = bridgeDevices.Count(d => 
                        (d.Type?.ToLower() == "nvr") || 
                        (d.Channels > 1) ||
                        (d.Name?.ToLower().Contains("nvr") == true));
                        
                    TotalCameras = TotalDevices - TotalNvrs;
                        
                    OnlineDevices = bridgeDevices.Count(d => d.Status?.ToLower() == "online");
                    OfflineDevices = TotalDevices - OnlineDevices;

                    // Update storage/status back to nodes
                    foreach (var bDev in bridgeDevices) {
                        var existing = Devices.FirstOrDefault(d => d.Id == bDev.Id);
                        if (existing != null && existing.ParentDevice != null) {
                            existing.ParentDevice.Storage = bDev.Storage;
                            if (bDev.Status?.ToLower() == "online") existing.IsOnline = true;
                        }
                    }
                }
                _ = UpdateStorageStatsAsync();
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
}
