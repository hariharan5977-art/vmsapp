using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using DevSdkByCS;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Diagnostics;
using TvtBridge.Helpers;
using System.Threading;
using System.Linq;
using System.Text;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace TvtBridge.Services
{
    public interface ITvtLiveStreamService
    {
        Task StartLiveStreamAsync(string sessionId, string deviceId, int channelId, int streamType, string tileId, string path = "", string parentHWnd = "", int x = 0, int y = 0, int w = 0, int h = 0);
        Task StopLiveStreamAsync(string sessionId);
        Task StopNativeStreamAsync(string tileId);
        Task StopAllNativeStreamsAsync();
        Task HandleVoiceWebSocketAsync(WebSocket webSocket, string sessionId, int channelId);
        Task HandleLiveWebSocketAsync(System.Net.WebSockets.WebSocket webSocket, string sessionId, string deviceId, int channelId, int streamType, bool preferRaw = false);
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
        /// <summary>Pre-warms the SDK session for a device so first-frame latency is minimized.</summary>
        Task<bool> PreWarmSessionAsync(string deviceId);
        bool HasActiveStreams(string deviceId);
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
        private readonly ConcurrentDictionary<string, Process> _gstProcesses = new(); // legacy GStreamer/FFplay RTSP tile rendering
        private readonly ConcurrentDictionary<string, string> _tileSessionIds = new();
        private readonly ConcurrentDictionary<string, int> _tileChannels = new();
        private readonly ITvtTalkService _talkService;
        private readonly ITvtPlaybackService _playbackService;

        // Shared stream table keyed by "deviceId_channel_streamType"
        private readonly ConcurrentDictionary<string, SharedStream> _sharedStreams = new();
        // Frame counters for debug logging
        private readonly ConcurrentDictionary<long, int> _frameCounters = new();
        // Cached codec mapping per live handle
        private readonly ConcurrentDictionary<long, bool> _isH265Map = new();

        private readonly ConcurrentDictionary<string, string> _tileAudioTracks = new(); 
        // ⚡ PERFORMANCE: Per-stream-key locks instead of one global lock.
        // NET_SDK_LivePlay can run concurrently for different device+channel+type combos.
        // Only the exact same stream needs serialization (to prevent double-start).
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _streamLocks = new();
        private SemaphoreSlim GetStreamLock(string streamKey) =>
            _streamLocks.GetOrAdd(streamKey, _ => new SemaphoreSlim(1, 1));
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _deviceStreamLocks = new();
        private SemaphoreSlim GetDeviceStreamLock(string deviceId) =>
            _deviceStreamLocks.GetOrAdd(deviceId, _ => new SemaphoreSlim(1, 1));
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
        // Shared Stream
        // ─────────────────────────────────────────────────────────
        private class SharedStream
        {
            public long Handle { get; set; }
            public int Width { get; set; } = 640;
            public int Height { get; set; } = 360;
            public ConcurrentDictionary<string, WebSocket> Sockets { get; } = new();
            private readonly ILogger _log;
            public SharedStream(ILogger log) { _log = log; }
            public bool IsRawPassthroughPreferred { get; set; }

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



            private FfmpegEncoder? _ffmpegEncoder;
            private readonly object _ffmpegLock = new object();

            // Cached VPS/SPS/PPS Annex B bytes extracted from the codec "format" frame (type=5).
            // These are prepended to the first IDR keyframe so FFmpeg has the codec context.
            private byte[]? _cachedParamSets;
            public byte[]? CachedParamSets => _cachedParamSets;

            public void StoreParameterSets(byte[] annexBParamNalus)
            {
                _cachedParamSets = annexBParamNalus;
                // If encoder already exists, push updated params so it restarts the injection
                lock (_ffmpegLock)
                {
                    _ffmpegEncoder?.SetParameterSets(annexBParamNalus);
                }
            }

            public void EnableJpegFallback(bool isH265)
            {
                lock (_ffmpegLock)
                {
                    if (_ffmpegEncoder == null || _ffmpegEncoder.HasExited)
                    {
                        _ffmpegEncoder?.Dispose();
                        _ffmpegEncoder = new FfmpegEncoder(
                            isH265,
                            jpegBytes =>
                            {
                                byte[] packet = BuildPacket(7, jpegBytes);
                                Broadcast(new ArraySegment<byte>(packet));
                            },
                            _log,
                            Width > 0 ? Width : 640,
                            Height > 0 ? Height : 360
                        );
                        // Inject any already-cached parameter sets into the new encoder
                        if (_cachedParamSets != null)
                            _ffmpegEncoder.SetParameterSets(_cachedParamSets);
                    }
                }
            }

            public void WriteFallbackFrame(byte[] annexBPayload)
            {
                lock (_ffmpegLock)
                {
                    _ffmpegEncoder?.WriteFrame(annexBPayload);
                }
            }

            public void Dispose()
            {
                lock (_ffmpegLock)
                {
                    _ffmpegEncoder?.Dispose();
                    _ffmpegEncoder = null;
                }
            }
        }

        // ─────────────────────────────────────────────────────────
        // Pre-warm: establish SDK session before streaming starts
        // ─────────────────────────────────────────────────────────
        public async Task<bool> PreWarmSessionAsync(string deviceId)
        {
            _logger.LogInformation($"[PRE-WARM] Warming up SDK session for device {deviceId}...");
            int handle = await _sessionManager.EnsureSessionAsync(deviceId);
            if (handle > 0)
            {
                _logger.LogInformation($"[PRE-WARM] ✅ Session ready for {deviceId} (Handle={handle})");
                return true;
            }
            _logger.LogWarning($"[PRE-WARM] ⚠️ Could not establish session for {deviceId}");
            return false;
        }

        public bool HasActiveStreams(string deviceId)
        {
            string prefix = deviceId + "_";
            return _sharedStreams.Any(kvp => kvp.Key.StartsWith(prefix) && !kvp.Value.Sockets.IsEmpty);
        }

        // ─────────────────────────────────────────────────────────
        // Start live WebSocket stream
        // ─────────────────────────────────────────────────────────
        public async Task HandleLiveWebSocketAsync(WebSocket webSocket, string sessionId, string deviceId, int channelId, int streamTypeInt, bool preferRaw = false)
        {
            _logger.LogInformation($"[LIVE-STREAM] Request: Device={deviceId} Ch={channelId} Quality={streamTypeInt} PreferRaw={preferRaw}");
            string streamKey = $"{deviceId}_{channelId}_{streamTypeInt}";

            var sharedStream = _sharedStreams.GetOrAdd(streamKey, k => new SharedStream(_logger));
            sharedStream.IsRawPassthroughPreferred = preferRaw;
            sharedStream.Sockets[sessionId] = webSocket;

            if (sharedStream.Handle == 0)
            {
                // ⚡ PERFORMANCE: Resolve SDK session BEFORE acquiring the global stream lock.
                // Login (especially P2P/NAT) can take several seconds — doing it inside the lock
                // would serialize ALL concurrent stream starts. Resolving first allows parallel logins.
                bool isCachedSession = _sessionManager.GetSessionHandle(deviceId) > 0;
                int loginHandle = await _sessionManager.EnsureSessionAsync(deviceId);

                if (loginHandle <= 0)
                {
                    _logger.LogError($"[LIVE-STREAM] ❌ ACCESS DENIED for {streamKey}: No valid SDK session found for device.");
                    sharedStream.Sockets.TryRemove(sessionId, out _);
                    if (sharedStream.Sockets.IsEmpty) _ = CheckAndCleanupAsync(streamKey);
                    // Use PolicyViolation so the gateway relay knows this is a permanent auth/connectivity failure
                    // and stops retrying. InternalServerError is used for transient failures only.
                    await webSocket.CloseAsync(WebSocketCloseStatus.PolicyViolation, "DEVICE_UNREACHABLE", CancellationToken.None);
                    return;
                }

                var device = _deviceManager.GetById(deviceId);
                bool isCloud = IsCloudDeployment();
                // A device is treated as P2P/NAT if:
                // 1. Explicitly marked as p2p, OR
                // 2. Has no IP address (cloud-only) or starts with a colon (e.g. :6036), OR
                // 3. Has a CloudId (serial) AND we are deployed in the cloud, OR
                // 4. Has a CloudId (serial) AND last login was via NAT (LAN→P2P fallback occurred)
                bool isP2P = device != null && (
                    device.ConnectionMode?.ToLower() == "p2p" ||
                    ((string.IsNullOrEmpty(device.IpAddress) || device.IpAddress.StartsWith(":")) && !string.IsNullOrEmpty(device.CloudId)) ||
                    (isCloud && !string.IsNullOrEmpty(device.CloudId)) ||
                    (!string.IsNullOrEmpty(device.CloudId) && (device.LastLoginMode?.Contains("NAT") == true || device.NatStatus == "Connected")));
                
                // Rule 10.4: Map UI channel to SDK channel
                int sdkChannel = channelId;
                bool isIpc = device != null && 
                             !string.IsNullOrEmpty(device.Type) && 
                             (device.Type.Contains("camera", StringComparison.OrdinalIgnoreCase) || 
                              device.Type.Contains("ipc", StringComparison.OrdinalIgnoreCase));
                if (isIpc)
                {
                    int camIdx = (channelId <= 0) ? 1 : channelId;
                    sdkChannel = (camIdx * 100) + (streamTypeInt == 0 ? 1 : 2);
                    _logger.LogInformation($"[LIVE-STREAM] IP Camera detected. Remapping {channelId} -> {sdkChannel}");
                }

                long streamHandle = 0;
                // We wrap the stream start in a loop of up to 2 attempts (first using default protocol, then fallback).
                // Default is isP2P ? 2 : 0. Fallback is the opposite.
                int attemptProto = isP2P ? 2 : 0;
                bool streamSucceeded = false;
                
                for (int attempt = 1; attempt <= 2; attempt++)
                {
                    var clientInfo = new NET_SDK_CLIENTINFO
                    {
                        lChannel = sdkChannel,
                        streamType = streamTypeInt,
                        hPlayWnd = IntPtr.Zero,
                        bNoDecode = 1, // Headless environment: DO NOT decode locally. This avoids decoder thread deadlocks on AWS Fargate.
                        lProtocolType = attemptProto
                    };

                    _logger.LogInformation($"[LIVE-STREAM] Starting SDK Play (Attempt {attempt}): Handle={loginHandle} Ch={sdkChannel} Proto={clientInfo.lProtocolType} bNoDecode={clientInfo.bNoDecode} isP2P={isP2P}");

                    // For P2P/NAT devices, allow the tunnel to stabilize before calling RealPlay
                    if (isP2P && !isCachedSession && attempt == 1)
                    {
                        _logger.LogInformation($"[LIVE-STREAM] Fresh P2P login — waiting 2500ms for NAT tunnel to stabilize before RealPlay...");
                        await Task.Delay(2500);
                    }

                    var streamLock = GetStreamLock(streamKey);
                    var deviceStreamLock = GetDeviceStreamLock(deviceId);
                    TimeSpan p2pDeviceLockTimeout = isP2P ? TimeSpan.FromSeconds(60) : TimeSpan.FromSeconds(5);
                    int p2pRetryCount = isP2P ? 3 : 0;
                    int p2pRetryDelayMs = isP2P ? 2000 : 200;
                    int p2pStartSettleMs = isP2P ? 600 : 0;

                    await streamLock.WaitAsync();
                    try
                    {
                        uint sdkErr = 0;
                        // Serialize stream play requests per device to avoid concurrent handshake collisions on NAT/P2P devices.
                        _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} waiting for deviceStreamLock for {streamKey}");
                        if (await deviceStreamLock.WaitAsync(p2pDeviceLockTimeout))
                        {
                            _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} acquired deviceStreamLock for {streamKey}");
                            try
                            {
                                int livePlayTimeout = isP2P ? 30000 : 15000;
                                streamHandle = await LivePlayWithTimeoutAsync(loginHandle, clientInfo, _liveDataCallback, livePlayTimeout);
                                if (streamHandle <= 0)
                                {
                                    sdkErr = DevSdkHelper.NET_SDK_GetLastError();
                                }
                                else if (p2pStartSettleMs > 0)
                                {
                                    await Task.Delay(p2pStartSettleMs);
                                }
                            }
                            finally
                            {
                                deviceStreamLock.Release();
                                _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} released deviceStreamLock for {streamKey}");
                            }
                        }
                        else
                        {
                            _logger.LogWarning($"[LIVE-STREAM] Timeout waiting for deviceStreamLock for {streamKey}");
                            sdkErr = 9; // treat as channel busy / timeout
                        }

                        if (streamHandle <= 0)
                        {
                            _logger.LogError($"[LIVE-STREAM] ❌ SDK_LivePlay FAILED on Attempt {attempt}. Error={sdkErr} (0x{sdkErr:X})");
                            
                            // P2P/NAT devices often reject back-to-back LivePlay calls while the relay tunnel is still settling.
                            if (isP2P && sdkErr == 9)
                            {
                                for (int retry = 0; retry < p2pRetryCount && streamHandle <= 0; retry++)
                                {
                                    _logger.LogWarning($"[LIVE-STREAM] P2P Error 9 (channel busy). Retry {retry + 1}/{p2pRetryCount} after {p2pRetryDelayMs}ms delay...");
                                    await Task.Delay(p2pRetryDelayMs);

                                    _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} waiting for deviceStreamLock in retry for {streamKey}");
                                    if (await deviceStreamLock.WaitAsync(p2pDeviceLockTimeout))
                                    {
                                        _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} acquired deviceStreamLock in retry for {streamKey}");
                                        try
                                        {
                                            // On last retry, try protocol 2 fallback
                                            if (retry == p2pRetryCount - 1 && clientInfo.lProtocolType == 0)
                                            {
                                                clientInfo.lProtocolType = 2;
                                                clientInfo.bNoDecode = 1;
                                                _logger.LogWarning($"[LIVE-STREAM] Trying Protocol 2 (Relay) fallback...");
                                            }
                                            streamHandle = await LivePlayWithTimeoutAsync(loginHandle, clientInfo, _liveDataCallback);
                                            if (streamHandle <= 0)
                                            {
                                                sdkErr = DevSdkHelper.NET_SDK_GetLastError();
                                                _logger.LogWarning($"[LIVE-STREAM] Retry {retry+1} also failed. Error={sdkErr}");
                                            }
                                            else if (p2pStartSettleMs > 0)
                                            {
                                                await Task.Delay(p2pStartSettleMs);
                                            }
                                        }
                                        finally
                                        {
                                            deviceStreamLock.Release();
                                            _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} released deviceStreamLock in retry for {streamKey}");
                                        }
                                    }
                                    else
                                    {
                                        _logger.LogWarning($"[LIVE-STREAM] Timeout waiting for deviceStreamLock in retry for {streamKey}");
                                    }
                                }
                            }
                            else if (isP2P)
                            {
                                // Fallback to Protocol 2 (Relay) if direct/TCP fails
                                _logger.LogWarning($"[LIVE-STREAM] Retrying P2P stream with Protocol 2 (Relay) fallback...");
                                clientInfo.lProtocolType = 2;
                                clientInfo.bNoDecode = 1;

                                _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} waiting for deviceStreamLock in fallback for {streamKey}");
                                if (await deviceStreamLock.WaitAsync(p2pDeviceLockTimeout))
                                {
                                    _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} acquired deviceStreamLock in fallback for {streamKey}");
                                    try
                                    {
                                        streamHandle = await LivePlayWithTimeoutAsync(loginHandle, clientInfo, _liveDataCallback);
                                        if (streamHandle <= 0)
                                        {
                                            sdkErr = DevSdkHelper.NET_SDK_GetLastError();
                                        }
                                        else if (p2pStartSettleMs > 0)
                                        {
                                            await Task.Delay(p2pStartSettleMs);
                                        }
                                    }
                                    finally
                                    {
                                        deviceStreamLock.Release();
                                        _logger.LogInformation($"[LIVE-STREAM] Thread {Thread.CurrentThread.ManagedThreadId} released deviceStreamLock in fallback for {streamKey}");
                                    }
                                }
                            }
                        }

                        if (streamHandle <= 0 && isCachedSession)
                        {
                            _logger.LogWarning($"[LIVE-STREAM] Play failed with error {sdkErr} using cached session. Invalidating cache and retrying fresh login...");
                            await _sessionManager.LogoutAsync(deviceId);
                            loginHandle = await _sessionManager.EnsureSessionAsync(deviceId, forceFresh: true);
                            isCachedSession = false;

                            if (loginHandle > 0)
                            {
                                _logger.LogInformation($"[LIVE-STREAM] Retrying SDK Play with fresh login handle={loginHandle}...");
                                if (await deviceStreamLock.WaitAsync(p2pDeviceLockTimeout))
                                {
                                    try
                                    {
                                        streamHandle = await LivePlayWithTimeoutAsync(loginHandle, clientInfo, _liveDataCallback);
                                        if (streamHandle <= 0)
                                        {
                                            sdkErr = DevSdkHelper.NET_SDK_GetLastError();
                                            _logger.LogError($"[LIVE-STREAM] ❌ SDK_LivePlay Retry also FAILED. Error={sdkErr}");
                                        }
                                    }
                                    finally
                                    {
                                        deviceStreamLock.Release();
                                    }
                                }
                            }
                        }

                        // Additional stabilization delay after a successful start.
                        if (streamHandle > 0 && isP2P)
                        {
                            await Task.Delay(1000);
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
                    finally { streamLock.Release(); }

                    // Verify if frames are actually arriving for this stream handle
                    if (streamHandle > 0)
                    {
                        if (isP2P)
                        {
                            _logger.LogInformation($"[LIVE-STREAM] Stream started. Waiting 3500ms to verify frame arrival for Handle={streamHandle}...");
                            await Task.Delay(3500);

                            _frameCounters.TryGetValue(streamHandle, out int frameCount);
                            if (frameCount < 2)
                            {
                                _logger.LogWarning($"[LIVE-STREAM] ⚠️ Zero frames received (count={frameCount}) after 3500ms using Protocol {attemptProto}. Stopping stream and switching protocol...");

                                await streamLock.WaitAsync();
                                try
                                {
                                    DevSdkHelper.NET_SDK_StopLivePlay(streamHandle);
                                    _handleToStreamKey.TryRemove(streamHandle, out _);
                                    _frameCounters.TryRemove(streamHandle, out _);
                                    _isH265Map.TryRemove(streamHandle, out _);
                                }
                                finally
                                {
                                    streamLock.Release();
                                }

                                streamHandle = 0;
                                sharedStream.Handle = 0;

                                // Switch protocol and try next attempt
                                attemptProto = (attemptProto == 0) ? 2 : 0;
                                continue;
                            }
                        }

                        streamSucceeded = true;
                        break; // Succeeded! Break the attempts loop
                    }

                    // Toggle protocol for next attempt if first attempt failed to start
                    attemptProto = (attemptProto == 0) ? 2 : 0;
                }

                if (!streamSucceeded || streamHandle <= 0)
                {
                    _logger.LogError($"[LIVE-STREAM] ❌ CRITICAL: Failed to start SDK stream for {streamKey} after both protocol attempts.");
                    sharedStream.Sockets.TryRemove(sessionId, out _);
                    if (sharedStream.Sockets.IsEmpty) _ = CheckAndCleanupAsync(streamKey);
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

        private bool IsCloudDeployment()
        {
            return Environment.GetEnvironmentVariable("AWS_EXECUTION_ENV") != null || 
                   Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI") != null ||
                   Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI_V4") != null;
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
                    var cleanupLock = GetStreamLock(streamKey);
                    await cleanupLock.WaitAsync();
                    try {
                        DevSdkHelper.NET_SDK_StopLivePlay(stream.Handle);
                        _handleToStreamKey.TryRemove(stream.Handle, out _);
                        _logger.LogInformation($"[CLEANUP] SDK stream stopped: {streamKey}");
                    } finally { cleanupLock.Release(); }
                }
                _frameCounters.TryRemove(stream.Handle, out _);
                _isH265Map.TryRemove(stream.Handle, out _);
                stream.Dispose();
            }
        }

        // ─────────────────────────────────────────────────────────
        // SDK Callback → decode → JPEG → WebSocket broadcast
        // ─────────────────────────────────────────────────────────
        private void LiveDataCallback(long lLiveHandle, NET_SDK_FRAME_INFO fi, IntPtr pBuffer, IntPtr pUser)
        {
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

            // Pure format/parameter frame handling (Type=5 / Video Format)
            // For HEVC streams the SDK sends a dedicated "format" packet (type=5) containing
            // the raw VPS/SPS/PPS NAL units in Annex B format before the first IDR frame.
            // We cache these so FfmpegEncoder can prepend them to the first IDR keyframe,
            // solving the "VPS/SPS 0 does not exist" error that causes FFmpeg to exit early.
            if (fi.frameType == 5 || (fi.length <= 60 && fi.length > 5))
            {
                string rawString = Encoding.ASCII.GetString(raw, 0, Math.Min(raw.Length, 128));
                string rawStringUpper = rawString.ToUpperInvariant();
                bool fmtH265 = rawStringUpper.Contains("HEVC") || rawStringUpper.Contains("H265") || rawStringUpper.Contains("265");
                bool fmtH264 = rawStringUpper.Contains("H264") || rawStringUpper.Contains("264");
                
                if (fmtH265)
                {
                    _isH265Map[lLiveHandle] = true;
                    _logger.LogInformation($"[CODEC_DETECT] Cached H.265 for Handle={lLiveHandle} from format frame: '{rawString.Trim()}'");
                }
                else if (fmtH264)
                {
                    _isH265Map[lLiveHandle] = false;
                    _logger.LogInformation($"[CODEC_DETECT] Cached H.264 for Handle={lLiveHandle} from format frame: '{rawString.Trim()}'");
                }

                // Extract Annex B NAL units from the format frame and cache them as parameter sets.
                // The format frame from TVT SDK often contains the actual VPS/SPS/PPS bytes after
                // a text header. We search for the first Annex B start code (00 00 01 or 00 00 00 01).
                var paramNalus = ExtractAnnexBPayload(raw);
                if (paramNalus != null && paramNalus.Length >= 4)
                {
                    target.StoreParameterSets(paramNalus);
                    _logger.LogInformation($"[PARAM_SETS] Stored {paramNalus.Length}B parameter NALUs for Handle={lLiveHandle}");
                }
            }

            if (!isVideo) 
            {
                if (cnt <= 20) _logger.LogInformation($"[SKIP] Non-video/audio type={fi.frameType}");
                return;
            }

            // Extract Annex B bytes for FFmpeg JPEG fallback.
            // For native raw passthrough, keep the original raw packet (containing the TVT header)
            // because the client-side VADecoder.dll expects the TVT proprietary packet structure.
            byte[] annexBPayload = ExtractAnnexBPayload(raw);
            byte[] payload = target.IsRawPassthroughPreferred ? raw : ((annexBPayload != null && annexBPayload.Length > 0) ? annexBPayload : raw);

            // ── Detect codec (H.264 vs H.265) ──
            bool isH265 = false;
            bool detected = false;
            if (_isH265Map.TryGetValue(lLiveHandle, out bool cachedIsH265))
            {
                isH265 = cachedIsH265;
                detected = true;
            }
            else
            {
                // Search for codec identifier strings in the TVT header region
                string rawString = Encoding.ASCII.GetString(raw, 0, Math.Min(raw.Length, 128));
                isH265 = rawString.Contains("HEVC") || rawString.Contains("H265");
                if (isH265)
                {
                    detected = true;
                }
                else if (rawString.Contains("H264"))
                {
                    isH265 = false;
                    detected = true;
                }

                // If still not detected, scan payload for Annex B NAL unit type
                if (!detected)
                {
                    // Find first start code in the payload
                    int limit = Math.Min(payload.Length - 4, 2048);
                    for (int i = 0; i < limit; i++)
                    {
                        if (payload[i] == 0 && payload[i + 1] == 0)
                        {
                            int scLen = -1;
                            if (payload[i + 2] == 1) scLen = i + 3;
                            else if (payload[i + 2] == 0 && payload[i + 3] == 1) scLen = i + 4;
                            if (scLen >= 0 && scLen < payload.Length - 1)
                            {
                                byte b1 = payload[scLen];
                                byte b2 = payload[scLen + 1];

                                // Robust H.265 heuristic detection
                                if (b2 == 0x01 && (b1 & 0x01) == 0 && b1 <= 0x50)
                                {
                                    isH265 = true;
                                    detected = true;
                                    break;
                                }

                                int naluHevc = (b1 >> 1) & 0x3F;
                                int naluAvc  = b1 & 0x1F;
                                if ((naluHevc >= 32 && naluHevc <= 34) || naluHevc == 19)
                                {
                                    isH265 = true; detected = true;
                                    break;
                                }
                                else if (naluAvc == 7 || naluAvc == 8 || naluAvc == 5 || naluAvc == 1)
                                {
                                    isH265 = false; detected = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            // Always forward; drop only if we truly cannot detect codec after exhaustive search
            if (!detected)
            {
                // Last resort: treat anything from a known video frame type as H.264
                if (fi.frameType == 1 || fi.frameType == 2 || fi.frameType == 3 || fi.frameType == 5)
                    detected = true;
            }

            if (!detected) return;
            _isH265Map[lLiveHandle] = isH265;

            if (!target.IsRawPassthroughPreferred)
            {
                try
                {
                    target.Width = fi.width > 0 ? (int)fi.width : target.Width;
                    target.Height = fi.height > 0 ? (int)fi.height : target.Height;
                    if (annexBPayload != null && annexBPayload.Length > 0)
                    {
                        target.EnableJpegFallback(isH265);
                        target.WriteFallbackFrame(annexBPayload);
                    }
                }
                catch (Exception ex)
                {
                    if (cnt % 500 == 0)
                        _logger.LogError($"[LIVE-STREAM] JPEG fallback transcode error: {ex.Message}");
                }
                return;
            }

            // Pure Raw Passthrough (H.264 and H.265) — send directly to WebSocket, no FFmpeg.
            try
            {
                // Cache valid dimensions from SDK callback so subsequent frames with fi.width=0 use the right size.
                if (fi.width > 0) target.Width = (int)fi.width;
                if (fi.height > 0) target.Height = (int)fi.height;

                int w = target.Width > 0 ? target.Width : 640;
                int h = target.Height > 0 ? target.Height : 360;
                byte packetType = isH265 ? (byte)4 : (byte)1;

                // Prepend parameter sets (VPS/SPS/PPS) to keyframes so the client decoder can initialize (JPEG fallback only).
                // For native raw passthrough, do not prepend, as prepending would shift the TVT header and break alignment.
                if (!target.IsRawPassthroughPreferred && fi.keyFrame == 1 && target.CachedParamSets != null && target.CachedParamSets.Length > 0)
                {
                    byte[] temp = new byte[target.CachedParamSets.Length + payload.Length];
                    Buffer.BlockCopy(target.CachedParamSets, 0, temp, 0, target.CachedParamSets.Length);
                    Buffer.BlockCopy(payload, 0, temp, target.CachedParamSets.Length, payload.Length);
                    payload = temp;
                }

                target.Broadcast(new ArraySegment<byte>(BuildVideoPacket(packetType, w, h, payload)));
            }
            catch (Exception ex)
            {
                if (cnt % 500 == 0)
                    _logger.LogError($"[LIVE-STREAM] Passthrough error on handle {lLiveHandle}: {ex.Message}");
            }
        }

        public static byte[] BuildPacket(byte type, byte[] data)
        {
            byte[] pkt = new byte[5 + data.Length];
            pkt[0] = type;
            Buffer.BlockCopy(BitConverter.GetBytes(data.Length), 0, pkt, 1, 4);
            Buffer.BlockCopy(data, 0, pkt, 5, data.Length);
            return pkt;
        }

        public static byte[] BuildVideoPacket(byte type, int w, int h, byte[] data)
        {
            byte[] pkt = new byte[9 + data.Length];
            pkt[0] = type;
            Buffer.BlockCopy(BitConverter.GetBytes(data.Length), 0, pkt, 1, 4);
            Buffer.BlockCopy(BitConverter.GetBytes((ushort)w), 0, pkt, 5, 2);
            Buffer.BlockCopy(BitConverter.GetBytes((ushort)h), 0, pkt, 7, 2);
            Buffer.BlockCopy(data, 0, pkt, 9, data.Length);
            return pkt;
        }

        private static byte[] ExtractAnnexBPayload(byte[] raw)
        {
            if (raw == null || raw.Length < 4) return Array.Empty<byte>();

            // If it starts directly with Annex B start code, there is no TVT header to strip.
            if ((raw[0] == 0 && raw[1] == 0 && raw[2] == 1) ||
                (raw[0] == 0 && raw[1] == 0 && raw[2] == 0 && raw[3] == 1))
            {
                return raw;
            }

            int limit = Math.Min(raw.Length - 4, 4096);
            for (int i = 1; i < limit; i++)
            {
                if (raw[i] != 0 || raw[i + 1] != 0) continue;

                bool isShort = raw[i + 2] == 1;
                bool isLong = raw[i + 2] == 0 && raw[i + 3] == 1;
                if (!isShort && !isLong) continue;

                byte[] payload = new byte[raw.Length - i];
                Buffer.BlockCopy(raw, i, payload, 0, payload.Length);
                return payload;
            }

            return Array.Empty<byte>();
        }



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

            // Validate device connection before streaming
            var deviceObj = _deviceManager.GetById(deviceId) ?? _deviceManager.GetAll().FirstOrDefault(d => d.IpAddress == deviceId);
            if (deviceObj != null && deviceObj.ChannelsList != null && deviceObj.ChannelsList.Count > 0)
            {
                var ch = deviceObj.ChannelsList.FirstOrDefault(c => 
                    c.ChannelId == channelId || 
                    c.ChannelIndex == channelId);

                // For standalone cameras, enforce online check. For NVR channels, allow stream connection attempt.
                if (ch != null && (deviceObj.Type?.ToLower() == "camera" || deviceObj.Type?.ToLower() == "ipc"))
                {
                    if (!ch.IsOnline && !ch.Online)
                    {
                        _logger.LogWarning($"[LiveStream] Standalone IPC Channel {channelId} is OFFLINE.");
                        _windowService.DestroyWindow(tileId);
                        return;
                    }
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
                    // NVR / DVR channels use 0-based index directly in TVT SDK (0 = Ch 1, 1 = Ch 2, etc.)
                    if (logicalChannel < 0) logicalChannel = 0;
                }


                // Detect NAT/P2P status for remote streaming protocol
                var devObj = _deviceManager.GetById(deviceId);
                bool isCloud = IsCloudDeployment();
                bool isRemoteP2P = devObj != null && (
                    devObj.ConnectionMode?.ToLower() == "p2p" ||
                    ((string.IsNullOrEmpty(devObj.IpAddress) || devObj.IpAddress.StartsWith(":")) && !string.IsNullOrEmpty(devObj.CloudId)) ||
                    devObj.NatStatus == "Connected" || 
                    (devObj.LastLoginMode?.Contains("WAN") ?? false) ||
                    (isCloud && !string.IsNullOrEmpty(devObj.CloudId)) ||
                    (devObj.LastLoginMode?.Contains("NAT") ?? false));
                if (isRemoteP2P)
                {
                    _logger.LogInformation($"[LiveStream] 🌐 Remote P2P mode detected for {deviceId} (Native). Setting protocol to NAT-Relay.");
                }

                var clientInfo = new NET_SDK_CLIENTINFO
                {
                    lChannel = logicalChannel, 
                    streamType = streamType,
                    hPlayWnd = hwnd,
                    bNoDecode = hwnd == IntPtr.Zero ? 1 : 0,
                    // Default to 2 (NAT-Relay) for remote P2P, otherwise 0 (TCP) for local auto negotiation.
                    lProtocolType = isRemoteP2P ? 2 : 0
                };

                var nativeLock = GetStreamLock($"{deviceId}_{logicalChannel}_{streamType}");
                await nativeLock.WaitAsync();
                try
                {
                    _logger.LogInformation($"[LiveStream] StartNative for {deviceId} Ch={logicalChannel} Type={streamType}");
                    handle = (int)await LivePlayWithTimeoutAsync(lUserID, clientInfo, null);
                    sdkErr = (int)DevSdkHelper.NET_SDK_GetLastError();

                    if (handle <= 0 && isRemoteP2P)
                    {
                        _logger.LogWarning($"[LiveStream] Native LivePlay TCP failed (Err={sdkErr}). Trying Protocol 2 (Relay) fallback...");
                        clientInfo.lProtocolType = 2;
                        handle = (int)await LivePlayWithTimeoutAsync(lUserID, clientInfo, null);
                        sdkErr = (int)DevSdkHelper.NET_SDK_GetLastError();
                    }

                    if (handle <= 0)
                    {
                        _logger.LogWarning($"[LiveStream] Native LivePlay failed (Err={sdkErr}) for {deviceId} Ch={logicalChannel}. NO FALLBACK.");
                    }
                    await Task.Delay(50);
                }
                finally { nativeLock.Release(); }

                if (handle <= 0)
                {
                    _logger.LogWarning($"[LiveStream] SDK Error {sdkErr} for {deviceId}. Forcing fresh login retry...");
                    var retryRes = await ResolveUserIdExAsync("", deviceId, forceFresh: true);
                    if (retryRes.UserId >= 0)
                    {
                         lUserID = retryRes.UserId;
                         _tileSessionIds[tileId] = retryRes.SessionId;
                         
                         var retryLock = GetStreamLock($"{deviceId}_{logicalChannel}_{streamType}");
                         await retryLock.WaitAsync();
                         try
                         {
                             clientInfo.lChannel = logicalChannel;
                             handle = (int)await LivePlayWithTimeoutAsync(lUserID, clientInfo, null);
                             // Fallback removed
                             sdkErr = (int)DevSdkHelper.NET_SDK_GetLastError();
                             await Task.Delay(50);
                         }
                         finally { retryLock.Release(); }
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
                    try
                    {
                        if (volume > 0)
                        {
                            bool closeOk = DevSdkHelper.NET_SDK_CloseSound();
                            System.Threading.Thread.Sleep(30);
                            bool openOk = DevSdkHelper.NET_SDK_OpenSound(handle);
                            bool volOk = DevSdkHelper.NET_SDK_Volume(handle, 0xFFFF);
                            _logger.LogInformation($"[LiveStream] Unmuted audio for Tile={tileId} Handle={handle}: CloseSound={closeOk}, OpenSound={openOk}, Volume={volOk}");
                        }
                        else
                        {
                            bool volOk = DevSdkHelper.NET_SDK_Volume(handle, 0);
                            bool closeOk = DevSdkHelper.NET_SDK_CloseSound();
                            _logger.LogInformation($"[LiveStream] Muted audio for Tile={tileId} Handle={handle}: Volume={volOk}, CloseSound={closeOk}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"[LiveStream] Failed to set audio volume for Tile={tileId}");
                    }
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

        private class LivePlayWrapper
        {
            public int LoginHandle;
            public NET_SDK_CLIENTINFO ClientInfo;
            public LIVE_DATA_CALLBACK? Callback;
            public long StreamHandle;

            public void Run()
            {
                StreamHandle = DevSdkHelper.NET_SDK_LivePlay(LoginHandle, ref ClientInfo, Callback, IntPtr.Zero);
            }
        }

        private async Task<long> LivePlayWithTimeoutAsync(int loginHandle, NET_SDK_CLIENTINFO clientInfo, LIVE_DATA_CALLBACK? callback, int timeoutMs = 15000)
        {
            // Use a dedicated STA thread so the native SDK callback pump works correctly
            // for both LAN and NAT/P2P devices. Task.Run uses MTA thread-pool threads which
            // can cause the SDK's internal Windows message routing for P2P callbacks to silently
            // drop frames (callback registered but never fired).
            var tcs = new TaskCompletionSource<long>(TaskCreationOptions.RunContinuationsAsynchronously);

            var thread = new Thread(() =>
            {
                try
                {
                    long handle = DevSdkHelper.NET_SDK_LivePlay(loginHandle, ref clientInfo, callback, IntPtr.Zero);
                    tcs.TrySetResult(handle);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"[LIVE-STREAM] Exception in LivePlay STA thread: {ex.Message}");
                    tcs.TrySetResult(-1);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();

            // Wait with timeout; if the native call hangs, abandon and return -1
            if (await Task.WhenAny(tcs.Task, Task.Delay(timeoutMs)) == tcs.Task)
            {
                return await tcs.Task;
            }

            _logger.LogWarning($"[LIVE-STREAM] Native LivePlay STA thread hung (Ch={clientInfo.lChannel}). Abandoning.");
            return -1;
        }
    }


}
