using System.Net.WebSockets;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Relay;

/// <summary>
/// Live stream relay: opens a WebSocket to TvtBridge (local),
/// reads JPEG/H.264 frames and forwards them to the remote client WebSocket.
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

    public LiveStreamRelay(TvtBridgeClient bridge, RelaySessionStore store, ILogger<LiveStreamRelay> logger)
    {
        _bridge = bridge;
        _store = store;
        _logger = logger;
    }

    /// <summary>
    /// Starts a live relay. Returns the sessionId the remote client should reference.
    /// </summary>
    public async Task<string> StartAsync(
        string userId, string deviceId, int channelId, int streamType, CancellationToken ct)
    {
        // 1. Ask TvtBridge to register/start the stream
        var startResult = await _bridge.PostAsync<BridgeStartResult>(
            "/api/stream/live/start",
            new { deviceId, channelId, streamType },
            ct);

        if (startResult == null)
            throw new InvalidOperationException("[LiveRelay] TvtBridge failed to start stream.");

        // 2. Create our relay session
        var relay = _store.Create(userId, deviceId, channelId, streamType, RelayType.Live);
        _logger.LogInformation("[LiveRelay] Session created: {sid} device={did} ch={ch}", relay.SessionId, deviceId, channelId);

        // 3. This relay loop fires-and-forgets; it runs until the session is disposed
        _ = Task.Run(() => RunRelayLoopAsync(relay, deviceId, channelId, streamType), relay.Cts.Token);

        return relay.SessionId;
    }

    private async Task RunRelayLoopAsync(RelaySession relay, string deviceId, int channelId, int streamType)
    {
        // The TvtBridge WebSocket URL for live frames
        var wsUri = new Uri(
            $"ws://localhost:5001/ws/live?deviceId={Uri.EscapeDataString(deviceId)}" +
            $"&channelId={channelId}&streamType={streamType}&sessionId={relay.SessionId}");

        using var ws = new ClientWebSocket();
        ws.Options.SetRequestHeader("X-Internal-Relay", "1");

        try
        {
            await ws.ConnectAsync(wsUri, relay.Cts.Token);
            _logger.LogInformation("[LiveRelay] WS connected to TvtBridge for session {sid}", relay.SessionId);

            var buf = new byte[512 * 1024]; // 512KB buffer

            while (ws.State == WebSocketState.Open && !relay.Cts.IsCancellationRequested)
            {
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buf), relay.Cts.Token);

                if (result.MessageType == WebSocketMessageType.Close) break;
                if (result.Count == 0) continue;

                relay.Touch();
                var frame = new ArraySegment<byte>(buf, 0, result.Count);

                // ── Forward to remote WebSocket (WS fallback path) ────────────
                var remoteWs = relay.RemoteWebSocket;
                if (remoteWs?.State == WebSocketState.Open)
                {
                    try
                    {
                        await remoteWs.SendAsync(frame, WebSocketMessageType.Binary, true, relay.Cts.Token);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("[LiveRelay] Remote WS send failed session={sid}: {err}", relay.SessionId, ex.Message);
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
            _logger.LogInformation("[LiveRelay] Relay cancelled for session {sid}", relay.SessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError("[LiveRelay] Relay error session={sid}: {err}", relay.SessionId, ex.Message);
        }
        finally
        {
            _logger.LogInformation("[LiveRelay] Relay loop ended: {sid}", relay.SessionId);
            // Clean up if session still exists
            _ = _store.RemoveAsync(relay.SessionId);
        }
    }

    /// <summary>
    /// Attaches a remote WebSocket to receive stream frames (WS fallback).
    /// Keeps the WS alive until the relay ends or the client disconnects.
    /// </summary>
    public async Task AttachRemoteWebSocketAsync(string sessionId, WebSocket remoteWs, CancellationToken ct)
    {
        var relay = _store.Get(sessionId);
        if (relay == null)
        {
            await remoteWs.CloseAsync(WebSocketCloseStatus.InvalidPayloadData, "Session not found", ct);
            return;
        }

        relay.RemoteWebSocket = remoteWs;
        _logger.LogInformation("[LiveRelay] Remote WS attached for session {sid}", sessionId);

        // Keep alive until disconnected or relay ends
        var buf = new byte[64];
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
            relay.RemoteWebSocket = null;
            _logger.LogInformation("[LiveRelay] Remote WS detached for session {sid}", sessionId);
        }
    }

    public async Task StopAsync(string sessionId)
    {
        await _store.RemoveAsync(sessionId);
        await _bridge.ProxyPostAsync(
            $"/api/stream/live/stop/{sessionId}",
            new StringContent(""), CancellationToken.None);
        _logger.LogInformation("[LiveRelay] Stopped session {sid}", sessionId);
    }
}

public record BridgeStartResult(bool Success, string? SessionId, string? Message);
