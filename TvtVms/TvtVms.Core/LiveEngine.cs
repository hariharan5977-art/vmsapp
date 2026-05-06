using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TvtVms.Core.Sdk;
using TvtVms.Core.Utilities;

namespace TvtVms.Core
{
    // ─────────────────────────────────────────────────────
    //  StreamStats  —  instrumentation per channel
    // ─────────────────────────────────────────────────────

    public class StreamStats
    {
        public float Fps         { get; set; }
        public float BitrateKbps { get; set; }
        public float AvgDecodeMs { get; set; }
        public float AvgRenderMs { get; set; }
        public int   DroppedPkts { get; set; }
        public TimeSpan TTFF     { get; set; }  // Time-to-first-frame
        public string Codec      { get; set; } = "";
    }

    // ─────────────────────────────────────────────────────
    //  ChannelStream  — per-channel live state
    // ─────────────────────────────────────────────────────

    public sealed class ChannelStream : IAsyncDisposable
    {
        public string  Key         { get; init; } = "";   // "{deviceId}:{channelId}"
        public long    LiveHandle  { get; set; }
        public BoundedQueue<NalPacket> PacketQueue { get; } = new(60); // latency-first
        public StreamStats Stats   { get; } = new();
        public CancellationTokenSource Cts { get; } = new();
        public DateTime StartTime  { get; init; } = DateTime.UtcNow;
        public bool FirstIFrame    { get; set; }

        public Action<StreamStats>?  OnStatsUpdated  { get; set; }
        public Action<ChannelStream>? OnFirstFrame    { get; set; }

        public async ValueTask DisposeAsync()
        {
            Cts.Cancel(); Cts.Dispose(); PacketQueue.Dispose();
            await Task.CompletedTask;
        }
    }

    // ─────────────────────────────────────────────────────
    //  LiveEngine  
    // ─────────────────────────────────────────────────────

    public sealed class LiveEngine : IAsyncDisposable
    {
        private readonly ITvtSdkLive         _sdk;
        private readonly DeviceSessionManager _sessions;
        private readonly Dictionary<string, ChannelStream> _streams = new();
        private readonly SemaphoreSlim _lock = new(1, 1);

        /// <summary>
        /// Set this to your Video layer's packet consumer.
        /// Key = "{deviceId}:{channelId}", pkt = decoded NAL data.
        /// </summary>
        public Func<string, NalPacket, Task>? PacketConsumer { get; set; }

        public LiveEngine(ITvtSdkLive sdk, DeviceSessionManager sessions)
        {
            _sdk = sdk; _sessions = sessions;
        }

        public async Task<ChannelStream> StartAsync(
            string deviceId, int channelId,
            StreamType type = StreamType.Sub,          // Start sub for speed, switch to main after 1–2s
            CancellationToken ct = default)
        {
            var key = $"{deviceId}:{channelId}";
            await _lock.WaitAsync(ct);
            try
            {
                if (_streams.TryGetValue(key, out var old)) await StopInternalAsync(old);

                var session = _sessions.GetSession(deviceId)
                    ?? throw new InvalidOperationException("Device not connected");

                var stream = new ChannelStream { Key = key, StartTime = DateTime.UtcNow };
                _streams[key] = stream;

                LiveDataCallback cb = (_, pkt) =>
                {
                    // Track TTFF on first I-frame
                    if (pkt.FrameType == NalFrameType.IFrame && !stream.FirstIFrame)
                    {
                        stream.FirstIFrame = true;
                        stream.Stats.TTFF = DateTime.UtcNow - stream.StartTime;
                        stream.OnFirstFrame?.Invoke(stream);
                    }
                    stream.PacketQueue.Enqueue(pkt);
                };

                var handle = _sdk.StartLive(session.Handle, channelId, type, IntPtr.Zero);
                stream.LiveHandle = handle;
                _sdk.RegisterLiveCallback(handle, cb, IntPtr.Zero);

                _ = Task.Run(() => DrainLoopAsync(stream, stream.Cts.Token), stream.Cts.Token);
                _ = Task.Run(() => StallWatchdogAsync(deviceId, channelId, type, stream, stream.Cts.Token));

                return stream;
            }
            finally { _lock.Release(); }
        }

        public async Task StopAsync(string deviceId, int channelId)
        {
            var key = $"{deviceId}:{channelId}";
            await _lock.WaitAsync();
            try
            {
                if (_streams.TryGetValue(key, out var s)) { await StopInternalAsync(s); _streams.Remove(key); }
            }
            finally { _lock.Release(); }
        }

        private async Task StopInternalAsync(ChannelStream s)
        {
            s.Cts.Cancel();
            _sdk.UnregisterLiveCallback(s.LiveHandle);
            _sdk.StopLive(s.LiveHandle);
            await s.DisposeAsync();
        }

        private async Task DrainLoopAsync(ChannelStream stream, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var pkt = await stream.PacketQueue.DequeueAsync(ct);
                    if (pkt != null && PacketConsumer != null) await PacketConsumer(stream.Key, pkt);
                }
                catch (OperationCanceledException) { break; }
            }
        }

        /// <summary>Auto-restart if no frames in N seconds.</summary>
        private async Task StallWatchdogAsync(
            string deviceId, int channelId, StreamType type,
            ChannelStream stream, CancellationToken ct)
        {
            const int stallSec = 8;
            var prev = 0;
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(stallSec));
            while (await timer.WaitForNextTickAsync(ct))
            {
                var cur = stream.PacketQueue.DroppedCount + stream.PacketQueue.Count;
                if (cur == prev && stream.FirstIFrame)
                {
                    await StopAsync(deviceId, channelId);
                    await StartAsync(deviceId, channelId, type, ct);
                    return;
                }
                prev = cur;
            }
        }

        public async ValueTask DisposeAsync()
        {
            foreach (var s in _streams.Values) await s.DisposeAsync();
        }
    }
}
