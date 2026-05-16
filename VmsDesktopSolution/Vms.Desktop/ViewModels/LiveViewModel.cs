using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Vms.Core.Models;
using Vms.Core.Services;

namespace Vms.Desktop.ViewModels
{
    public partial class LiveViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _rows = 2;

        [ObservableProperty]
        private int _columns = 2;

        [ObservableProperty]
        private LiveTileViewModel? _selectedTile;

        [ObservableProperty]
        private bool _isSidebarVisible = true; // Kept for MainViewModel fullscreen binding

        [ObservableProperty]
        private bool _isLeftSidebarVisible = true;

        [ObservableProperty]
        private bool _isRightSidebarVisible = true;
        
        [ObservableProperty]
        private int _ptzSpeed = 4; // Default speed 4 for a balanced experience
        
        [ObservableProperty]
        private ObservableCollection<string> _ptzPresets = new() { "Preset 1" };
        
        private readonly Dictionary<string, ObservableCollection<string>> _presetCache = new();
        
        [ObservableProperty]
        private string _selectedPreset = "Preset 1";

        private int _lastRows = 2;
        private int _lastCols = 2;
        private bool _isMaximizedMode = false;
        private bool _lastLeftVisible = true;
        private bool _lastRightVisible = true;

        partial void OnIsSidebarVisibleChanged(bool value)
        {
            IsLeftSidebarVisible = value;
            IsRightSidebarVisible = value;
        }

        partial void OnSelectedTileChanged(LiveTileViewModel? oldValue, LiveTileViewModel? newValue)
        {
            if (oldValue != null) oldValue.IsSelected = false;
            if (newValue == null) return;
            
            newValue.IsSelected = true;
            
            // Sync the dynamic preset list for this camera
            var ip = newValue.ActiveChannel?.ParentDevice?.IpAddress;
            if (!string.IsNullOrEmpty(ip))
            {
                if (!_presetCache.TryGetValue(ip, out var list))
                {
                    list = new ObservableCollection<string> { "Preset 1" };
                    _presetCache[ip] = list;
                }
                PtzPresets = list;
            }
        }

        public ObservableCollection<DeviceNodeViewModel> Devices { get; }
        public ObservableCollection<LiveTileViewModel> LiveTiles { get; } = new();

        public RelayCommand LoadRealDevicesCommand { get; }
        public RelayCommand SyncDevicesCommand { get; }
        public event Action? ReloadDevicesRequested;
        public event Action? SyncDevicesRequested;

        public LiveViewModel(ObservableCollection<DeviceNodeViewModel> devices)
        {
            Devices = devices;
            LoadRealDevicesCommand = new RelayCommand(() => ReloadDevicesRequested?.Invoke());
            SyncDevicesCommand = new RelayCommand(() => SyncDevicesRequested?.Invoke());
            UpdateLayoutInternal(2, 2);
        }

        [RelayCommand]
        public void ToggleLeftSidebar() => IsLeftSidebarVisible = !IsLeftSidebarVisible;

        [RelayCommand]
        public void ToggleRightSidebar() => IsRightSidebarVisible = !IsRightSidebarVisible;

        [RelayCommand]
        public void UpdateLayout(string layout)
        {
            _isMaximizedMode = false;
            var parts = layout.Split('×'); 
            if (parts.Length != 2) parts = layout.Split('x');
            
            if (parts.Length == 2 && int.TryParse(parts[0], out int r) && int.TryParse(parts[1], out int c))
            {
                _lastRows = r;
                _lastCols = c;
                UpdateLayoutInternal(r, c);
            }
        }

        [RelayCommand]
        public void ToggleTileFullscreen()
        {
            if (SelectedTile == null) return;

            // Reset zoom when entering/exiting maximized tile mode to prevent zoom bleed
            foreach (var tile in LiveTiles) tile.ResetZoom();

            if (!_isMaximizedMode)
            {
                // Backup current layout
                _lastRows = Rows;
                _lastCols = Columns;
                _lastLeftVisible = IsLeftSidebarVisible;
                _lastRightVisible = IsRightSidebarVisible;
                
                // Switch to 1x1 with only the selected tile
                var currentTile = SelectedTile;
                UpdateLayoutInternal(1, 1);
                LiveTiles[0].ActiveChannel = currentTile.ActiveChannel;
                LiveTiles[0].Title = currentTile.Title;
                _isMaximizedMode = true;
                
                IsSidebarVisible = false;
                IsLeftSidebarVisible = false;
                IsRightSidebarVisible = false;
            }
            else
            {
                // Restore previous layout
                var maximizedChannel = LiveTiles[0].ActiveChannel;
                UpdateLayoutInternal(_lastRows, _lastCols);
                _isMaximizedMode = false;
                
                IsSidebarVisible = true;
                IsLeftSidebarVisible = _lastLeftVisible;
                IsRightSidebarVisible = _lastRightVisible;
            }
        }

        [RelayCommand]
        public void ToggleGridFullscreen()
        {
            // Reset zoom when toggling grid view layout
            foreach (var tile in LiveTiles) tile.ResetZoom();

            IsSidebarVisible = !IsSidebarVisible;
            IsLeftSidebarVisible = IsSidebarVisible;
            IsRightSidebarVisible = IsSidebarVisible;
        }

        private void UpdateLayoutInternal(int r, int c)
        {
            // Reset zoom on existing tiles when updating grid structure
            foreach (var tile in LiveTiles) tile.ResetZoom();

            Rows = r;
            Columns = c;
            int totalNeeded = r * c;
            
            while (LiveTiles.Count > totalNeeded)
                LiveTiles.RemoveAt(LiveTiles.Count - 1);
            
            while (LiveTiles.Count < totalNeeded)
                LiveTiles.Add(new LiveTileViewModel());

            if (SelectedTile == null && LiveTiles.Count > 0)
            SelectedTile = LiveTiles[0];
        }

        [RelayCommand]
        public void PlayChannel(ChannelNodeViewModel? channel)
        {
            if (channel == null) return;

            LiveTileViewModel? targetTile = null;

            // 1. If currently selected tile is empty, use it
            if (SelectedTile != null && SelectedTile.ActiveChannel == null)
            {
                targetTile = SelectedTile;
            }

            // 2. Otherwise find the first empty tile
            if (targetTile == null)
            {
                targetTile = LiveTiles.FirstOrDefault(t => t.ActiveChannel == null);
            }

            // 3. Still nothing? Use the one after SelectedTile (cycle)
            if (targetTile == null && SelectedTile != null)
            {
                int idx = LiveTiles.IndexOf(SelectedTile);
                int nextIdx = (idx + 1) % LiveTiles.Count;
                targetTile = LiveTiles[nextIdx];
            }

            // 4. Fallback to first tile
            if (targetTile == null && LiveTiles.Count > 0)
            {
                targetTile = LiveTiles[0];
            }

            if (targetTile != null)
            {
                // Set the channel
                targetTile.ActiveChannel = channel;
                
                // Keep the selection on the tile that just started playing!
                // This ensures PTZ buttons (which use SelectedTile) work immediately.
                SelectedTile = targetTile;
            }
            UpdatePlayingStates();
        }

        [RelayCommand]
        public void PlayDeviceChannels(DeviceNodeViewModel? device)
        {
            if (device == null) return;

            // 1. Stop all current streams as per user request ("by closing the previoulsy streaming live videos")
            StopAll();

            // 2. Determine channels to play
            var channelsToPlay = new List<ChannelNodeViewModel>();
            if (device.Channels.Count > 0)
            {
                // It's an NVR with sub-channels
                channelsToPlay.AddRange(device.Channels.Where(c => c.IsOnline));
                // Fallback to all if none are specifically marked online yet
                if (channelsToPlay.Count == 0) channelsToPlay.AddRange(device.Channels.Take(16));
            }
            else if (device.ParentDevice != null)
            {
                // It's a standalone camera
                channelsToPlay.Add(new ChannelNodeViewModel 
                { 
                    Name = device.Name, 
                    ChannelIndex = 0, 
                    ParentDevice = device.ParentDevice,
                    DeviceId = device.Id,
                    IsOnline = device.IsOnline 
                });
            }

            if (channelsToPlay.Count == 0) return;

            // 3. Update layout if needed to fit channels
            if (channelsToPlay.Count > 36) UpdateLayoutInternal(8, 8);
            else if (channelsToPlay.Count > 25) UpdateLayoutInternal(6, 6);
            else if (channelsToPlay.Count > 16) UpdateLayoutInternal(5, 5);
            else if (channelsToPlay.Count > 9) UpdateLayoutInternal(4, 4);
            else if (channelsToPlay.Count > 4) UpdateLayoutInternal(3, 3);
            else if (channelsToPlay.Count > 1) UpdateLayoutInternal(2, 2);
            else UpdateLayoutInternal(1, 1);

            // 4. Play channels onto tiles
            int tileIdx = 0;
            foreach (var ch in channelsToPlay)
            {
                if (tileIdx < LiveTiles.Count)
                {
                    LiveTiles[tileIdx].ActiveChannel = ch;
                    tileIdx++;
                }
            }

            // Select the first tile by default
            if (LiveTiles.Count > 0) SelectedTile = LiveTiles[0];

            UpdatePlayingStates();
        }

        public void PtzCommand(string cmd)
        {
            if (SelectedTile?.ActiveChannel?.ParentDevice == null) return;
            if (string.IsNullOrEmpty(SelectedTile.SessionKey)) return;

            bool stop = cmd.EndsWith("_STOP");
            string baseCmd = stop ? cmd.Substring(0, cmd.Length - 5) : cmd;
            int command = MapBaseCmdToSdk(baseCmd);

            ServiceLocator.LiveService.PtzControl(
                SelectedTile.ActiveChannel.ParentDevice,
                SelectedTile.ActiveChannel.ChannelIndex,
                command,
                PtzSpeed, // Use selected speed
                stop);
        }

        public void PtzStop()
        {
            if (SelectedTile?.ActiveChannel?.ParentDevice == null || string.IsNullOrEmpty(SelectedTile.SessionKey)) return;
            
            // Send a generic STOP command (command 0 in our mapping usually is handled as a no-op if stop flag is true)
            ServiceLocator.LiveService.PtzControl(
                SelectedTile.ActiveChannel.ParentDevice,
                SelectedTile.ActiveChannel.ChannelIndex,
                0, 
                0, 
                true);
        }

        [RelayCommand]
        public void GotoPreset()
        {
            if (SelectedTile?.ActiveChannel?.ParentDevice == null) return;
            int idx = ParsePresetIndex(SelectedPreset);
            ServiceLocator.LiveService.PtzPreset(
                SelectedTile.ActiveChannel.ParentDevice,
                SelectedTile.ActiveChannel.ChannelIndex,
                661, // PTZ_CMD_PRESET_GO
                idx);
        }

        [RelayCommand]
        public void SetPreset()
        {
            if (SelectedTile?.ActiveChannel?.ParentDevice == null) return;
            int idx = ParsePresetIndex(SelectedPreset);
            ServiceLocator.LiveService.PtzPreset(
                SelectedTile.ActiveChannel.ParentDevice,
                SelectedTile.ActiveChannel.ChannelIndex,
                660, // PTZ_CMD_PRESET_SET
                idx);

            // Dynamically add to the list if not present
            if (!PtzPresets.Contains(SelectedPreset))
            {
                PtzPresets.Add(SelectedPreset);
                // Also sort or maintain order? For now just append
            }
        }

        [RelayCommand]
        public void ClearPreset()
        {
            if (SelectedTile?.ActiveChannel?.ParentDevice == null) return;
            int idx = ParsePresetIndex(SelectedPreset);
            ServiceLocator.LiveService.PtzPreset(
                SelectedTile.ActiveChannel.ParentDevice,
                SelectedTile.ActiveChannel.ChannelIndex,
                662, // PTZ_CMD_PRESET_DEL
                idx);

            // Remove from the dynamic list
            if (PtzPresets.Count > 1) // Keep at least one if possible
            {
                PtzPresets.Remove(SelectedPreset);
                SelectedPreset = PtzPresets.FirstOrDefault() ?? "Preset 1";
            }
        }

        private int ParsePresetIndex(string presetStr)
        {
            if (string.IsNullOrEmpty(presetStr)) return 0;
            // Try to extract digits from string (e.g. "Preset 5" -> 5)
            var digits = new string(presetStr.Where(char.IsDigit).ToArray());
            if (int.TryParse(digits, out int num))
            {
                return Math.Max(0, num - 1);
            }
            return 0; // Fallback to slot 1
        }

        private int MapBaseCmdToSdk(string baseCmd)
        {
            return baseCmd switch
            {
                "UP" => 3, "DOWN" => 4, "LEFT" => 1, "RIGHT" => 2,
                "ZOOM_IN" => 12, "ZOOM_OUT" => 11,
                "FOCUS_NEAR" => 9, "FOCUS_FAR" => 10,
                "PTZ_UP_LEFT" => 5, "PTZ_UP_RIGHT" => 7,
                "PTZ_DOWN_LEFT" => 6, "PTZ_DOWN_RIGHT" => 8,
                _ => 0
            };
        }

        [RelayCommand]
        public void StopAll()
        {
            foreach (var tile in LiveTiles)
            {
                if (!string.IsNullOrEmpty(tile.SessionKey))
                {
                    ServiceLocator.LiveService.RequestStopLive(tile.SessionKey);
                    tile.SessionKey = string.Empty;
                }
                tile.ActiveChannel = null;
                tile.Title = "No Video";
            }
            UpdatePlayingStates();
        }

        [RelayCommand]
        public void StopSelectedTile()
        {
            if (SelectedTile != null)
            {
                if (!string.IsNullOrEmpty(SelectedTile.SessionKey))
                {
                    ServiceLocator.LiveService.RequestStopLive(SelectedTile.SessionKey);
                    SelectedTile.SessionKey = string.Empty;
                }
                SelectedTile.ActiveChannel = null;
                SelectedTile.Title = "No Video";
            }
            UpdatePlayingStates();
        }

        [RelayCommand]
        public void ToggleMic()
        {
            try { System.IO.File.AppendAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_talk_debug.log"), $"[{DateTime.Now:HH:mm:ss.fff}] [ViewModel] ToggleMic clicked. SelectedTile is {(SelectedTile != null ? "Not Null" : "Null")}\n"); } catch { }
            
            if (SelectedTile == null) return;

            var channel = SelectedTile.ActiveChannel;
            try { System.IO.File.AppendAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_talk_debug.log"), $"[{DateTime.Now:HH:mm:ss.fff}] [ViewModel] ActiveChannel is {(channel != null ? "Not Null" : "Null")}\n"); } catch { }
            
            if (channel?.ParentDevice == null)
            {
                System.Diagnostics.Debug.WriteLine("[Talk] No active channel selected.");
                return;
            }

            if (!SelectedTile.IsMicActive)
            {
                // Turn ON talk
                bool started = ServiceLocator.LiveService.StartTalk(channel.ParentDevice, channel.ChannelIndex);
                if (started)
                {
                    SelectedTile.IsMicActive = true;
                    System.Diagnostics.Debug.WriteLine($"[Talk] Started for {channel.Name} (ch={channel.ChannelIndex})");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[Talk] Failed to start - check SDK session");
                }
            }
            else
            {
                // Turn OFF talk
                ServiceLocator.LiveService.StopTalk(channel.ParentDevice);
                SelectedTile.IsMicActive = false;
                System.Diagnostics.Debug.WriteLine($"[Talk] Stopped for {channel.Name}");
            }
        }

        [RelayCommand]
        public void ToggleMute()
        {
            if (SelectedTile == null || string.IsNullOrEmpty(SelectedTile.SessionKey)) 
            {
                System.Diagnostics.Debug.WriteLine("[Mute] No tile or session key - cannot toggle");
                return;
            }
            
            // IsMuted true = sound is OFF, false = sound is ON
            SelectedTile.IsMuted = !SelectedTile.IsMuted;
            bool enableAudio = !SelectedTile.IsMuted; // enable when NOT muted
            System.Diagnostics.Debug.WriteLine($"[Mute] Tile '{SelectedTile.Title}' IsMuted={SelectedTile.IsMuted} → SetAudio(enable={enableAudio})");
            ServiceLocator.LiveService.SetAudio(SelectedTile.SessionKey, enableAudio, 100);
        }

        [RelayCommand]
        public void UpdateStreamType(string type)
        {
            if (SelectedTile == null || SelectedTile.ActiveChannel == null) return;

            StreamType newType = type == "Main" ? StreamType.Main : StreamType.Sub;
            if (SelectedTile.CurrentStreamType == newType) return;

            SelectedTile.CurrentStreamType = newType;
            // Force restart stream
            var channel = SelectedTile.ActiveChannel;
            SelectedTile.ActiveChannel = null;
            SelectedTile.ActiveChannel = channel;
            UpdatePlayingStates();
        }

        [RelayCommand]
        public void ToggleStreamType()
        {
            if (SelectedTile == null || SelectedTile.ActiveChannel == null) return;

            StreamType newType = (SelectedTile.CurrentStreamType == StreamType.Main) ? StreamType.Sub : StreamType.Main;
            SelectedTile.CurrentStreamType = newType;

            // Force restart stream
            var channel = SelectedTile.ActiveChannel;
            SelectedTile.ActiveChannel = null;
            SelectedTile.ActiveChannel = channel;
            UpdatePlayingStates();
            
            System.Diagnostics.Debug.WriteLine($"[StreamType] Toggled to {newType} for {channel.Name}");
        }

        [RelayCommand]
        public void TakeSnapshot()
        {
            if (SelectedTile == null || string.IsNullOrEmpty(SelectedTile.SessionKey)) return;

            try
            {
                string folder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "VMS_Snapshots");
                if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);

                string fileName = $"Snapshot_{SelectedTile.ActiveChannel?.Name ?? "Cam"}_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                string fullPath = System.IO.Path.Combine(folder, fileName);

                bool success = ServiceLocator.LiveService.CaptureSnapshot(SelectedTile.SessionKey, fullPath);
                if (success)
                {
                    System.Windows.MessageBox.Show($"Snapshot saved to:\n{fullPath}", "Snapshot Success");
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to take snapshot: {ex.Message}");
            }
        }

        [RelayCommand]
        public void GoToPlayback()
        {
             // This needs to be handled by MainViewModel
             RequestPlayback?.Invoke(SelectedTile?.ActiveChannel);
        }

        public event Action<ChannelNodeViewModel?>? RequestPlayback;
        public event Action? RequestFullscreenToggle;

        [RelayCommand]
        public void ToggleMonitorFullscreen()
        {
            RequestFullscreenToggle?.Invoke();
            // Reset zoom when toggling full monitor mode
            foreach (var tile in LiveTiles) tile.ResetZoom();
        }

        public void UpdatePlayingStates()
        {
            var activeDeviceIds = LiveTiles.Where(t => t.ActiveChannel != null).Select(t => t.ActiveChannel!.DeviceId).ToHashSet();
            var activeChannelIds = LiveTiles.Where(t => t.ActiveChannel != null).Select(t => t.ActiveChannel!.Id).ToHashSet();

            var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
            dispatcher?.Invoke(() =>
            {
                foreach (var dev in Devices)
                {
                    dev.IsLivePlaying = activeDeviceIds.Contains(dev.Id);
                    foreach (var ch in dev.Channels)
                    {
                        ch.IsLivePlaying = activeChannelIds.Contains(ch.Id) || (activeDeviceIds.Contains(dev.Id) && dev.Type?.ToLower() == "camera");
                    }
                }
            });
        }
    }

    public partial class LiveTileViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _title = "No Video";

        [ObservableProperty]
        private bool _isMuted = true; // Streams start silent; first click enables audio
        
        [ObservableProperty]
        private bool _isMicActive = false;
        
        [ObservableProperty]
        private bool _isPtzActive = false;

        [ObservableProperty]
        private bool _isSelected = false;

        [ObservableProperty]
        private ChannelNodeViewModel? _activeChannel;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsStreaming))]
        private string _sessionKey = string.Empty;

        public bool IsStreaming => !string.IsNullOrEmpty(SessionKey);

        [ObservableProperty]
        private StreamType _currentStreamType = StreamType.Main; // Default to Main (HD) per user request

        [ObservableProperty]
        private bool _isIpc = false;

        [ObservableProperty]
        private bool _isNvr = false;
        
        [ObservableProperty]
        private bool _isPtzSupported = true;

        // --- Per-tile digital zoom state ---
        // Stored on the ViewModel so zoom is independent per tile even when
        // the same LiveTileControl is reused for different tiles by ItemsControl.
        [ObservableProperty]
        private double _zoomScale = 1.0;

        [ObservableProperty]
        private int _zoomOffsetX = 0;

        [ObservableProperty]
        private int _zoomOffsetY = 0;

        public void ResetZoom()
        {
            ZoomOffsetX = 0;
            ZoomOffsetY = 0;
            ZoomScale = 1.0;
        }

        partial void OnActiveChannelChanged(ChannelNodeViewModel? value)
        {
            if (value != null && value.ParentDevice != null)
            {
                IsIpc = value.ParentDevice.Type?.ToLower().Contains("camera") == true || 
                        value.ParentDevice.Type?.ToLower().Contains("ipc") == true;
                IsNvr = !IsIpc;
                
                // USER DEBUG
                System.Diagnostics.Debug.WriteLine($"[LiveTileVM] Channel changed on tile. Device: {value.ParentDevice.Name}, Type: {value.ParentDevice.Type}, IsIpc: {IsIpc}");
                try
                {
                    string logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_login_debug.log");
                    System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [TileVM] ActiveChannel set for {value.ParentDevice.Name}. IsIpc={IsIpc}\n");
                } catch { }
            }
            else
            {
                IsIpc = false;
                IsNvr = false;
            }

            // Sync app-wide playing state visualization
            var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
            dispatcher?.BeginInvoke(new Action(() =>
            {
                var mainWin = global::System.Windows.Application.Current?.Windows.OfType<global::System.Windows.Window>().FirstOrDefault(w => w.GetType().Name.Contains("MainWindow"));
                if (mainWin?.DataContext?.GetType().GetProperty("LiveViewModel")?.GetValue(mainWin.DataContext) is LiveViewModel liveVm)
                {
                    liveVm.UpdatePlayingStates();
                }
            }), global::System.Windows.Threading.DispatcherPriority.Loaded);
        }
    }
}
