using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TvtVms.Core.Sdk;
using TvtVms.Core.Utilities;

namespace TvtVms.Core
{
    // ─────────────────────────────────────────────────────
    //  PlaybackSession  —  state for one active playback
    // ─────────────────────────────────────────────────────

    public sealed class PlaybackSession : IAsyncDisposable
    {
        public long   Handle   { get; set; }
        public string DeviceId { get; init; } = "";
        public int    ChannelId{ get; init; }

        /// <summary>Continuity-first: larger queue, don't drop.</summary>
        public BoundedQueue<NalPacket> PacketQueue { get; } = new(120);
        public DateTime  CurrentTime { get; set; }
        public PlaybackState State   { get; set; } = PlaybackState.Playing;
        public CancellationTokenSource Cts { get; } = new();

        public Action<DateTime, PlaybackState>? OnProgress { get; set; }

        public async ValueTask DisposeAsync()
        {
            Cts.Cancel(); Cts.Dispose(); PacketQueue.Dispose();
            await Task.CompletedTask;
        }
    }

    // ─────────────────────────────────────────────────────
    //  PlaybackEngine
    // ─────────────────────────────────────────────────────

    public sealed class PlaybackEngine : IAsyncDisposable
    {
        private readonly ITvtSdkPlayback     _sdk;
        private readonly DeviceSessionManager _sessions;
        private PlaybackSession?  _active;
        private readonly SemaphoreSlim _lock = new(1, 1);
        private readonly Debouncer _seekDebouce = new(TimeSpan.FromMilliseconds(350));

        public IReadOnlyList<RecordingSegment> Segments { get; private set; }
            = Array.Empty<RecordingSegment>();

        /// <summary>Wire to your Video layer decoder/renderer.</summary>
        public Func<NalPacket, Task>? PacketConsumer { get; set; }

        public event Action<DateTime, PlaybackState>? ProgressChanged;

        public PlaybackEngine(ITvtSdkPlayback sdk, DeviceSessionManager sessions)
        {
            _sdk = sdk; _sessions = sessions;
        }

        // ── Query ─────────────────────────────────────────

        public async Task<IReadOnlyList<RecordingSegment>> QuerySegmentsAsync(
            string deviceId, int channelId, DateTime date, CancellationToken ct = default)
        {
            var s = _sessions.GetSession(deviceId)
                ?? throw new InvalidOperationException("Device not connected");
            Segments = await _sdk.QueryRecordingsAsync(
                s.Handle, channelId, date.Date, date.Date.AddDays(1).AddSeconds(-1), ct);
            return Segments;
        }

        // ── Start ─────────────────────────────────────────

        public async Task<PlaybackSession> StartAsync(
            string deviceId, int channelId,
            DateTime start, DateTime end,
            bool mainStream = true, CancellationToken ct = default)
        {
            await _lock.WaitAsync(ct);
            try
            {
                if (_active != null) await StopInternalAsync(_active);

                var session = _sessions.GetSession(deviceId)!;
                var pb = new PlaybackSession { DeviceId = deviceId, ChannelId = channelId };
                _active = pb;

                PlaybackDataCb dataCb     = (_, pkt) => pb.PacketQueue.Enqueue(pkt);
                PlaybackProgressCb progCb = (_, t, st) =>
                {
                    pb.CurrentTime = t; pb.State = st;
                    pb.OnProgress?.Invoke(t, st);
                    ProgressChanged?.Invoke(t, st);
                };

                pb.Handle = _sdk.StartPlayback(session.Handle, channelId, start, end,
                                               IntPtr.Zero, mainStream);
                _sdk.RegisterPlaybackCallback(pb.Handle, dataCb, progCb, IntPtr.Zero);

                _ = Task.Run(() => DrainLoopAsync(pb, pb.Cts.Token));
                return pb;
            }
            finally { _lock.Release(); }
        }

        // ── Seek (debounced — safe to call on every mouse-move) ──

        public void SeekDebounced(DateTime targetTime)
        {
            _seekDebouce.Invoke(async (_) =>
            {
                if (_active == null) return;
                // Seek 0.5s before target so decoder lands on prev keyframe
                _sdk.SeekPlayback(_active.Handle, targetTime - TimeSpan.FromMilliseconds(500));
                await Task.CompletedTask;
            });
        }

        // ── Controls ──────────────────────────────────────

        public void Pause()       => _sdk.PausePlayback  (_active?.Handle ?? 0);
        public void Resume()      => _sdk.ResumePlayback (_active?.Handle ?? 0);
        public void SetSpeed(float x) => _sdk.SetSpeed   (_active?.Handle ?? 0, x);
        public void EnableAudio(bool e) => _sdk.EnableAudio(_active?.Handle ?? 0, e);

        public async Task StopAsync()
        {
            await _lock.WaitAsync();
            try { if (_active != null) await StopInternalAsync(_active); }
            finally { _lock.Release(); }
        }

        private async Task StopInternalAsync(PlaybackSession pb)
        {
            pb.Cts.Cancel();
            _sdk.StopPlayback(pb.Handle);
            await pb.DisposeAsync();
            _active = null;
        }

        private async Task DrainLoopAsync(PlaybackSession pb, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var pkt = await pb.PacketQueue.DequeueAsync(ct);
                    if (pkt != null && PacketConsumer != null) await PacketConsumer(pkt);
                }
                catch (OperationCanceledException) { break; }
            }
        }

        public async ValueTask DisposeAsync()
        {
            _seekDebouce.Dispose();
            if (_active != null) await StopInternalAsync(_active);
        }
    }
}
