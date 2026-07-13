using System.Net.WebSockets;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Relay;

/// <summary>
/// Live stream relay: opens a WebSocket to TvtBridge (cloud service discovery),
/// reads JPEG/H.264 frames and forwards them to the remote client WebSocket.
///
/// Retry behaviour: if the TvtBridge WS closes unexpectedly the relay loop
/// reconnects automatically (up to MaxRetries times) so transient SDK startup
/// delays never break the client connection.
///
/// WebRTC extension point:
///   Replace the RemoteWebSocket forward in RunRelayLoopAsync with:
///   - SIPSorcery RTCPeerConnection.SendVideo(timestamp, frame)
///   - or any other WebRTC library's RTP send method
/// </summary>
public class LiveStreamRelay
{
    private readonly TvtBridgeClient _bridge;
    private readonly RelaySessionStore _store;
    private readonly ILogger<LiveStreamRelay> _logger;
    private readonly string _bridgeWsBase;

    // Maximum number of reconnect attempts to the bridge WS per session
    private const int MaxRetries = 10;
    // How long to wait between reconnect attempts (doubles each time, capped at 5s)
    private static readonly TimeSpan InitialRetryDelay = TimeSpan.FromMilliseconds(500);

    public LiveStreamRelay(TvtBridgeClient bridge, RelaySessionStore store, ILogger<LiveStreamRelay> logger, IConfiguration config)
    {
        _bridge = bridge;
        _store = store;
        _logger = logger;
        // Convert http(s)://host:port → ws(s)://host:port for WebSocket connections to TvtBridge
        var httpBase = config["TvtBridge:BaseUrl"] ?? "http://localhost:5001";
        _bridgeWsBase = httpBase
            .Replace("https://", "wss://", StringComparison.OrdinalIgnoreCase)
            .Replace("http://", "ws://", StringComparison.OrdinalIgnoreCase)
            .TrimEnd('/');
    }

    /// <summary>
    /// Starts a live relay. Returns the sessionId the remote client should reference.
    /// </summary>
    public Task<string> StartAsync(
        string userId, string deviceId, int channelId, int streamType, bool preferRaw, CancellationToken ct)
    {
        // ⚡ PERFORMANCE: We previously POSTed to /api/stream/live/start on the bridge here.
        // That was a redundant HTTP round-trip — the relay loop's WebSocket connection to
        // /api/live/ws already triggers EnsureSessionAsync + SDK stream start on the bridge.
        // By removing it we save ~100-500ms of RTT per stream start.

        // Create our relay session BEFORE starting the background task so the client
        // can immediately attach its WebSocket without a race condition.
        var relay = _store.Create(userId, deviceId, channelId, streamType, RelayType.Live);
        _logger.LogInformation("[LiveRelay] Session created: {sid} device={did} ch={ch}", relay.SessionId, deviceId, channelId);

        // Fire-and-forget relay loop; it runs until the session's CTS is cancelled
        _ = Task.Run(() => RunRelayLoopAsync(relay, deviceId, channelId, streamType, preferRaw));

        return Task.FromResult(relay.SessionId);
    }

    private async Task RunRelayLoopAsync(RelaySession relay, string deviceId, int channelId, int streamType, bool preferRaw)
    {
        // Build the canonical TvtBridge WebSocket URL.
        // The bridge's StreamingWebSocketMiddleware handles ONLY /api/live/ws — the legacy
        // /ws/live route no longer exists and returns 404, which breaks reconnect attempts.
        var bridgeWsUri = new Uri(
            $"{_bridgeWsBase}/api/live/ws?deviceId={Uri.EscapeDataString(deviceId)}" +
            $"&channelId={channelId}&streamType={streamType}&sessionId={relay.SessionId}&preferRaw={preferRaw.ToString().ToLower()}");

        var retryDelay = InitialRetryDelay;
        int attempt = 0;

        // Use MemoryStream accumulator to handle fragmented WS messages correctly
        var buf = new byte[64 * 1024]; // 64KB chunk reads
        using var msgStream = new MemoryStream(512 * 1024); // 512KB frame buffer

        // Keep reconnecting to the bridge WS until cancelled or max retries reached.
        // This ensures transient SDK startup delays or bridge reconnects don't kill the session.
        while (!relay.Cts.IsCancellationRequested && attempt <= MaxRetries)
        {
            attempt++;
            _logger.LogInformation("[LiveRelay] Connecting to bridge WS (attempt {a}/{max}): {uri}", attempt, MaxRetries, bridgeWsUri);

            using var ws = new ClientWebSocket();
            ws.Options.SetRequestHeader("X-Internal-Relay", "1");

            try
            {
                await ws.ConnectAsync(bridgeWsUri, relay.Cts.Token);
                _logger.LogInformation("[LiveRelay] WS connected to TvtBridge for session {sid}", relay.SessionId);

                // ✅ Reset retry counter on successful connection
                attempt = 0;
                retryDelay = InitialRetryDelay;
                relay.BridgeState = "Connected";
                relay.Touch();

                while (ws.State == WebSocketState.Open && !relay.Cts.IsCancellationRequested)
                {
                    msgStream.SetLength(0);
                    WebSocketReceiveResult result;

                    // Accumulate all fragments of one message
                    do
                    {
                        result = await ws.ReceiveAsync(new ArraySegment<byte>(buf), relay.Cts.Token);
                        if (result.MessageType == WebSocketMessageType.Close) break;
                        if (result.Count > 0)
                            msgStream.Write(buf, 0, result.Count);
                    }
                    while (!result.EndOfMessage && ws.State == WebSocketState.Open);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        // PolicyViolation = bridge sent DEVICE_UNREACHABLE — the device has no valid login
                        // path from the cloud (no serial, no public IP). Stop retrying permanently.
                        if (result.CloseStatus == WebSocketCloseStatus.PolicyViolation)
                        {
                            relay.BridgeState = "DeviceUnreachable";
                            _logger.LogError("[LiveRelay] Bridge reported DEVICE_UNREACHABLE for session {sid}. Stopping relay — device has no reachable login path.", relay.SessionId);
                            relay.Cts.Cancel(); // signal permanent failure
                            return;             // exit relay loop entirely
                        }
                        _logger.LogInformation("[LiveRelay] Bridge WS closed normally for session {sid}. Will reconnect.", relay.SessionId);
                        relay.BridgeState = "Disconnected (Normal Closure)";
                        break;
                    }
                    if (msgStream.Length == 0) continue;

                    relay.FirstFrameReceivedAt ??= DateTime.UtcNow;
                    relay.AddBytesTransferred(msgStream.Length);
                    relay.Touch();

                    // ── Forward complete frame to remote WebSocket ─────────────────
                    var remoteWs = relay.RemoteWebSocket;
                    if (remoteWs?.State == WebSocketState.Open)
                    {
                        if (relay.TryStartSend())
                        {
                            var frameLen = (int)msgStream.Length;
                            var frameData = msgStream.GetBuffer();
                            var copy = new byte[frameLen];
                            Buffer.BlockCopy(frameData, 0, copy, 0, frameLen);

                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    await remoteWs.SendAsync(
                                        new ArraySegment<byte>(copy),
                                        WebSocketMessageType.Binary, true, relay.Cts.Token);
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogWarning("[LiveRelay] Remote WS send failed session={sid}: {err}", relay.SessionId, ex.Message);
                                }
                                finally
                                {
                                    relay.EndSend();
                                }
                            });
                        }
                    }

                    // ── TODO: WebRTC path (replace stub with SIPSorcery) ──────────
                    // Detect frame type from first byte (TvtBridge packet header):
                    //   byte[0] == 1 → video (JPEG or H.264 NAL)
                    //   byte[0] == 2 → audio (G.711)
                    // if (buf[0] == 1 && peerConnection != null)
                    //     peerConnection.SendVideo(GetRtpTimestamp(), frame.Skip(5).ToArray());
                }
            }
            catch (OperationCanceledException)
            {
                relay.BridgeState = "Cancelled";
                _logger.LogInformation("[LiveRelay] Relay cancelled for session {sid}", relay.SessionId);
                break; // CTS cancelled — stop retrying
            }
            catch (Exception ex)
            {
                relay.BridgeState = $"Error: {ex.Message}";
                _logger.LogWarning("[LiveRelay] Bridge WS error session={sid} attempt={a}: {err}", relay.SessionId, attempt, ex.Message);
            }

            // Don't retry if explicitly cancelled
            if (relay.Cts.IsCancellationRequested) break;

            if (attempt <= MaxRetries)
            {
                _logger.LogInformation("[LiveRelay] Retrying bridge WS in {delay}ms (attempt {a}/{max}) for session {sid}",
                    retryDelay.TotalMilliseconds, attempt, MaxRetries, relay.SessionId);
                try { await Task.Delay(retryDelay, relay.Cts.Token); } catch (OperationCanceledException) { break; }
                // Exponential backoff: 500ms → 1s → 2s → 4s → 5s (capped)
                retryDelay = TimeSpan.FromMilliseconds(Math.Min(retryDelay.TotalMilliseconds * 2, 5000));
            }
        }

        _logger.LogInformation("[LiveRelay] Relay loop ended: {sid} (attempts={a})", relay.SessionId, attempt);

        try
        {
            await _bridge.ProxyPostAsync(
                $"/api/livestream/stopSession?sessionId={Uri.EscapeDataString(relay.SessionId)}",
                new StringContent(""),
                CancellationToken.None);
            _logger.LogInformation("[LiveRelay] Bridge session stop sent for {sid}", relay.SessionId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[LiveRelay] Failed to stop bridge session {sid}: {err}", relay.SessionId, ex.Message);
        }

        // Only clean up session after the relay loop fully ends (all retries exhausted or cancelled).
        // This prevents the race where the client WS attaches after the session was prematurely deleted.
        _ = _store.RemoveAsync(relay.SessionId);
    }

    /// <summary>
    /// Attaches a remote WebSocket to receive stream frames (WS fallback).
    /// Keeps the WS alive until the relay ends or the client disconnects.
    /// Waits up to 15 seconds for the session to be created if it isn't yet visible
    /// (handles the tiny race between POST /live/start and WS connect).
    /// </summary>
    public async Task AttachRemoteWebSocketAsync(string sessionId, WebSocket remoteWs, CancellationToken ct)
    {
        // Wait briefly for the session to appear (handles race between start and attach)
        RelaySession? relay = null;
        for (int i = 0; i < 30 && relay == null; i++)
        {
            relay = _store.Get(sessionId);
            if (relay == null)
            {
                try { await Task.Delay(500, ct); } catch { break; }
            }
        }

        if (relay == null)
        {
            _logger.LogWarning("[LiveRelay] Session not found after wait: {sid}", sessionId);
            await remoteWs.CloseAsync(WebSocketCloseStatus.InvalidPayloadData, "Session not found", ct);
            return;
        }

        relay.RemoteWebSocket = remoteWs;
        _logger.LogInformation("[LiveRelay] Remote WS attached for session {sid}", sessionId);

        // Keep alive until disconnected or relay ends
        var buf = new byte[64];
        var keepAliveData = new byte[] { 0 }; // 1-byte dummy heartbeat
        var keepAliveCts = CancellationTokenSource.CreateLinkedTokenSource(ct, relay.Cts.Token);
        
        _ = Task.Run(async () =>
        {
            while (remoteWs.State == WebSocketState.Open && !keepAliveCts.IsCancellationRequested)
            {
                try { await Task.Delay(5000, keepAliveCts.Token); } catch { break; }
                
                if (remoteWs.State == WebSocketState.Open && !keepAliveCts.IsCancellationRequested)
                {
                    if (relay.TryStartSend())
                    {
                        try
                        {
                            await remoteWs.SendAsync(new ArraySegment<byte>(keepAliveData), WebSocketMessageType.Binary, true, keepAliveCts.Token);
                        }
                        catch { /* Ignored */ }
                        finally
                        {
                            relay.EndSend();
                        }
                    }
                }
            }
        });

        try
        {
            while (remoteWs.State == WebSocketState.Open && !relay.Cts.IsCancellationRequested && !ct.IsCancellationRequested)
            {
                var r = await remoteWs.ReceiveAsync(buf, ct);
                if (r.MessageType == WebSocketMessageType.Close) break;
            }
        }
        catch { /* Client disconnected */ }
        finally
        {
            keepAliveCts.Cancel();
            keepAliveCts.Dispose();
            relay.RemoteWebSocket = null;
            _logger.LogInformation("[LiveRelay] Remote WS detached for session {sid}", sessionId);

            try
            {
                if (!relay.Cts.IsCancellationRequested)
                {
                    relay.Cts.Cancel();
                }
            }
            catch { }
        }
    }

    public async Task StopAsync(string sessionId)
    {
        await _store.RemoveAsync(sessionId);
        await _bridge.ProxyPostAsync(
            $"/api/livestream/stopSession?sessionId={Uri.EscapeDataString(sessionId)}",
            new StringContent(""), CancellationToken.None);
        _logger.LogInformation("[LiveRelay] Stopped session {sid}", sessionId);
    }
}

public record BridgeStartResult(bool Success, string? SessionId, string? Message);
