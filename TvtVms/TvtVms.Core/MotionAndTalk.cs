using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NAudio.Wave;
using TvtVms.Core.Sdk;
using TvtVms.Core.Utilities;

namespace TvtVms.Core
{
    // ─────────────────────────────────────────────────────
    //  MotionService
    // ─────────────────────────────────────────────────────

    public sealed class MotionService : IAsyncDisposable
    {
        private readonly ITvtSdkEvents _sdk;
        private readonly DeviceSessionManager _sessions;
        private readonly List<AlarmEvent> _recent = new();
        private readonly TimeSpan _dedupe = TimeSpan.FromSeconds(3);
        private readonly CancellationTokenSource _cts = new();
        private readonly Dictionary<string, DateTime> _tileExpiry = new();

        /// <summary>Raised on deduplicated motion event.</summary>
        public event Action<AlarmEvent>? MotionDetected;

        /// <summary>Key = "{deviceId}:{channel}", bool = overlay visible.</summary>
        public event Action<string, bool>? TileMotionChanged;

        /// <summary>Raised when user clicks a motion event → navigate to playback.</summary>
        public event Action<AlarmEvent>? NavigateToPlayback;

        public IReadOnlyList<AlarmEvent> RecentEvents => _recent.AsReadOnly();

        public MotionService(ITvtSdkEvents sdk, DeviceSessionManager sessions)
        {
            _sdk = sdk; _sessions = sessions;
        }

        public void Subscribe(string deviceId)
        {
            var s = _sessions.GetSession(deviceId); if (s == null) return;
            _sdk.SubscribeAlarms(s.Handle, evt => { if (evt.Type == AlarmType.Motion) Handle(evt); });
        }

        public void Unsubscribe(string deviceId)
        {
            var s = _sessions.GetSession(deviceId); if (s != null) _sdk.UnsubscribeAlarms(s.Handle);
        }

        private void Handle(AlarmEvent evt)
        {
            var key = $"{evt.DeviceId}:{evt.Channel}";
            lock (_recent)
            {
                var last = _recent.Count > 0 ? _recent[0] : null;
                if (last != null && last.DeviceId == evt.DeviceId &&
                    last.Channel == evt.Channel &&
                   (evt.Timestamp - last.Timestamp) < _dedupe) return;
                _recent.Insert(0, evt);
                if (_recent.Count > 500) _recent.RemoveAt(_recent.Count - 1);
            }
            MotionDetected?.Invoke(evt);
            _tileExpiry[key] = DateTime.UtcNow + TimeSpan.FromSeconds(2.5);
            TileMotionChanged?.Invoke(key, true);

            _ = Task.Delay(2600, _cts.Token).ContinueWith(_ =>
            {
                if (!_tileExpiry.TryGetValue(key, out var exp) || DateTime.UtcNow >= exp)
                    TileMotionChanged?.Invoke(key, false);
            }, _cts.Token);
        }

        /// <summary>Call when user clicks on a motion event in the list.</summary>
        public void ClickEvent(AlarmEvent evt) => NavigateToPlayback?.Invoke(evt);

        public async ValueTask DisposeAsync() { _cts.Cancel(); await Task.CompletedTask; }
    }

    // ─────────────────────────────────────────────────────
    //  TalkService  — two-way audio via G711A/U
    // ─────────────────────────────────────────────────────

    public sealed class TalkService : IAsyncDisposable
    {
        private readonly ITvtSdkTalk _sdk;
        private readonly DeviceSessionManager _sessions;
        private WaveInEvent? _mic;
        private long _talkHandle;
        private string? _activeDevice;
        private readonly BoundedQueue<byte[]> _audioQ = new(25);
        private readonly CancellationTokenSource _cts = new();

        public bool IsTalking => _activeDevice != null;

        public TalkService(ITvtSdkTalk sdk, DeviceSessionManager sessions)
        {
            _sdk = sdk; _sessions = sessions;
        }

        public async Task StartAsync(string deviceId, int channelId = 0, CancellationToken ct = default)
        {
            if (IsTalking) await StopAsync();
            var s = _sessions.GetSession(deviceId) ?? throw new InvalidOperationException("Not connected");

            _talkHandle = _sdk.StartTalk(s.Handle, channelId);
            var fmt = _sdk.GetPreferredFormat(_talkHandle);
            _activeDevice = deviceId;

            _mic = new WaveInEvent { WaveFormat = new WaveFormat(44100, 16, 1), BufferMilliseconds = 20 };
            _mic.DataAvailable += (_, e) =>
            {
                var encoded = ResampleEncode(e.Buffer, e.BytesRecorded, fmt);
                _audioQ.Enqueue(encoded);
            };

            _ = Task.Run(() => SendLoopAsync(_cts.Token), _cts.Token);
            _mic.StartRecording();
            await Task.CompletedTask;
        }

        public async Task StopAsync()
        {
            if (!IsTalking) return;
            _mic?.StopRecording(); _mic?.Dispose(); _mic = null;
            if (_talkHandle != 0) { _sdk.StopTalk(_talkHandle); _talkHandle = 0; }
            _activeDevice = null;
            await Task.CompletedTask;
        }

        private async Task SendLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var data = await _audioQ.DequeueAsync(ct);
                    if (data != null && _talkHandle != 0) _sdk.SendTalkData(_talkHandle, data, data.Length);
                }
                catch (OperationCanceledException) { break; }
            }
        }

        // ── Audio encoding ────────────────────────────────

        private static byte[] ResampleEncode(byte[] src, int len, TalkFmt fmt)
        {
            using var ms = new MemoryStream(src, 0, len);
            using var raw = new RawSourceWaveStream(ms, new WaveFormat(44100, 16, 1));
            using var rs = new MediaFoundationResampler(raw, new WaveFormat(8000, 16, 1)) { ResamplerQuality = 60 };
            using var output = new MemoryStream();
            var buf = new byte[512]; int read;
            while ((read = rs.Read(buf, 0, buf.Length)) > 0) output.Write(buf, 0, read);
            var pcm8k = output.ToArray();
            return fmt == TalkFmt.G711A ? EncodeAlaw(pcm8k) : EncodeUlaw(pcm8k);
        }

        private static byte[] EncodeAlaw(byte[] pcm16)
        {
            var o = new byte[pcm16.Length / 2];
            for (int i = 0; i < o.Length; i++)
                o[i] = AlawEncode(BitConverter.ToInt16(pcm16, i * 2));
            return o;
        }

        private static byte[] EncodeUlaw(byte[] pcm16)
        {
            var o = new byte[pcm16.Length / 2];
            for (int i = 0; i < o.Length; i++)
                o[i] = UlawEncode(BitConverter.ToInt16(pcm16, i * 2));
            return o;
        }

        private static byte AlawEncode(short s)
        {
            int sign = (s & 0x8000) >> 8;
            if (sign != 0) s = (short)-s; if (s > 32767) s = 32767;
            int exp = 7, mask;
            for (mask = 0x4000; (s & mask) == 0 && exp > 0; exp--, mask >>= 1) { }
            int mant = (s >> (exp != 0 ? exp + 3 : 4)) & 0x0f;
            return (byte)(((sign | (exp << 4) | mant)) ^ 0xD5);
        }

        private static byte UlawEncode(short s)
        {
            const int BIAS = 0x84, CLIP = 32635;
            int sign = (s >> 8) & 0x80;
            if (sign != 0) s = (short)-s; if (s > CLIP) s = CLIP;
            s = (short)(s + BIAS); int exp = 7, mask;
            for (mask = 0x4000; (s & mask) == 0 && exp > 0; exp--, mask >>= 1) { }
            return (byte)(~(sign | (exp << 4) | ((s >> (exp + 3)) & 0x0f)));
        }

        public async ValueTask DisposeAsync() { _cts.Cancel(); await StopAsync(); _audioQ.Dispose(); }
    }
}
