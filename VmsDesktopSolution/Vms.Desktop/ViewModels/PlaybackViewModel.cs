// =============================================================================
// ⚠️  STABLE PIPELINE — DO NOT MODIFY WITHOUT RUNNING FULL PLAYBACK TESTS
//    Digital Zoom (WinForms) + Audio Solo + SDK Staggered Startup
//    Last verified: Working — 2024-04-29
// =============================================================================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Core.Models;
using Vms.Core.Services;
using Vms.Desktop.Views;

namespace Vms.Desktop.ViewModels
{
    public partial class PlaybackViewModel : ObservableObject
    {
        [ObservableProperty]
        private DateTime _selectedDate = DateTime.Today;

        [ObservableProperty]
        private ChannelNodeViewModel? _selectedChannel;

        [ObservableProperty]
        private ObservableCollection<RecordingSegment> _segments = new();

        [ObservableProperty]
        private DateTime _currentTime = DateTime.Now;

        // IsMuted is intentionally NOT a global flag.
        // Audio is controlled per-tile via PlaybackTileViewModel.IsMuted.

        [ObservableProperty]
        private ObservableCollection<DateTime> _availableDates = new();

        [ObservableProperty]
        private int _rows = 1;

        [ObservableProperty]
        private int _columns = 1;

        [ObservableProperty]
        private PlaybackTileViewModel? _selectedTile;

        [ObservableProperty]
        private bool _isSidebarVisible = true;

        [ObservableProperty]
        private DateTime? _clipStartTime = null;

        [ObservableProperty]
        private string _downloadButtonText = "📥";
        
        [ObservableProperty]
        private string _downloadButtonToolTip = "Download Clip";

        [ObservableProperty]
        private bool _isPlaying = false;

        public ObservableCollection<string> LayoutOptions { get; } = new() { "1×1", "2×2", "3×3", "4×4" };

        private string _selectedLayout = "1×1";
        public string SelectedLayout
        {
            get => _selectedLayout;
            set
            {
                if (SetProperty(ref _selectedLayout, value))
                    UpdateLayout(value);
            }
        }

        public ObservableCollection<PlaybackTileViewModel> PlaybackTiles { get; } = new();

        private bool _isSeekingInternal = false;

        public ObservableCollection<DeviceNodeViewModel> Devices { get; }
        private IPlaybackService _playbackService => ServiceLocator.PlaybackService;
        private CancellationTokenSource _searchCts = new();
        private CancellationTokenSource _availableDatesCts = new();

        private void LogToFile(string message)
        {
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_debug.log");
                System.IO.File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss.fff}] [VM_Playback] {message}\n");
            }
            catch { }
        }

        public PlaybackViewModel(ObservableCollection<DeviceNodeViewModel> devices)
        {
            Debug.WriteLine($"[PlaybackVM] Constructor called. Device count: {devices?.Count ?? 0}");
            Devices = devices ?? new();
            
            // Initialization has been moved to a delayed task to ensure UI is ready
            System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() => {
                Debug.WriteLine("[PlaybackVM] Deferred UI Init: Updating Layout 1x1");
                UpdateLayoutInternal(1, 1);
            }));
        }

        [RelayCommand]
        public void UpdateLayout(string layout)
        {
            var parts = layout.Split('×'); 
            if (parts.Length != 2) parts = layout.Split('x');
            
            if (parts.Length == 2 && int.TryParse(parts[0], out int r) && int.TryParse(parts[1], out int c))
            {
                UpdateLayoutInternal(r, c);
            }
        }

        private void UpdateLayoutInternal(int r, int c)
        {
            // Reset zoom on existing tiles when changing grid layout
            foreach (var tile in PlaybackTiles) tile.ResetZoom();

            Rows = r;
            Columns = c;
            int totalNeeded = r * c;

            // Stop and Remove excess tiles
            while (PlaybackTiles.Count > totalNeeded)
            {
                var tile = PlaybackTiles[PlaybackTiles.Count - 1];
                if (!string.IsNullOrEmpty(tile.PlaybackHandle))
                    _playbackService.StopPlayback(tile.PlaybackHandle);
                PlaybackTiles.RemoveAt(PlaybackTiles.Count - 1);
            }

            // Add new tiles
            while (PlaybackTiles.Count < totalNeeded)
                PlaybackTiles.Add(new PlaybackTileViewModel());

            if (SelectedTile == null && PlaybackTiles.Count > 0)
                SelectedTile = PlaybackTiles[0];

            // AUTO FILL: Populate empty tiles with next available cameras
            // suppressSearch=true because each tile's SDK search during bulk-fill causes sequential blocking
            var allChannels = Devices.SelectMany(d => d.Channels).ToList();
            int channelIdx = 0;
            foreach (var tile in PlaybackTiles)
            {
                if (tile.ActiveChannel == null && channelIdx < allChannels.Count)
                {
                    while (channelIdx < allChannels.Count && PlaybackTiles.Any(t => t.ActiveChannel == allChannels[channelIdx]))
                    {
                        channelIdx++;
                    }

                    if (channelIdx < allChannels.Count)
                    {
                        PlayChannelOnTile(tile, allChannels[channelIdx], suppressSearch: true);
                        channelIdx++;
                    }
                }
            }
            UpdatePlayingStates();
        }

        public void PlayChannel(ChannelNodeViewModel? channel)
        {
            LogToFile($"PlayChannel called for: {channel?.Name ?? "NULL"}");
            if (channel == null || PlaybackTiles.Count == 0) return;
            
            PlaybackTileViewModel? targetTile = null;

            // 1. If currently selected tile is empty, use it
            if (SelectedTile != null && SelectedTile.ActiveChannel == null)
            {
                targetTile = SelectedTile;
            }

            // 2. Otherwise find the first empty tile
            if (targetTile == null)
            {
                targetTile = PlaybackTiles.FirstOrDefault(t => t.ActiveChannel == null);
            }

            // 3. Cycle if all are full
            if (targetTile == null && SelectedTile != null)
            {
                int idx = PlaybackTiles.IndexOf(SelectedTile);
                int nextIdx = (idx + 1) % PlaybackTiles.Count;
                targetTile = PlaybackTiles[nextIdx];
            }

            // 4. Default to first
            if (targetTile == null) targetTile = PlaybackTiles[0];

            // Order Correction: Set SelectedTile BEFORE PlayChannelOnTile
            // so the 'tile == SelectedTile' check inside works correctly
            SelectedTile = targetTile;
            PlayChannelOnTile(targetTile, channel);
        }

        private void PlayChannelOnTile(PlaybackTileViewModel tile, ChannelNodeViewModel channel, bool suppressSearch = false)
        {
            tile.ActiveChannel = channel;
            tile.Title = channel.Name ?? "Channel";
            
            if (!suppressSearch)
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() => {
                    SelectedChannel = channel;
                    FetchAvailableDates();
                    _ = SearchAsync();
                });
            }

            // Auto-start playback for the tile at CURRENT time/date
            _ = Task.Run(async () => {
                await Task.Delay(300); // Wait for HWND
                await StartPlaybackForTile(tile);
            });
        }

        [RelayCommand]
        public async Task SearchAsync()
        {
            LogToFile($"SearchAsync triggered for: {SelectedChannel?.Name ?? "NULL"}");
            if (SelectedChannel == null || SelectedChannel.ParentDevice == null) return;

            // Debug logging
            System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss}] TRACE: Search starting for {SelectedChannel.Name}");

            // Cancel any previous search
            _searchCts.Cancel();
            _searchCts = new CancellationTokenSource();
            var token = _searchCts.Token;

            // Broad search logic to avoid NVR boundary issues
            DateTime targetDate = SelectedDate.Date;
            DateTime searchStart = targetDate;
            DateTime searchEnd = targetDate.AddDays(1).AddSeconds(-1);

            var device = SelectedChannel.ParentDevice;
            var chIndex = SelectedChannel.ChannelIndex;
            
            // SESSION RESILIENCE: Wait for background login/warmup if needed (up to 10s)
            // This prevents search failure if search is triggered before SDK session is active.
            int sessionRetries = 0;
            while (device.SdkSessionId <= 0 && sessionRetries < 20)
            {
                await Task.Delay(500, token);
                sessionRetries++;
                if (token.IsCancellationRequested) return;
            }

            if (device.SdkSessionId <= 0)
            {
                Debug.WriteLine($"[PlaybackSearch] ABORTED: No SDK session after warmup wait for {device.Name}");
                return;
            }

            try 
            {
                Debug.WriteLine($"[PlaybackSearch] Starting search for {device.Name} CH {chIndex} (SID: {device.SdkSessionId})");
                // Run heavy search on background thread
                var files = await Task.Run(() => _playbackService.SearchRecords(device, chIndex, searchStart, searchEnd), token);
                
                if (token.IsCancellationRequested) return;

                var dayStart = targetDate;
                var dayEnd = targetDate.AddDays(1);
                var newSegments = new List<RecordingSegment>();

                int matches = 0;
                foreach (var f in files)
                {
                    // NVR DATE RESILIENCE: If the NVR returns segments with wrong date parts (e.g. 1970 or 2000)
                    // but they were found during a search for a specific day, we force them to the target day.
                    DateTime s = f.StartTime;
                    DateTime e = f.EndTime;

                    // Only force date replacement if the returned year is clearly invalid
                    if (s.Year < 2000)
                    {
                        s = targetDate.Date.Add(s.TimeOfDay);
                        // If stop time is on the same day as start time in the raw result, keep it on same day.
                        if (f.EndTime.Date == f.StartTime.Date)
                            e = targetDate.Date.Add(e.TimeOfDay);
                        else
                            e = targetDate.Date.AddDays(1).Add(e.TimeOfDay); // Spans midnight
                    }

                    if (e <= s) e = s.AddMinutes(1);

                    // Final safety clipping to the current day view
                    var visualStart = s < dayStart ? dayStart : s;
                    var visualEnd = e > dayEnd ? dayEnd : e;

                    if (visualEnd <= visualStart) continue;

                    matches++;
                    string type = "Regular";
                    if ((f.RecordType & 0x4000) != 0 || (f.RecordType & 0x04) != 0) type = "Motion";
                    else if ((f.RecordType & 0x02) != 0 || (f.RecordType & 0x01) != 0) type = "Regular";
                    else if (f.RecordType != 0) type = "Alarm";

                    newSegments.Add(new RecordingSegment { 
                        Start = visualStart, 
                        End = visualEnd, 
                        Type = type 
                    });
                }
                
                LogToFile($"SearchAsync matches for day {targetDate:yyyy-MM-dd}: {matches} (out of {files.Count} total raw results)");

                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    Segments.Clear();
                    foreach (var seg in newSegments)
                    {
                        Segments.Add(seg);
                    }

                    if (Segments.Count > 0 && CurrentTime.Date == SelectedDate.Date && CurrentTime.Hour == 0)
                    {
                        CurrentTime = Segments[0].Start;
                    }
                });
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Debug.WriteLine($"[PlaybackSearch] UI Error: {ex.Message}"); }
        }

        [RelayCommand]
        private async Task TogglePlay()
        {
            if (IsPlaying)
            {
                PauseAll(true);
                IsPlaying = false;
            }
            else
            {
                // Check if we already have streams that can be resumed
                bool hasActiveStreams = PlaybackTiles.Any(t => !string.IsNullOrEmpty(t.PlaybackHandle));
                if (hasActiveStreams)
                {
                    PauseAll(false);
                    IsPlaying = true;
                }
                else
                {
                    await Play(); // Full start sync
                }
            }
        }

        private void PauseAll(bool pause)
        {
            foreach (var tile in PlaybackTiles)
            {
                if (!string.IsNullOrEmpty(tile.PlaybackHandle))
                {
                    _playbackService.PausePlayback(tile.PlaybackHandle, pause);
                }
            }
        }

        [RelayCommand]
        private async Task Play()
        {
            IsPlaying = true;
            // By default, 'Play' syncs ALL tiles to the current global time
            await PlayAllSync();
        }

        // Global semaphore: serializes SDK playback starts to protect the TVT native DLL
        // (Additional per-call locking is in PlaybackStreamService._sdkLock)
        private static readonly System.Threading.SemaphoreSlim _sdkPlaybackSem = new(1, 1);

        private async Task PlayAllSync()
        {
            Stop(); // Stop all existing
            await Task.Delay(200);

            // Step 1: All tiles wait for their HWND in parallel (just Task.Delay, safe)
            var tilesWithChannels = PlaybackTiles.Where(t => t.ActiveChannel != null).ToList();
            var hwndWaits = tilesWithChannels.Select(async tile =>
            {
                int retries = 0;
                while (tile.PlaybackHwnd == IntPtr.Zero && retries < 40)
                {
                    await Task.Delay(100);
                    retries++;
                }
            });
            await Task.WhenAll(hwndWaits);

            // Step 2: Start SDK streams one at a time with a stagger to protect the NVR
            foreach (var tile in tilesWithChannels)
            {
                _ = StartPlaybackForTile(tile);
                await Task.Delay(150); // Stagger: prevents hammering SDK simultaneously
            }
        }

        private async Task StartPlaybackForTile(PlaybackTileViewModel tile)
        {
            if (tile.ActiveChannel == null || tile.ActiveChannel.ParentDevice == null) return;

            // 1. Wait for Hwnd to be initialized (WinForms takes some time)
            int hwndRetries = 0;
            while (tile.PlaybackHwnd == IntPtr.Zero && hwndRetries < 40)
            {
                await Task.Delay(100);
                hwndRetries++;
            }

            if (tile.PlaybackHwnd == IntPtr.Zero)
            {
                System.Diagnostics.Debug.WriteLine($"[Playback] FAILED: Hwnd not ready for {tile.Title}");
                return;
            }

            // 2. Calculate time bounds
            DateTime timeStart = SelectedDate.Date.Add(CurrentTime.TimeOfDay);
            DateTime definitiveEnd = SelectedDate.Date.AddDays(1).AddSeconds(-1);
            if (definitiveEnd > DateTime.Now) 
                definitiveEnd = DateTime.Now.AddHours(1);
            if (definitiveEnd <= timeStart)
                definitiveEnd = timeStart.AddMinutes(5);

            await tile.PlaybackLock.WaitAsync();
            try
            {
                await Task.Run(() =>
                {
                    if (!string.IsNullOrEmpty(tile.PlaybackHandle))
                    {
                        _playbackService.StopPlayback(tile.PlaybackHandle);
                        tile.PlaybackHandle = null;
                        System.Threading.Thread.Sleep(100);
                    }

                    string? handle = _playbackService.StartPlayback(
                        tile.ActiveChannel.ParentDevice,
                        tile.ActiveChannel.ChannelIndex,
                        timeStart,
                        definitiveEnd,
                        tile.PlaybackHwnd,
                        (int)tile.CurrentStreamType);

                    tile.PlaybackHandle = handle;

                    if (!string.IsNullOrEmpty(handle))
                    {
                        System.Windows.Application.Current.Dispatcher.Invoke(() => { IsPlaying = true; UpdatePlayingStates(); });

                        // Always start muted — user must explicitly unmute via the button
                        tile.IsMuted = true;
                        _playbackService.SetAudio(handle, false, 100);
                    }
                });
            }
            finally
            {
                tile.PlaybackLock.Release();
            }
        }

        [RelayCommand]
        public void Stop()
        {
            IsPlaying = false;
            foreach (var tile in PlaybackTiles)
            {
                if (!string.IsNullOrEmpty(tile.PlaybackHandle))
                {
                    _playbackService.StopPlayback(tile.PlaybackHandle);
                    tile.PlaybackHandle = null;
                }
                tile.ActiveChannel = null;
                tile.Title = "Tile";
            }
            Segments.Clear();
            SelectedChannel = null;
            UpdatePlayingStates();
        }

        [RelayCommand]
        private void Seek(string secondsStr)
        {
            if (int.TryParse(secondsStr, out int seconds))
            {
                CurrentTime = CurrentTime.AddSeconds(seconds);
            }
        }

        // Trigger debounced seek for selected tile when timeline scrolls
        private System.Threading.CancellationTokenSource? _seekCts;
        async partial void OnCurrentTimeChanged(DateTime value)
        {
            if (SelectedTile == null || _isSeekingInternal) return;
            
            // Debounce the SDK call to prevent lag and crashes
            _seekCts?.Cancel();
            _seekCts = new System.Threading.CancellationTokenSource();
            var token = _seekCts.Token;

            try
            {
                await Task.Delay(300, token); // Wait 300ms of idle time
                if (token.IsCancellationRequested) return;

                // Only start via seek if we are NOT in the middle of a global Play command
                await StartPlaybackForTile(SelectedTile);
            }
            catch (TaskCanceledException) { }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Playback] Seek Error: {ex.Message}");
            }
        }

        partial void OnSelectedDateChanged(DateTime value)
        {
            // Sync current time date with selected date to center the timeline correctly
            CurrentTime = value.Date.Add(CurrentTime.TimeOfDay);
            
            if (SelectedChannel != null)
            {
                FetchAvailableDates();
                _ = SearchAsync();
                if (SelectedTile != null) _ = StartPlaybackForTile(SelectedTile);
            }
        }

        partial void OnSelectedChannelChanged(ChannelNodeViewModel? value)
        {
            if (value != null)
            {
                FetchAvailableDates();
                _ = SearchAsync();
            }
        }

        partial void OnSelectedTileChanged(PlaybackTileViewModel? oldValue, PlaybackTileViewModel? newValue)
        {
            if (oldValue != null) oldValue.IsSelected = false;
            if (newValue != null)
            {
                newValue.IsSelected = true;

                // Do NOT auto-unmute on tile selection — audio is muted by default.
                // User must click the mute button explicitly to hear audio.
                // Just update IsSelected state for visual feedback.
                foreach (var tile in PlaybackTiles)
                    tile.IsSelected = tile == newValue;

                // Sync the global selected channel if the tile has one
                if (newValue.ActiveChannel != null && newValue.ActiveChannel != SelectedChannel)
                {
                    SelectedChannel = newValue.ActiveChannel;
                    FetchAvailableDates();
                    _ = SearchAsync();
                }
            }
        }

        [RelayCommand]
        private void ToggleMute()
        {
            if (SelectedTile == null || string.IsNullOrEmpty(SelectedTile.PlaybackHandle)) return;

            // Capture handle before Task.Run — SelectedTile could change by the time the task runs
            var capturedHandle = SelectedTile.PlaybackHandle;
            SelectedTile.IsMuted = !SelectedTile.IsMuted;
            bool enable = !SelectedTile.IsMuted;

            Task.Run(() =>
            {
                if (string.IsNullOrEmpty(capturedHandle)) return;
                // SetAudio internally calls NET_SDK_CloseSound() before STARTAUDIO when enabling,
                // which atomically releases any live handle's exclusive audio hold.
                // No post-hoc MuteAllLiveSessions() needed — bleed is prevented at the source.
                _playbackService.SetAudio(capturedHandle, enable, 100);
            });
        }

        [RelayCommand]
        private void CaptureSnapshot()
        {
            if (SelectedTile == null || string.IsNullOrEmpty(SelectedTile.PlaybackHandle)) return;

            try
            {
                string folder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "VMS_Snapshots");
                if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);

                string fileName = "Playback_Snapshot_" + (SelectedTile.ActiveChannel?.Name ?? "Cam") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".jpg";
                string fullPath = System.IO.Path.Combine(folder, fileName);

                bool success = _playbackService.CaptureSnapshot(SelectedTile.PlaybackHandle, fullPath);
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
        public async Task DownloadClip()
        {
            if (SelectedChannel == null || SelectedChannel.ParentDevice == null) return;
            if (ClipStartTime == null)
            {
                ClipStartTime = CurrentTime;
                DownloadButtonText = "💾";
                DownloadButtonToolTip = "Save Clip";
                return;
            }
            DateTime start = ClipStartTime.Value;
            DateTime end = CurrentTime;
            ClipStartTime = null;
            DownloadButtonText = "📥";
            DownloadButtonToolTip = "Download Clip";
            await Task.Run(() => _playbackService.DownloadFile(SelectedChannel.ParentDevice, SelectedChannel.ChannelIndex, start, end));
            System.Windows.MessageBox.Show("Download triggered.");
        }

        public event Action? RequestFullscreenToggle;

        [RelayCommand]
        private void ToggleFullscreen()
        {
            RequestFullscreenToggle?.Invoke();
            // Reset zoom when entering or exiting fullscreen to prevent mismatched zoom state
            foreach (var tile in PlaybackTiles) tile.ResetZoom();
        }

        [RelayCommand]
        private void ToggleSidebar()
        {
            IsSidebarVisible = !IsSidebarVisible;
        }

        [RelayCommand]
        public async Task ToggleStreamType()
        {
            if (SelectedTile == null || SelectedTile.ActiveChannel == null) return;

            Vms.Core.Models.StreamType newType = (SelectedTile.CurrentStreamType == Vms.Core.Models.StreamType.Main) ? Vms.Core.Models.StreamType.Sub : Vms.Core.Models.StreamType.Main;
            SelectedTile.CurrentStreamType = newType;

            System.Diagnostics.Debug.WriteLine($"[StreamType] Toggled to {newType} for playback {SelectedTile.ActiveChannel.Name}");
            await StartPlaybackForTile(SelectedTile);
        }

        private async void FetchAvailableDates()
        {
            if (SelectedChannel == null || SelectedChannel.ParentDevice == null) return;

            // Cancel previous async fetch
            _availableDatesCts.Cancel();
            _availableDatesCts = new CancellationTokenSource();
            var token = _availableDatesCts.Token;

            var device = SelectedChannel.ParentDevice;
            var chIndex = SelectedChannel.ChannelIndex;
            var uiContext = SynchronizationContext.Current;

            DateTime end = SelectedDate.Date.AddDays(32);
            DateTime start = SelectedDate.Date.AddDays(-32);

            try
            {
                var files = await Task.Run(() => _playbackService.SearchRecords(device, chIndex, start, end), token);

                if (token.IsCancellationRequested) return;

                uiContext?.Post(_ =>
                {
                    if (!token.IsCancellationRequested)
                    {
                        var dates = files.Select(f => f.StartTime.Date).Distinct().ToList();
                        AvailableDates = new ObservableCollection<DateTime>(dates);
                    }
                }, null);
            }
        catch (OperationCanceledException) { }
            catch (Exception ex) { Debug.WriteLine($"[FetchDates] Error: {ex.Message}"); }
        }

        public void UpdatePlayingStates()
        {
            var activeTiles = PlaybackTiles.Where(t => t.ActiveChannel != null && !string.IsNullOrEmpty(t.PlaybackHandle)).ToList();
            var activeDeviceIds = activeTiles.Select(t => t.ActiveChannel!.DeviceId).ToHashSet();
            var activeChannelIds = activeTiles.Select(t => t.ActiveChannel!.Id).ToHashSet();

            var dispatcher = global::System.Windows.Application.Current?.Dispatcher;
            dispatcher?.Invoke(() =>
            {
                foreach (var dev in Devices)
                {
                    dev.IsPlaybackPlaying = activeDeviceIds.Contains(dev.Id);
                    foreach (var ch in dev.Channels)
                    {
                        ch.IsPlaybackPlaying = activeChannelIds.Contains(ch.Id) || (activeDeviceIds.Contains(dev.Id) && (dev.Type?.ToLower() == "camera" || dev.Type?.ToLower() == "ipc" || dev.Type?.ToLower() == "ptz"));
                    }
                }
            });
        }

        public async Task RestorePausedFrameAsync()
        {
            var activeTiles = PlaybackTiles.Where(t => !string.IsNullOrEmpty(t.PlaybackHandle)).ToList();
            if (activeTiles.Count == 0) return;

            try
            {
                // Resume temporarily to force native decoder to output frames to restored handle
                foreach (var tile in activeTiles)
                {
                    _playbackService.PausePlayback(tile.PlaybackHandle!, false);
                }

                await Task.Delay(150);

                // Pause again
                foreach (var tile in activeTiles)
                {
                    _playbackService.PausePlayback(tile.PlaybackHandle!, true);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Playback] RestorePausedFrameAsync error: {ex.Message}");
            }
        }
    }

    public partial class PlaybackTileViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _title = "No Video";

        [ObservableProperty]
        private bool _isSelected = false;

        [ObservableProperty]
        private ChannelNodeViewModel? _activeChannel;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsStreaming))]
        private string? _playbackHandle;

        public bool IsStreaming => !string.IsNullOrEmpty(PlaybackHandle);

        public IntPtr PlaybackHwnd { get; set; }

        public System.Threading.SemaphoreSlim PlaybackLock { get; } = new(1, 1);

        [ObservableProperty]
        private bool _isMuted = true; // Tile starts muted; becomes audible when selected

        [ObservableProperty]
        private Vms.Core.Models.StreamType _currentStreamType = Vms.Core.Models.StreamType.Sub;

        // --- Per-tile digital zoom state ---
        // Owned by the ViewModel so it persists correctly when WPF reuses the same
        // control instance for different tiles during layout changes.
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
    }
}
