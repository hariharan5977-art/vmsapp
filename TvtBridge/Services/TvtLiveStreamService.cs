using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using DevSdkByCS;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Diagnostics;
using TvtBridge.Helpers;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Linq;
using System.Text;

namespace TvtBridge.Services
{
    public interface ITvtLiveStreamService
    {
        Task StartLiveStreamAsync(string sessionId, string deviceId, int channelId, int streamType, string tileId, string path = "", string parentHWnd = "", int x = 0, int y = 0, int w = 0, int h = 0);
        Task StopLiveStreamAsync(string sessionId);
        Task StopNativeStreamAsync(string tileId);
        Task StopAllNativeStreamsAsync();
        Task HandleVoiceWebSocketAsync(WebSocket webSocket, string sessionId, int channelId);
        Task HandleLiveWebSocketAsync(System.Net.WebSockets.WebSocket webSocket, string sessionId, string deviceId, int channelId, int streamType);
        Task StopStreamSessionAsync(string sessionId);
        Task SetVolumeAsync(string tileId, int volume, string track = "main");
        Task<(bool Success, string Message)> StartTalkAsync(string tileId);
        Task StopTalkAsync(string tileId);
        Task StartPlaybackOverlayAsync(string sessionId, string deviceId, int channelId, DateTime start, DateTime end, int streamType, string tileId, IntPtr hWnd);
        Task PausePlaybackAsync(string tileId);
        Task ResumePlaybackAsync(string tileId);
        Task SeekPlaybackAsync(string tileId, long timestamp);
        Task SetSpeedPlaybackAsync(string tileId, int speed);
        Task UpdateLayoutAsync(List<TileLayout> layouts);
        Task<List<ChannelInfo>> GetChannelsForSessionOrDeviceAsync(string sessionId, string deviceId = "");
    }

    public class TvtLiveStreamService : ITvtLiveStreamService
    {
        private readonly ILogger<TvtLiveStreamService> _logger;
        private readonly ITvtDeviceService _deviceService;
        private readonly IWindowService _windowService;
        private readonly IServiceProvider _serviceProvider;
        private readonly IDeviceManager _deviceManager;
        private readonly ISdkSessionManager _sessionManager;
        private LIVE_DATA_CALLBACK _liveDataCallback;

        private readonly ConcurrentDictionary<string, long> _windowHandles = new();
        private readonly ConcurrentDictionary<string, Process> _gstProcesses = new();
        private readonly ConcurrentDictionary<string, string> _tileSessionIds = new();
        private readonly ConcurrentDictionary<string, int> _tileChannels = new();
        private readonly ITvtTalkService _talkService;
        private readonly ITvtPlaybackService _playbackService;

        // Per-stream software decoder state
        private readonly ConcurrentDictionary<long, StreamDecoder> _decoders = new();
        // Shared stream table keyed by "deviceId_channel_streamType"
        private readonly ConcurrentDictionary<string, SharedStream> _sharedStreams = new();
        // Frame counters for debug logging
        private readonly ConcurrentDictionary<long, int> _frameCounters = new();

        private readonly ConcurrentDictionary<string, string> _tileAudioTracks = new(); 
        private static readonly SemaphoreSlim _sdkStreamLock = new(1, 1);
        private readonly ConcurrentDictionary<long, string> _handleToStreamKey = new();

        public TvtLiveStreamService(
            ILogger<TvtLiveStreamService> logger,
            ITvtDeviceService deviceService,
            IWindowService windowService,
            IServiceProvider serviceProvider,
            IDeviceManager deviceManager,
            ITvtTalkService talkService,
            ITvtPlaybackService playbackService,
            ISdkSessionManager sessionManager)
        {
            _logger = logger;
            _deviceService = deviceService;
            _windowService = windowService;
            _serviceProvider = serviceProvider;
            _deviceManager = deviceManager;
            _talkService = talkService;
            _playbackService = playbackService;
            _sessionManager = sessionManager;
            _liveDataCallback = LiveDataCallback;
            // Requirement 2.1: Explicitly pin the callback to prevent GC collection
            GCHandle.Alloc(_liveDataCallback);

            // HW Audio routing
            _talkService.OnAudioReceived = (sid, data) =>
            {
                // Find tiles associated with this session and set to 'hw' track
                foreach (var kvp in _tileSessionIds)
                {
                    if (kvp.Value == sid && _tileAudioTracks.TryGetValue(kvp.Key, out var track) && track == "hw")
                    {
                        var streamKey = GetStreamKeyForTile(kvp.Key);
                        if (streamKey != null && _sharedStreams.TryGetValue(streamKey, out var target))
                        {
                            // Send hardware audio as type 3 (HW Mic)
                            target.Broadcast(new ArraySegment<byte>(BuildPacket(3, data)));
                        }
                    }
                }
            };
        }

        private string? GetStreamKeyForTile(string tileId)
        {
            // Reverse lookup: find streamKey where tiles are attached
            // For now, assume a 1:1 or N:1 relation where we can identify the stream
            foreach (var kvp in _sharedStreams)
            {
                // We'd need to track which tile uses which streamKey. 
                // Let's assume the session ID in Sockets is actually sessionId_tileId
                foreach (var subSid in kvp.Value.Sockets.Keys)
                {
                    if (subSid.EndsWith("_" + tileId)) return kvp.Key;
                }
            }
            return null;
        }

        // ─────────────────────────────────────────────────────────
        // Software H.264/H.265 Decoder (wraps VADecoder.dll)
        // ─────────────────────────────────────────────────────────
        private class StreamDecoder : IDisposable
        {
            private int _decoderId = -1;
            private int _codecType = -1; // 0=H264, 1=H265
            private byte[]? _yuvBuffer;
            private readonly ILogger _log;

            public StreamDecoder(ILogger log) { _log = log; }

            public bool EnsureDecoder(int codecType)
            {
                if (_decoderId >= 0 && _codecType == codecType) return true;
                if (_decoderId >= 0) TvtBridge.Sdk.NativePlayerSDK.VA_Dec_DestroyDecoder(_decoderId);
                _decoderId = -1;
                int id = -1;
                int r = TvtBridge.Sdk.NativePlayerSDK.VA_Dec_CreateDecoder(ref id, codecType);
                if (r == 0) { _decoderId = id; _codecType = codecType; return true; }
                _log.LogWarning($"[Decoder] VA_Dec_CreateDecoder returned {r}. VA SDK may not be initialised – falling back to passthrough.");
                return false;
            }

            public byte[]? DecodeFrame(byte[] data, int width, int height)
            {
                if (_decoderId < 0) return null;
                int bufSize = Math.Max(width * height * 3 / 2, 921600 /* fallback 1280×480 */);
                if (_yuvBuffer == null || _yuvBuffer.Length < bufSize) _yuvBuffer = new byte[bufSize];
                int outLen = _yuvBuffer.Length;
                unsafe
                {
                    fixed (byte* pIn = data)
                    fixed (byte* pOut = _yuvBuffer)
                    {
                        int r = TvtBridge.Sdk.NativePlayerSDK.VA_Dec_DecodeVideo(_decoderId, (IntPtr)pIn, data.Length, (IntPtr)pOut, ref outLen);
                        if (r != 0 || outLen <= 0) return null;
                        return _yuvBuffer[..outLen];
                    }
                }
            }

            public void Dispose()
            {
                if (_decoderId >= 0) { TvtBridge.Sdk.NativePlayerSDK.VA_Dec_DestroyDecoder(_decoderId); _decoderId = -1; }
            }
        }

        // ─────────────────────────────────────────────────────────
        // Shared Stream
        // ─────────────────────────────────────────────────────────
        private class SharedStream
        {
            public long Handle { get; set; }
            public int Width { get; set; } = 1280;
            public int Height { get; set; } = 720;
            public ConcurrentDictionary<string, WebSocket> Sockets { get; } = new();
            private readonly ILogger _log;
            public SharedStream(ILogger log) { _log = log; }

            // Pre-buffer for NAT/P2P streams: hold up to 30 frames while WebSocket connects
            private readonly System.Collections.Generic.Queue<ArraySegment<byte>> _preBuffer = new();
            private const int PreBufferMax = 30;
            public bool IsPreBuffering => Sockets.IsEmpty;

            private int _isBroadcasting = 0;
            public void Broadcast(ArraySegment<byte> segment)
            {
                // If no WebSocket connected yet, pre-buffer to avoid dropping NAT stream start frames
                if (Sockets.IsEmpty)
                {
                    lock (_preBuffer)
                    {
                        if (_preBuffer.Count >= PreBufferMax) _preBuffer.Dequeue();
                        // Only buffer video frames (type 1), not audio
                        if (segment.Count > 0 && segment.Array![segment.Offset] == 1)
                            _preBuffer.Enqueue(segment);
                    }
                    return;
                }

                // Flush pre-buffer on first real viewer
                List<ArraySegment<byte>>? buffered = null;
                lock (_preBuffer)
                {
                    if (_preBuffer.Count > 0)
                    {
                        buffered = _preBuffer.ToList();
                        _preBuffer.Clear();
                    }
                }

                // CRITICAL: If we're already busy sending a frame, DROP this one.
                if (System.Threading.Interlocked.CompareExchange(ref _isBroadcasting, 1, 0) != 0) return;

                Task.Run(async () => {
                    try
                    {
                        var list = Sockets.Values.Where(s => s.State == WebSocketState.Open).ToList();
                        if (list.Count == 0) return;

                        // Send buffered frames first
                        if (buffered != null)
                        {
                            foreach (var buf in buffered)
                                await Task.WhenAll(list.Select(async ws => {
                                    try { await ws.SendAsync(buf, WebSocketMessageType.Binary, true, CancellationToken.None).ConfigureAwait(false); }
                                    catch { }
                                })).ConfigureAwait(false);
                        }
                        
                        await Task.WhenAll(list.Select(async ws => {
                            try { await ws.SendAsync(segment, WebSocketMessageType.Binary, true, CancellationToken.None).ConfigureAwait(false); }
                            catch { }
                        })).ConfigureAwait(false);
                    }
                    finally 
                    { 
                        System.Threading.Interlocked.Exchange(ref _isBroadcasting, 0); 
                    }
                });
            }
        }

        // ─────────────────────────────────────────────────────────
        // Start live WebSocket stream
        // ─────────────────────────────────────────────────────────
                public async Task HandleLiveWebSocketAsync(WebSocket webSocket, string sessionId, string deviceId, int channelId, int streamTypeInt)
        {
            _logger.LogInformation($"[LIVE-STREAM] Request: Device={deviceId} Ch={channelId} Quality={streamTypeInt}");
            string streamKey = $"{deviceId}_{channelId}_{streamTypeInt}";

            var sharedStream = _sharedStreams.GetOrAdd(streamKey, k => new SharedStream(_logger));
            sharedStream.Sockets[sessionId] = webSocket;

            if (sharedStream.Handle == 0)
            {
                // Rule 10: Bridge resolves existing session or creates P2P session
                int loginHandle = await _sessionManager.EnsureSessionAsync(deviceId);

                if (loginHandle <= 0)
                {
                    _logger.LogError($"[LIVE-STREAM] ❌ ACCESS DENIED for {streamKey}: No valid SDK session found for device.");
                    await webSocket.CloseAsync(WebSocketCloseStatus.InternalServerError, "DEVICE_OFFLINE or AUTH_FAILED", CancellationToken.None);
                    return;
                }

                var device = _deviceManager.GetById(deviceId);
                bool isP2P = device != null && device.ConnectionMode.ToLower() == "p2p";
                
                // Rule 10.4: Map UI channel to SDK channel
                int sdkChannel = channelId;

                var clientInfo = new NET_SDK_CLIENTINFO
                {
                    lChannel = sdkChannel,
                    streamType = streamTypeInt,
                    hPlayWnd = IntPtr.Zero,
                    bNoDecode = 1,
                    // Rule 10: For P2P sessions, force Protocol 2 (Relay) for remote stability
                    lProtocolType = isP2P ? 2 : 0
                };

                _logger.LogInformation($"[LIVE-STREAM] Starting SDK Play: Handle={loginHandle} Ch={sdkChannel} Proto={(isP2P ? "Relay" : "TCP")}");

                long streamHandle = 0;
                await _sdkStreamLock.WaitAsync();
                try
                {
                    streamHandle = DevSdkHelper.NET_SDK_LivePlay(loginHandle, ref clientInfo, _liveDataCallback, IntPtr.Zero);
                    
                    if (streamHandle <= 0)
                    {
                        uint sdkErr = DevSdkHelper.NET_SDK_GetLastError();
                        _logger.LogError($"[LIVE-STREAM] ❌ SDK_LivePlay FAILED. Error={sdkErr} (0x{sdkErr:X})");
                        
                        // Rule 5: Fallback logic for P2P protocol steering
                        if (isP2P)
                        {
                            _logger.LogWarning($"[LIVE-STREAM] Retrying P2P stream with Protocol 0 fallback...");
                            clientInfo.lProtocolType = 0;
                            streamHandle = DevSdkHelper.NET_SDK_LivePlay(loginHandle, ref clientInfo, _liveDataCallback, IntPtr.Zero);
                        }
                    }

                    if (streamHandle > 0)
                    {
                        sharedStream.Handle = streamHandle;
                        _handleToStreamKey[streamHandle] = streamKey;
                        _logger.LogInformation($"[LIVE-STREAM] ✅ SUCCESS: Stream started. Handle={streamHandle}");
                        
                        // Rule 8: Proactive keyframe request for P2P stability
                        if (isP2P)
                        {
                            _ = Task.Run(async () => {
                                for(int i=0; i<5; i++) {
                                    if (sharedStream.Handle <= 0) break;
                                    DevSdkHelper.NET_SDK_MakeKeyFrameEx(loginHandle, sdkChannel, streamTypeInt);
                                    await Task.Delay(2000);
                                }
                            });
                        }
                    }
                }
                finally { _sdkStreamLock.Release(); }

                if (streamHandle <= 0)
                {
                    _logger.LogError($"[LIVE-STREAM] ❌ CRITICAL: Failed to start SDK stream for {streamKey}");
                    await webSocket.CloseAsync(WebSocketCloseStatus.InternalServerError, "SDK_STREAM_FAILED", CancellationToken.None);
                    return;
                }
            }
            else
            {
                _logger.LogInformation($"[LIVE-STREAM] Reusing existing stream handle={sharedStream.Handle} for {sessionId}");
            }

            var buf = new byte[1024];
            try
            {
                while (webSocket.State == WebSocketState.Open)
                {
                    var r = await webSocket.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None);
                    if (r.MessageType == WebSocketMessageType.Close) break;
                }
            }
            catch (Exception ex) { _logger.LogWarning($"[WS_ERROR] {sessionId}: {ex.Message}"); }
            finally
            {
                sharedStream.Sockets.TryRemove(sessionId, out _);
                _logger.LogInformation($"[WS_CLOSE] {sessionId} remaining={sharedStream.Sockets.Count}");
                if (sharedStream.Sockets.IsEmpty) _ = CheckAndCleanupAsync(streamKey);
            }
        }

        private async Task<(int UserId, string SessionId)> ResolveUserIdExAsync(string sessionId, string deviceId, bool forceFresh = false)
        {
            _logger.LogInformation($"[Resolve] SessionId='{sessionId}' DeviceId='{deviceId}' Fresh={forceFresh}");

            // 1. If we have a sessionId (from a legacy call or specific session request), try to find it
            if (!string.IsNullOrEmpty(sessionId) && !sessionId.StartsWith("live_view_"))
            {
                var existingHandle = _sessionManager.GetSessionHandle(deviceId);
                if (existingHandle > 0) return (existingHandle, sessionId);
            }

            // 2. Use SdkSessionManager for unified NAT/LAN login
            if (!string.IsNullOrEmpty(deviceId))
            {
                var device = _deviceManager.GetById(deviceId);
                if (device != null)
                {
                    var result = await _sessionManager.LoginAsync(device, forceFresh);
                    if (result.Success)
                    {
                        return (result.Handle, device.Id);
                    }
                    else
                    {
                        _logger.LogError($"[LiveStream] Failed to resolve session for {device.Name}: {result.Message}");
                    }
                }
            }
            
            return (-1, "");
        }

        public async Task StopStreamSessionAsync(string sessionId)
        {
            foreach (var kvp in _sharedStreams)
            {
                if (kvp.Value.Sockets.TryRemove(sessionId, out var ws))
                {
                    try { if (ws.State == WebSocketState.Open) await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Stopped", CancellationToken.None); } catch { }
                }
                if (kvp.Value.Sockets.IsEmpty) await CheckAndCleanupAsync(kvp.Key);
            }
        }

        private async Task CheckAndCleanupAsync(string streamKey)
        {
            if (!_sharedStreams.TryGetValue(streamKey, out var stream)) return;
            if (!stream.Sockets.IsEmpty) return;

            _logger.LogInformation($"[CLEANUP] {streamKey} – 5 s grace before teardown");
            await Task.Delay(5000);
            if (!stream.Sockets.IsEmpty) { _logger.LogInformation($"[CLEANUP_ABORTED] {streamKey} – viewer reconnected"); return; }

            if (_sharedStreams.TryRemove(streamKey, out _))
            {
                if (stream.Handle > 0)
                {
                    await _sdkStreamLock.WaitAsync();
                    try {
                        DevSdkHelper.NET_SDK_StopLivePlay(stream.Handle);
                        _handleToStreamKey.TryRemove(stream.Handle, out _);
                        _logger.LogInformation($"[CLEANUP] SDK stream stopped: {streamKey}");
                    } finally { _sdkStreamLock.Release(); }
                }
                if (_decoders.TryRemove(stream.Handle, out var dec)) dec.Dispose();
                if (_ffmpegEncoders.TryRemove(stream.Handle, out var fenc)) fenc.Dispose();
                _frameCounters.TryRemove(stream.Handle, out _);
            }
        }

        private readonly ConcurrentDictionary<long, FfmpegEncoder> _ffmpegEncoders = new();

        // ─────────────────────────────────────────────────────────
        // SDK Callback → decode → JPEG → WebSocket broadcast
        // ─────────────────────────────────────────────────────────
        private void LiveDataCallback(long lLiveHandle, NET_SDK_FRAME_INFO fi, IntPtr pBuffer, IntPtr pUser)
        {
            _logger.LogInformation($"[CB] Handle={lLiveHandle} Type={fi.frameType} Len={fi.length}");

            if (fi.length <= 0 || fi.length > 20 * 1024 * 1024) return; // Ignore invalid frames

            // Debug: log first 5 packets per handle
            int cnt = _frameCounters.AddOrUpdate(lLiveHandle, 1, (_, v) => v + 1);

            // Find owning stream - Optimized with dict lookup
            SharedStream? target = null;
            if (_handleToStreamKey.TryGetValue(lLiveHandle, out string? streamKey))
            {
                _sharedStreams.TryGetValue(streamKey, out target);
            }

            // Allow pre-buffering even when no socket is connected yet (NAT race condition fix)
            if (target == null) return;

    if (cnt <= 20 || cnt % 1000 == 0) 
      _logger.LogInformation($"[CB] Handle={lLiveHandle} Type={fi.frameType} Len={fi.length} #{cnt}");

    // Accept all frame types that aren't pure audio (type 2 / DD_FRAME_TYPE_AUDIO)
    bool isAudio = fi.frameType == 2 || fi.frameType == 102; // TVT Audio types
    bool isVideo = !isAudio && fi.length > 5;

    byte[] raw = new byte[fi.length];
    Marshal.Copy(pBuffer, raw, 0, (int)fi.length);

    if (isAudio)
    {
        if (cnt % 500 == 0) _logger.LogInformation($"[Audio] Arrival for Handle={lLiveHandle}");
        // Pass G.711 audio through raw: [ type=2 | 4B len | data ]
        target.Broadcast(new ArraySegment<byte>(BuildPacket(2, raw)));
        return;
    }

            if (!isVideo) 
            {
                if (cnt <= 20) _logger.LogInformation($"[SKIP] Non-video/audio type={fi.frameType}");
                return;
            }

            // ── Strip proprietary TVT header (be more aggressive) ──
            int payOff = -1;
            // Scan much deeper for start codes in NAT packets (00 00 01 or 00 00 00 01)
            int limit = Math.Min(2048, raw.Length - 4); 
            for (int i = 0; i < limit; i++)
            {
                if (raw[i] == 0 && raw[i + 1] == 0)
                {
                    if (raw[i + 2] == 1) { payOff = i; break; }
                    if (raw[i + 2] == 0 && raw[i + 3] == 1) { payOff = i; break; }
                }
            }

            if (cnt == 1 || cnt == 1000) 
            {
                Console.WriteLine($"[STRIP_DEBUG] Hand={lLiveHandle} RawLen={raw.Length} PayOff={payOff} Type={fi.frameType}");
                if (cnt == 1) Console.WriteLine($"[STRIP_HEX_RAW] {BitConverter.ToString(raw[..Math.Min(64, raw.Length)])}");
            }

            byte[] payload;
    if (payOff >= 0) { payload = raw[payOff..]; }
    else 
    {
        if (raw.Length <= 40) return;
        payload = raw[40..]; 
    }

    // ── Detect codec (H.264 vs H.265) and Create Encoder ──
    if (_ffmpegEncoders.TryGetValue(lLiveHandle, out var enc))
    {
        if (enc.HasExited)
        {
            _ffmpegEncoders.TryRemove(lLiveHandle, out _);
            enc.Dispose();
            enc = null;
        }
    }

    if (enc == null)
    {
        // Use raw data to check for codec strings (often in Type 5 header)
        string rawString = Encoding.ASCII.GetString(raw, 0, Math.Min(raw.Length, 128));
        bool isH265 = rawString.Contains("HEVC") || rawString.Contains("H265") || fi.frameType == 10;
        bool isH264 = !isH265 && (rawString.Contains("H264") || fi.frameType == 1);

        if (payOff >= 0)
        {
            int scLen = (payload.Length > 2 && payload[2] == 1) ? 3 : 4;
            if (payload.Length > scLen)
            {
                byte b1 = payload[scLen];
                // HEVC NAL Unit Types: 32 (VPS), 33 (SPS), 34 (PPS), 19-21 (IDR)
                int naluHevc = (b1 >> 1) & 0x3F;
                int naluAvc  = b1 & 0x1F;

                if (!isH265) isH265 = (naluHevc >= 32 && naluHevc <= 34) || naluHevc == 19 || b1 == 0x40;
                if (!isH264) isH264 = !isH265 && (naluAvc == 7 || naluAvc == 8 || naluAvc == 5);
            }
        }

        if (!isH265 && !isH264) return;

        // IDR Gate: Only start encoder on a KEYFRAME
        bool isKeyframe = (fi.frameType == 5 || fi.frameType == 16); // TVT Keyframe types
        if (payOff >= 0)
        {
            int scLen = (payload.Length > 2 && payload[2] == 1) ? 3 : 4;
            if (payload.Length > scLen)
            {
                byte b1 = payload[scLen];
                int naluHevc = (b1 >> 1) & 0x3F;
                int naluAvc  = b1 & 0x1F;
                isKeyframe |= (isH265 && ((naluHevc >= 16 && naluHevc <= 23) || naluHevc >= 32)) ||
                             (isH264 && (naluAvc == 7 || naluAvc == 8 || naluAvc == 5));
            }
        }

        if (!isKeyframe)
        {
            if (cnt % 200 == 0) _logger.LogInformation($"[IDR_GATE] Waiting for keyframe for {lLiveHandle}.");
            return;
        }

        _logger.LogInformation($"[CODEC] Creating {(isH265 ? "H.265" : "H.264")} encoder for Handle={lLiveHandle}");
        enc = new FfmpegEncoder(
            isH265,
            (jpegFrame) => { target.Broadcast(new ArraySegment<byte>(BuildPacket(1, jpegFrame))); },
            _logger,
            target.Width > 0 ? target.Width : 1280,
            target.Height > 0 ? target.Height : 720
        );
        _ffmpegEncoders.TryAdd(lLiveHandle, enc);
    }

    if (payload.Length > 0) enc.WriteFrame(payload);
        }

        public static byte[] BuildPacket(byte type, byte[] data)
        {
            byte[] pkt = new byte[5 + data.Length];
            pkt[0] = type;
            Buffer.BlockCopy(BitConverter.GetBytes(data.Length), 0, pkt, 1, 4);
            Buffer.BlockCopy(data, 0, pkt, 5, data.Length);
            return pkt;
        }

        private static byte[]? YuvToJpeg(byte[] yuv, int w, int h)
        {
            try
            {
                int ySize = w * h;
                int uvSize = ySize / 4;
                if (yuv.Length < ySize + uvSize * 2) return null;

                using var bmp = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                var bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
                unsafe
                {
                    byte* b0 = (byte*)bd.Scan0;
                    fixed (byte* pRaw = yuv)
                    {
                        byte* pY = pRaw;
                        byte* pU = pRaw + ySize;
                        byte* pV = pRaw + ySize + uvSize;
                        int stride = bd.Stride;
                        for (int row = 0; row < h; row++)
                        {
                            for (int col = 0; col < w; col++)
                            {
                                int Y = pY[row * w + col];
                                int U = pU[(row / 2) * (w / 2) + (col / 2)] - 128;
                                int V = pV[(row / 2) * (w / 2) + (col / 2)] - 128;
                                int R = Clamp(Y + (int)(1.402 * V));
                                int G = Clamp(Y - (int)(0.34414 * U) - (int)(0.71414 * V));
                                int B = Clamp(Y + (int)(1.772 * U));
                                int pos = row * stride + col * 3;
                                b0[pos]     = (byte)B;
                                b0[pos + 1] = (byte)G;
                                b0[pos + 2] = (byte)R;
                            }
                        }
                    }
                }
                bmp.UnlockBits(bd);

                var jpegCodec = Array.Find(ImageCodecInfo.GetImageEncoders(),
                    e => e.FormatID == ImageFormat.Jpeg.Guid)!;
                var ep = new EncoderParameters(1);
                ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 72L);
                using var ms = new System.IO.MemoryStream();
                bmp.Save(ms, jpegCodec, ep);
                return ms.ToArray();
            }
            catch { return null; }
        }

        private static int Clamp(int v) => v < 0 ? 0 : v > 255 ? 255 : v;

        // ─────────────────────────────────────────────────────────
        // Voice / Talk
        // ─────────────────────────────────────────────────────────
        public async Task HandleVoiceWebSocketAsync(WebSocket webSocket, string sessionId, int channelId)
        {
            _logger.LogInformation($"[WS-Voice] Session={sessionId} Ch={channelId}");
            var session = _deviceService.GetSessionInfo(sessionId);
            if (session == null) { await CloseWs(webSocket, WebSocketCloseStatus.InternalServerError, "Bad session"); return; }

            var talk = (ITvtTalkService)_serviceProvider.GetService(typeof(ITvtTalkService))!;
            var (ok, msg) = await talk.StartTalkAsync(sessionId, channelId, false);
            if (!ok) { await CloseWs(webSocket, WebSocketCloseStatus.InternalServerError, msg); return; }

            try
            {
                byte[] buf = new byte[8192];
                while (webSocket.State == WebSocketState.Open)
                {
                    var r = await webSocket.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None);
                    if (r.MessageType == WebSocketMessageType.Close) break;
                    if (r.MessageType == WebSocketMessageType.Binary && r.Count > 0)
                    {
                        byte[] d = new byte[r.Count]; Array.Copy(buf, 0, d, 0, r.Count);
                        talk.SendAudioData(sessionId, d);
                    }
                }
            }
            catch (Exception ex) { _logger.LogWarning($"[WS-Voice] {ex.Message}"); }
            finally
            {
                await talk.StopTalkAsync(sessionId);
                await CloseWs(webSocket, WebSocketCloseStatus.NormalClosure, "Done");
            }
        }

        private static async Task CloseWs(WebSocket ws, WebSocketCloseStatus s, string d)
        {
            try { if (ws.State == WebSocketState.Open) await ws.CloseAsync(s, d, CancellationToken.None); } catch { }
        }

        // ─────────────────────────────────────────────────────────
        // Legacy / compatibility stubs
        // ─────────────────────────────────────────────────────────
        public async Task StartPlaybackOverlayAsync(string sessionId, string deviceId, int channelId, DateTime start, DateTime end, int streamType, string tileId, IntPtr hWnd)
        {
            _logger.LogInformation($"[LiveStreamService] StartPlaybackOverlay: Tile={tileId} Ch={channelId} session={sessionId} start={start}");

            using var scope = _serviceProvider.CreateScope();
            var playbackService = scope.ServiceProvider.GetRequiredService<ITvtPlaybackService>();

            try
            {
                // If there's an existing stream handle for this tile, stop it first
                if (_windowHandles.TryRemove(tileId, out long oldHandle))
                {
                    _logger.LogInformation($"[LiveStreamService] Stopping previous handle {oldHandle} for tile {tileId}");
                    await playbackService.StopPlaybackAsync(oldHandle);
                }

                // Start native playback rendering to hWnd
                long playbackHandle = await playbackService.StartPlaybackAsync(sessionId, channelId, start, end, hWnd, streamType);
                
                if (playbackHandle > 0)
                {
                    _windowHandles[tileId] = playbackHandle;
                    _logger.LogInformation($"[LiveStreamService] Native playback started successfully. Handle={playbackHandle}");
                    
                    // Force a layout refresh to ensure window is visible
                    _windowService.UpdateLayout(new[] { new TileLayout { TileId = tileId, Visible = true } });
                }
                else
                {
                    throw new Exception("SDK failed to start native playback handle");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[LiveStreamService] Playback Overlay failed for tile {tileId}");
                throw;
            }
        }

        public async Task StartLiveStreamAsync(string sessionId, string deviceId, int channelId, int streamType, string tileId, string path = "", string parentHWnd = "", int x = 0, int y = 0, int w = 0, int h = 0)
        {
            // 0. Avoid duplicate start — just reposition the existing overlay
            if (_windowHandles.TryGetValue(tileId, out var existingHandle) || _gstProcesses.ContainsKey(tileId))
            {
                _logger.LogInformation($"[LiveStream] Tile {tileId} already has active stream {existingHandle}. Resyncing position.");
                _windowService.UpdateLayout(new[] { new TileLayout { TileId = tileId, X = x, Y = y, W = w, H = h, Visible = true, ParentHWnd = parentHWnd } });
                return;
            }

            _logger.LogInformation($"[LiveStream] Start Request: Tile={tileId}, Ch={channelId}, Device={deviceId}, Rect=({x},{y},{w}x{h}), Parent={parentHWnd}");

            // 1. Create native hosting window (WS_CHILD integrated into Electron)
            IntPtr hwnd = await _windowService.CreateWindowAsync(tileId, x, y, w, h, parentHWnd);
            _logger.LogInformation($"[LiveStream] Overlay HWND created: {hwnd.ToInt64():X}");
            
            _windowService.UpdateLayout(new[] { new TileLayout { TileId = tileId, X = x, Y = y, W = w, H = h, Visible = true, ParentHWnd = parentHWnd } });
            if (hwnd == IntPtr.Zero) throw new Exception("Failed to create overlay window");

            // Requirement: Don't stream if camera is offline
            // Requirement: Don't stream if camera/channel is offline
            var deviceObj = _deviceManager.GetById(deviceId) ?? _deviceManager.GetAll().FirstOrDefault(d => d.IpAddress == deviceId);
            if (deviceObj != null && deviceObj.ChannelsList != null && deviceObj.ChannelsList.Count > 0)
            {
                var ch = deviceObj.ChannelsList.FirstOrDefault(c => 
                    c.ChannelId == channelId || 
                    c.ChannelIndex == channelId ||
                    c.ChannelId == channelId ||
                    c.ChannelIndex == channelId);

                if (ch != null)
                {
                    if (!ch.IsOnline && !ch.Online)
                    {
                        _logger.LogWarning($"[LiveStream] Blocking native stream for {tileId}: Channel {channelId} is OFFLINE.");
                        _windowService.DestroyWindow(tileId);
                        return;
                    }
                }
                else if (deviceObj.Type != null && (deviceObj.Type.Contains("nvr") || deviceObj.Type.Contains("dvr")))
                {
                    _logger.LogWarning($"[LiveStream] Blocking native stream for {tileId}: Channel {channelId} not found in NVR list.");
                    _windowService.DestroyWindow(tileId);
                    return;
                }
            }

            long handle = 0;
            int sdkErr = 0;

            // Try resolving UserID and capturing SessionId
            var (lUserID, sid) = await ResolveUserIdExAsync(sessionId, deviceId); 
            if (lUserID >= 0)
            {
                _tileSessionIds[tileId] = sid; // Store for Talk later
                _tileChannels[tileId] = channelId; // Store 0-based channel index for Talk

                int logicalChannel = channelId; 
                var dev = _deviceManager.GetById(deviceId) ?? _deviceManager.GetAll().FirstOrDefault(d => d.IpAddress == deviceId);
                
                bool isIpcType = dev != null && dev.Type != null && 
                            (dev.Type.Contains("camera", StringComparison.OrdinalIgnoreCase) || 
                             dev.Type.Contains("ipc", StringComparison.OrdinalIgnoreCase));

                if (isIpcType)
                {
                    // Requirement 1.1: Logical Channel ID formula for standalone IP cameras
                    // $ID = (Camera * 100) + Stream$ (Stream 1 = Main, 2 = Sub)
                    int camIdx = (channelId <= 0) ? 1 : channelId;
                    logicalChannel = (camIdx * 100) + (streamType == 0 ? 1 : 2);
                    _logger.LogInformation($"[LogicalChannel] IP Camera detected. Remapping {channelId} -> {logicalChannel}");
                }
                else
                {
                    if (logicalChannel > 0) logicalChannel -= 1;
                    else if (logicalChannel < 0) logicalChannel = 0;
                }


                // Detect NAT/P2P status for remote streaming protocol
                var devObj = _deviceManager.GetById(deviceId);
                bool isRemoteP2P = devObj != null && (devObj.NatStatus == "Connected" || (devObj.LastLoginMode?.Contains("WAN") ?? false));
                if (isRemoteP2P)
                {
                    _logger.LogInformation($"[LiveStream] 🌐 Remote P2P mode detected for {deviceId} (Native). Setting protocol to NAT-Relay.");
                }

                var clientInfo = new NET_SDK_CLIENTINFO
                {
                    lChannel = logicalChannel, 
                    streamType = streamType,
                    hPlayWnd = hwnd,
                    bNoDecode = 0,
                    lProtocolType = isRemoteP2P ? (int)2 : (int)0
                };

                await _sdkStreamLock.WaitAsync();
                try
                {
                    _logger.LogInformation($"[LiveStream] StartNative for {deviceId} Ch={logicalChannel} Type={streamType}");
                    handle = DevSdkHelper.NET_SDK_LivePlay(lUserID, ref clientInfo, null, IntPtr.Zero);
                    sdkErr = (int)DevSdkHelper.NET_SDK_GetLastError();

                    if (handle <= 0)
                    {
                        _logger.LogWarning($"[LiveStream] Native LivePlay failed (Err={sdkErr}) for {deviceId} Ch={logicalChannel}. NO FALLBACK.");
                    }
                    await Task.Delay(50);
                }
                finally { _sdkStreamLock.Release(); }

                if (handle <= 0)
                {
                    _logger.LogWarning($"[LiveStream] SDK Error {sdkErr} for {deviceId}. Forcing fresh login retry...");
                    var retryRes = await ResolveUserIdExAsync("", deviceId, forceFresh: true);
                    if (retryRes.UserId >= 0)
                    {
                         lUserID = retryRes.UserId;
                         _tileSessionIds[tileId] = retryRes.SessionId;
                         
                         await _sdkStreamLock.WaitAsync();
                         try
                         {
                             clientInfo.lChannel = logicalChannel;
                             handle = DevSdkHelper.NET_SDK_LivePlay(lUserID, ref clientInfo, null, IntPtr.Zero);
                             // Fallback removed
                             sdkErr = (int)DevSdkHelper.NET_SDK_GetLastError();
                             await Task.Delay(50);
                         }
                         finally { _sdkStreamLock.Release(); }
                    }
                }
            }

            if (handle > 0)
            {
                _windowHandles[tileId] = handle;
                DevSdkHelper.NET_SDK_OpenSound(handle);
                DevSdkHelper.NET_SDK_Volume(handle, 100);
                _logger.LogInformation($"[LiveStream] Native SDK overlay started. Handle={handle}");
                return;
            }
            else
            {
                _logger.LogWarning($"[LiveStream] SDK_LivePlay failed for {deviceId}: {sdkErr}. Falling back to RTSP.");
            }

            // 4. Fallback: RTSP via GStreamer or FFplay
            _logger.LogInformation($"[LiveStream] Using RTSP Fallback for Device={deviceId} Ch={channelId}");
            await StartRtspFallbackAsync(deviceId, channelId, streamType, path, hwnd, tileId);
        }


        private Task StartRtspFallbackAsync(string deviceId, int channelId, int streamType, string path, IntPtr hwnd, string tileId)
        {
            var dev = _deviceManager.GetById(deviceId);
            if (dev == null) {
                _logger.LogError($"[LiveStream] Cannot fallback to RTSP: Device {deviceId} not found.");
                return Task.CompletedTask;
            }

            string[] rtspPaths;
            if (!string.IsNullOrEmpty(path)) {
                rtspPaths = new[] { path };
            } else if (!string.IsNullOrEmpty(dev.RtspPath)) {
                rtspPaths = new[] { dev.RtspPath };
            } else {
                rtspPaths = streamType == 1
                    ? new[] { "user2", "live/ch01/sub", "Streaming/Channels/102", "ch01.264" }
                    : new[] { "user1", "live/ch01/main", "Streaming/Channels/101", "ch01.264" };
            }

            int rtspPort = 554;
            bool gstFound = true; // Assume true as we'll try and if it fails once we mark false

            // Ensure we don't have a port at the end of the IP already (e.g. 192.168.1.19:6036)
            string cleanIp = dev.IpAddress.Split(':')[0];

            foreach (var p in rtspPaths)
            {
                string rtspUrl = $"rtsp://{dev.Username}:{dev.Password}@{cleanIp}:{rtspPort}/{p}";
                string loggedUrl = $"rtsp://{dev.Username}:***@{cleanIp}:{rtspPort}/{p}";
                _logger.LogInformation($"[LiveStream] Trying RTSP fallback: {loggedUrl} -> HWND {hwnd}");

                if (gstFound) {
                    try {
                        string gstArgs = $"rtspsrc location=\"{rtspUrl}\" latency=100 ! rtph264depay ! h264parse ! decodebin ! d3d11videosink force-aspect-ratio=true window-handle={hwnd}";
                        var proc = Process.Start(new ProcessStartInfo {
                            FileName = "gst-launch-1.0",
                            Arguments = gstArgs,
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            RedirectStandardError = true
                        });
                        if (proc != null) {
                            _gstProcesses[tileId] = proc;
                            _windowHandles[tileId] = -999;
                            _logger.LogInformation($"[LiveStream] GStreamer RTSP started (PID {proc.Id}) for {tileId}");
                            return Task.CompletedTask;
                        }
                    } catch (Exception ex) when (ex.Message.Contains("find the file") || ex.Message.Contains("No such file")) {
                        _logger.LogWarning("[LiveStream] gst-launch-1.0 not found. Falling back to ffplay.");
                        gstFound = false;
                    } catch (Exception ex) {
                        _logger.LogError($"[LiveStream] GStreamer failed for {p}: {ex.Message}");
                    }
                }
            }

            // ── FFplay fallback (renders to a dedicated window — HWND embedding not supported by ffplay) ──
            try {
                // Try first path with ffplay
                string bestUrl = $"rtsp://{dev.Username}:{dev.Password}@{dev.IpAddress}:{rtspPort}/{rtspPaths[0]}";
                string ffArgs = $"-rtsp_transport tcp -i \"{bestUrl}\" -noborder -alwaysontop -an -window_title \"Tile_{tileId}\"";
                var proc = Process.Start(new ProcessStartInfo {
                    FileName = "ffplay",
                    Arguments = ffArgs,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
                if (proc != null) {
                    _gstProcesses[tileId] = proc;
                    _windowHandles[tileId] = -998;
                    _logger.LogInformation($"[LiveStream] FFplay RTSP started (PID {proc.Id}) for {tileId}");

                    // Try to re-parent ffplay's window into our overlay window after it opens
                    _ = Task.Run(async () => {
                        await Task.Delay(1500); // Wait for ffplay to create its window
                        try {
                            var ffWnd = proc.MainWindowHandle;
                            if (ffWnd != IntPtr.Zero) {
                                SetParent(ffWnd, hwnd);
                                _logger.LogInformation($"[LiveStream] Reparented ffplay window to tile HWND");
                            }
                        } catch {}
                    });
                    return Task.CompletedTask;
                }
            } catch (Exception ex) {
                _logger.LogError($"[LiveStream] FFplay fallback also failed: {ex.Message}. No video renderer available.");
            }

            _logger.LogError($"[LiveStream] All RTSP renderers failed for {tileId}. Install GStreamer or FFmpeg.");
            return Task.CompletedTask;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);



        public async Task SetVolumeAsync(string tileId, int volume, string track = "main")
        {
            _logger.LogInformation($"[LiveStream] Setting volume for Tile={tileId} track={track} to {volume}%");
            _tileAudioTracks[tileId] = track; // Store track for HW audio relay

            if (_windowHandles.TryGetValue(tileId, out var handle))
            {
                // Only set volume if it's an SDK stream (handle > 0)
                if (handle > 0)
                {
                    // If switching tracks, we might need to OpenSound for that track here.
                    // Placeholder for actual track-switching logic if the SDK supports it.
                    DevSdkHelper.NET_SDK_Volume(handle, (ushort)Math.Clamp(volume, 0, 100));
                }
            }
            await Task.CompletedTask;
        }

        public async Task<(bool Success, string Message)> StartTalkAsync(string tileId)
        {
            if (_tileSessionIds.TryGetValue(tileId, out var sid))
            {
                int ch = _tileChannels.TryGetValue(tileId, out var val) ? val : 0;
                _logger.LogInformation($"[LiveStream] Starting talk for tile {tileId} via session {sid} on channel {ch}");
                // Always use local mic = true: auto-detects best available microphone
                return await _talkService.StartTalkAsync(sid, ch, useLocalMic: true);
            }
            return (false, "Session not found for tile");
        }

        public async Task StopTalkAsync(string tileId)
        {
            if (_tileSessionIds.TryGetValue(tileId, out var sid))
            {
                _logger.LogInformation($"[LiveStream] Stopping talk for tile {tileId}");
                await _talkService.StopTalkAsync(sid);
            }
        }

        public async Task StopNativeStreamAsync(string tileId)
        {
            if (_windowHandles.TryRemove(tileId, out var handle))
            {
                if (_tileSessionIds.TryRemove(tileId, out var sid))
                {
                    await _talkService.StopTalkAsync(sid);
                }

                if (handle > 0 && handle != -999 && handle != -998) 
                {
                    DevSdkHelper.NET_SDK_StopLivePlay(handle);
                    _logger.LogInformation($"[LiveStream] Stopped SDK stream handle {handle}");
                }
                
                if (_gstProcesses.TryRemove(tileId, out var proc))
                {
                    try { if (!proc.HasExited) proc.Kill(); } catch { }
                    proc.Dispose();
                    _logger.LogInformation($"[LiveStream] Terminated GStreamer/FFplay fallback for {tileId}");
                }

                _windowService.DestroyWindow(tileId);
                await Task.CompletedTask;
            }
        }

        public async Task StopAllNativeStreamsAsync()
        {
            foreach (var t in _windowHandles.Keys.ToArray()) 
            {
                await StopNativeStreamAsync(t);
            }
        }

        public async Task PausePlaybackAsync(string tileId)
        {
            if (_windowHandles.TryGetValue(tileId, out var handle) && handle > 0)
                await _playbackService.ControlPlaybackAsync(handle, "pause", 0);
        }

        public async Task ResumePlaybackAsync(string tileId)
        {
            if (_windowHandles.TryGetValue(tileId, out var handle) && handle > 0)
                await _playbackService.ControlPlaybackAsync(handle, "resume", 0);
        }

        public async Task SeekPlaybackAsync(string tileId, long timestamp)
        {
            if (_windowHandles.TryGetValue(tileId, out var handle) && handle > 0)
                await _playbackService.ControlPlaybackAsync(handle, "seek", (int)timestamp);
        }

        public async Task SetSpeedPlaybackAsync(string tileId, int speed)
        {
            if (_windowHandles.TryGetValue(tileId, out var handle) && handle > 0)
            {
                string cmd = speed >= 0 ? "fast" : "slow";
                await _playbackService.ControlPlaybackAsync(handle, cmd, Math.Abs(speed));
            }
        }

        public async Task UpdateLayoutAsync(List<TileLayout> layouts)
        {
             _windowService.UpdateLayout(layouts);
             await Task.CompletedTask;
        }

        public Task StopLiveStreamAsync(string sessionId) => StopStreamSessionAsync(sessionId);

        public async Task<List<ChannelInfo>> GetChannelsForSessionOrDeviceAsync(string sessionId, string deviceId = "")
        {
            var channels = _deviceService.GetChannelList(sessionId);
            if ((channels == null || channels.Count == 0) && !string.IsNullOrEmpty(deviceId))
            {
                _logger.LogInformation($"[LiveStream] Session {sessionId} invalid or empty. Attempting recovery for device {deviceId}");
                var (userId, newSid) = await ResolveUserIdExAsync("", deviceId);
                if (userId >= 0)
                {
                    return _deviceService.GetChannelList(newSid);
                }
            }
            return channels ?? new List<ChannelInfo>();
        }
    }
}
