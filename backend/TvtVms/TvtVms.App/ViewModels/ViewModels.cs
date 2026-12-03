using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvtVms.Core;
using TvtVms.Core.Sdk;
using TvtVms.Video;
using TvtVms.Video.Decoders;
using TvtVms.Video.Renderers;

namespace TvtVms.App.ViewModels
{
    // ─────────────────────────────────────────────────────────────────
    //  VideoTileViewModel  —  one live feed cell
    // ─────────────────────────────────────────────────────────────────

    public sealed partial class VideoTileViewModel : ObservableObject, IAsyncDisposable
    {
        private readonly LiveEngine   _engine;
        private readonly IVideoDecoder _decoder;
        private readonly IVideoRenderer _renderer;
        private ChannelStream? _stream;

        public string DeviceId  { get; }
        public int    ChannelId { get; }
        public string Key       => $"{DeviceId}:{ChannelId}";

        [ObservableProperty] private string  _channelName = "";
        [ObservableProperty] private bool    _isLoading   = true;
        [ObservableProperty] private bool    _isMotionActive;
        [ObservableProperty] private bool    _isTalking;
        [ObservableProperty] private float   _fps;
        [ObservableProperty] private float   _bitrateKbps;
        [ObservableProperty] private float   _avgDecodeMs;
        [ObservableProperty] private string  _ttff         = "--";
        [ObservableProperty] private string  _codec        = "";
        [ObservableProperty] private IntPtr  _renderHandle;   // Bound to D3D11Host

        public VideoTileViewModel(
            string deviceId, int channelId, string name,
            LiveEngine engine, IVideoDecoder decoder, IVideoRenderer renderer)
        {
            DeviceId = deviceId; ChannelId = channelId;
            ChannelName = name;
            _engine   = engine;
            _decoder  = decoder;
            _renderer = renderer;
        }

        /// <summary>Called by D3D11Host after HWND is created.</summary>
        public void AttachRenderHandle(IntPtr hwnd)
        {
            RenderHandle = hwnd;
            _renderer.Initialize(hwnd, 1280, 720);
        }

        public async Task StartStreamAsync(StreamType type = StreamType.Sub)
        {
            IsLoading = true;
            _engine.PacketConsumer = async (key, pkt) =>
            {
                if (key != Key) return;
                var frame = _decoder.DecodePacket(pkt);
                if (frame == null) return;
                await App.UIThread(() => { _renderer.RenderFrame(frame); frame.Dispose(); });
            };

            _stream = await _engine.StartAsync(DeviceId, ChannelId, type);
            _stream.OnFirstFrame  = s => App.UIThread(() =>
            {
                IsLoading = false;
                Ttff = $"{s.Stats.TTFF.TotalMilliseconds:F0} ms";
            });
            _stream.OnStatsUpdated = s => App.UIThread(() =>
            {
                Fps = s.Fps; BitrateKbps = s.BitrateKbps;
                AvgDecodeMs = s.AvgDecodeMs; Codec = s.Codec;
            });
        }

        public async Task StopStreamAsync()
        {
            await _engine.StopAsync(DeviceId, ChannelId);
            _stream = null;
        }

        public async ValueTask DisposeAsync()
        {
            await StopStreamAsync();
            _decoder.Dispose();
            _renderer.Dispose();
        }
    }

    // ─────────────────────────────────────────────────────────────────
    //  LiveViewModel
    // ─────────────────────────────────────────────────────────────────

    public sealed partial class LiveViewModel : ObservableObject
    {
        private readonly LiveEngine    _liveEngine;
        private readonly MotionService _motionService;
        private readonly TalkService   _talkService;
        private readonly Func<string, int, string, VideoTileViewModel> _tileFactory;

        [ObservableProperty] private int _layoutColumns = 2; // 1, 2, 3, 4
        [ObservableProperty] private bool _isTalking;
        [ObservableProperty] private string _talkStatus = "";
        [ObservableProperty] private VideoTileViewModel? _activeTile;

        public ObservableCollection<VideoTileViewModel> Tiles { get; } = new();

        // Invoked from PlaybackView when motion notification is clicked
        public event Action<AlarmEvent>? NavigateToPlaybackRequested;

        public LiveViewModel(
            LiveEngine liveEngine, MotionService motionService, TalkService talkService,
            Func<string, int, string, VideoTileViewModel> tileFactory)
        {
            _liveEngine   = liveEngine;
            _motionService = motionService;
            _talkService  = talkService;
            _tileFactory  = tileFactory;

            // Wire motion overlay to tiles
            _motionService.TileMotionChanged += (key, active) =>
            {
                var tile = FindTile(key);
                if (tile != null) App.UIThread(() => tile.IsMotionActive = active);
            };

            // Wire motion click → navigate to playback
            _motionService.NavigateToPlayback += evt =>
                App.UIThread(() => NavigateToPlaybackRequested?.Invoke(evt));
        }

        // ── Layout ─────────────────────────────────────────────────

        [RelayCommand]
        public void SetLayout(int columns)
        {
            LayoutColumns = columns;
            // Trim tiles exceeding grid capacity
            var max = columns * columns;
            while (Tiles.Count > max) Tiles.RemoveAt(Tiles.Count - 1);
        }

        // ── Add / Remove channels ──────────────────────────────────

        [RelayCommand]
        public async Task AddChannelAsync(ChannelInfo ch)
        {
            var max = LayoutColumns * LayoutColumns;
            if (Tiles.Count >= max) return;                // grid full

            var tile = _tileFactory(ch.DeviceId, ch.ChannelId, ch.Name);
            Tiles.Add(tile);
            await tile.StartStreamAsync(StreamType.Sub);

            // Switch to main stream after 1.5 s for better image quality
            _ = Task.Delay(1500).ContinueWith(async _ =>
                await tile.StartStreamAsync(StreamType.Main));
        }

        [RelayCommand]
        public async Task RemoveChannelAsync(VideoTileViewModel tile)
        {
            await tile.StopStreamAsync();
            Tiles.Remove(tile);
            await tile.DisposeAsync();
        }

        [RelayCommand]
        public void SelectTile(VideoTileViewModel tile) => ActiveTile = tile;

        // ── Two-Way Audio ──────────────────────────────────────────

        /// <summary>Bind to PreviewMouseDown on Mic button.</summary>
        [RelayCommand]
        public async Task StartTalkAsync()
        {
            if (ActiveTile == null || IsTalking) return;
            IsTalking  = true;
            TalkStatus = "🎤 Talking…";
            ActiveTile.IsTalking = true;
            await _talkService.StartAsync(ActiveTile.DeviceId, ActiveTile.ChannelId);
        }

        /// <summary>Bind to PreviewMouseUp on Mic button.</summary>
        [RelayCommand]
        public async Task StopTalkAsync()
        {
            if (!IsTalking) return;
            await _talkService.StopAsync();
            if (ActiveTile != null) ActiveTile.IsTalking = false;
            IsTalking  = false;
            TalkStatus = "";
        }

        // ── Helpers ────────────────────────────────────────────────

        private VideoTileViewModel? FindTile(string key)
        {
            foreach (var t in Tiles) if (t.Key == key) return t;
            return null;
        }
    }

    // ─────────────────────────────────────────────────────────────────
    //  NotificationsViewModel  —  motion event list
    // ─────────────────────────────────────────────────────────────────

    public sealed partial class NotificationsViewModel : ObservableObject
    {
        private readonly MotionService _motionService;

        public ObservableCollection<AlarmEventItem> Events { get; } = new();

        public NotificationsViewModel(MotionService motionService)
        {
            _motionService = motionService;
            _motionService.MotionDetected += AddEvent;
        }

        private void AddEvent(AlarmEvent evt)
        {
            App.UIThread(() =>
            {
                Events.Insert(0, new AlarmEventItem(evt));
                if (Events.Count > 200) Events.RemoveAt(Events.Count - 1);
            });
        }

        [RelayCommand]
        public void ClickEvent(AlarmEventItem item)
            => _motionService.ClickEvent(item.Event);

        [RelayCommand]
        public void ClearAll() => Events.Clear();
    }

    public sealed class AlarmEventItem
    {
        public AlarmEvent Event     { get; }
        public string Channel       => $"CH{Event.Channel}";
        public string Time          => Event.Timestamp.ToString("HH:mm:ss");
        public string Date          => Event.Timestamp.ToString("dd MMM");
        public string TypeLabel     => Event.Type.ToString().ToUpper();
        public AlarmEventItem(AlarmEvent e) => Event = e;
    }

    // ─────────────────────────────────────────────────────────────────
    //  PlaybackViewModel
    // ─────────────────────────────────────────────────────────────────

    public sealed partial class PlaybackViewModel : ObservableObject
    {
        private readonly PlaybackEngine _engine;
        private readonly IVideoDecoder  _decoder;
        private readonly IVideoRenderer _renderer;

        [ObservableProperty] private string _deviceId   = "";
        [ObservableProperty] private int    _channelId  = 1;
        [ObservableProperty] private DateTime _selectedDate = DateTime.Today;

        [ObservableProperty] private DateTime _currentTime  = DateTime.Now;
        [ObservableProperty] private bool     _isPlaying;
        [ObservableProperty] private bool     _isLoading;
        [ObservableProperty] private string   _statusText   = "Select a date and channel";
        [ObservableProperty] private float    _speed        = 1.0f;
        [ObservableProperty] private bool     _audioEnabled;
        [ObservableProperty] private double   _timelinePos;  // 0.0 – 1.0
        [ObservableProperty] private ObservableCollection<RecordingSegment> _segments = new();
        [ObservableProperty] private IntPtr   _renderHandle;

        public PlaybackViewModel(PlaybackEngine engine, IVideoDecoder decoder, IVideoRenderer renderer)
        {
            _engine  = engine;
            _decoder = decoder;
            _renderer = renderer;

            _engine.ProgressChanged += (t, st) => App.UIThread(() =>
            {
                CurrentTime  = t;
                TimelinePos  = t.TimeOfDay.TotalSeconds / 86400.0;
                IsPlaying    = st == PlaybackState.Playing;
            });

            // Wire decoder → renderer
            _engine.PacketConsumer = async pkt =>
            {
                var frame = _decoder.DecodePacket(pkt);
                if (frame == null) return;
                await App.UIThread(() => { _renderer.RenderFrame(frame); frame.Dispose(); });
            };
        }

        public void AttachRenderHandle(IntPtr hwnd)
        {
            RenderHandle = hwnd;
            _renderer.Initialize(hwnd, 1920, 1080);
        }

        // ── Navigate from motion event (pre-roll 5 s) ──────────────

        public async Task NavigateFromMotionAsync(AlarmEvent evt)
        {
            DeviceId     = evt.DeviceId;
            ChannelId    = evt.Channel;
            SelectedDate = evt.Timestamp.Date;
            await LoadSegmentsAsync();
            var preRoll = evt.Timestamp - TimeSpan.FromSeconds(5);
            await StartFromAsync(preRoll);
        }

        // ── Commands ───────────────────────────────────────────────

        [RelayCommand]
        public async Task LoadSegmentsAsync()
        {
            if (string.IsNullOrEmpty(DeviceId)) return;
            IsLoading  = true;
            StatusText = "Searching recordings…";
            var segs = await _engine.QuerySegmentsAsync(DeviceId, ChannelId, SelectedDate);
            Segments   = new ObservableCollection<RecordingSegment>(segs);
            StatusText = segs.Count > 0 ? $"{segs.Count} segment(s) found" : "No recordings";
            IsLoading  = false;
        }

        [RelayCommand]
        public async Task StartFromAsync(DateTime startTime)
        {
            IsLoading  = true;
            StatusText = "Starting playback…";
            await _engine.StopAsync();
            var end = SelectedDate.Date.AddDays(1).AddSeconds(-1);
            await _engine.StartAsync(DeviceId, ChannelId, startTime, end);
            IsPlaying  = true;
            IsLoading  = false;
            StatusText = $"Playing from {startTime:HH:mm:ss}";
        }

        /// <summary>Called during timeline drag — debounced inside engine.</summary>
        [RelayCommand]
        public void Seek(double position)
        {
            TimelinePos = position;
            var t = SelectedDate.Date + TimeSpan.FromSeconds(position * 86400);
            _engine.SeekDebounced(t);
        }

        [RelayCommand]
        public void TogglePause()
        {
            if (IsPlaying) { _engine.Pause(); IsPlaying = false; StatusText = "Paused"; }
            else           { _engine.Resume(); IsPlaying = true; StatusText = "Playing"; }
        }

        [RelayCommand]
        public void SetSpeed(float s) { Speed = s; _engine.SetSpeed(s); }

        [RelayCommand]
        public void ToggleAudio() { AudioEnabled = !AudioEnabled; _engine.EnableAudio(AudioEnabled); }

        [RelayCommand]
        public async Task StopAsync() { await _engine.StopAsync(); IsPlaying = false; StatusText = "Stopped"; }
    }

    // ─────────────────────────────────────────────────────────────────
    //  Shared types
    // ─────────────────────────────────────────────────────────────────

    public record ChannelInfo(string DeviceId, int ChannelId, string Name);

    // ─────────────────────────────────────────────────────────────────
    //  DeviceManagementViewModel — LAN Search & Add
    // ─────────────────────────────────────────────────────────────────

    public sealed partial class DeviceManagementViewModel : ObservableObject
    {
        private readonly ITvtSdkDiscovery _discovery;
        private readonly ITvtSdkClient    _client;

        [ObservableProperty] private bool _isSearching;
        [ObservableProperty] private string _statusText = "Ready to search";

        public ObservableCollection<DiscoveredDevice> DiscoveredDevices { get; } = new();

        public DeviceManagementViewModel(ITvtSdkDiscovery discovery, ITvtSdkClient client)
        {
            _discovery = discovery;
            _client    = client;
        }

        [RelayCommand]
        public void StartSearch()
        {
            DiscoveredDevices.Clear();
            IsSearching = true;
            StatusText  = "Searching LAN for TVT devices...";
            _discovery.StartSearch(device => 
            {
                App.UIThread(() => 
                {
                    // Avoid duplicates
                    if (!DiscoveredDevices.Any(d => d.Mac == device.Mac))
                        DiscoveredDevices.Add(device);
                });
            });

            // Stop search after 10 seconds automatically
            _ = Task.Delay(10000).ContinueWith(_ => StopSearch());
        }

        [RelayCommand]
        public void StopSearch()
        {
            _discovery.StopSearch();
            IsSearching = false;
            StatusText  = $"Search stopped. Total found: {DiscoveredDevices.Count}";
        }

        [RelayCommand]
        public async Task AddDeviceAsync(DiscoveredDevice device)
        {
            StatusText = $"Adding {device.Name} ({device.IP})...";
            
            // Try login
            var result = await _client.LoginAsync(device.IP, device.Port, "admin", "123456");
            
            if (result.Success)
            {
                StatusText = $"Successfully added {device.Name}!";
                await _client.LogoutAsync(result.Handle);
            }
            else
            {
                StatusText = $"Failed to add device: {result.Message}";
            }
        }
    }
}
