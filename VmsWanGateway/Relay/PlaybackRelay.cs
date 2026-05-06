using System.Net.WebSockets;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Relay;

/// <summary>
/// Playback relay: bridges TvtBridge playback WebSocket to remote client.
/// Follows the same pattern as LiveStreamRelay but carries playback frames.
/// Control commands (pause/seek/resume) are handled separately via REST proxy.
/// </summary>
public class PlaybackRelay
{
    private readonly TvtBridgeClient _bridge;
    private readonly RelaySessionStore _store;
    private readonly ILogger<PlaybackRelay> _logger;

    public PlaybackRelay(TvtBridgeClient bridge, RelaySessionStore store, ILogger<PlaybackRelay> logger)
    {
        _bridge = bridge;
        _store = store;
        _logger = logger;
    }

    public async Task<string> StartAsync(
        string userId, string deviceId, int channelId, DateTime startTime, DateTime endTime, int speed, CancellationToken ct)
    {
        var startResult = await _bridge.PostAsync<BridgeStartResult>(
            "/api/playback/start",
            new { deviceId, channelId, startTime, endTime, speed },
            ct);

        if (startResult == null)
            throw new InvalidOperationException("[PlaybackRelay] TvtBridge failed to start playback.");

        var relay = _store.Create(userId, deviceId, channelId, 0, RelayType.Playback);
        _logger.LogInformation("[PlaybackRelay] Session {sid} created for device={did} ch={ch}", relay.SessionId, deviceId, channelId);

        _ = Task.Run(() => RunRelayLoopAsync(relay, startResult.SessionId ?? relay.SessionId), relay.Cts.Token);

        return relay.SessionId;
    }

    private async Task RunRelayLoopAsync(RelaySession relay, string bridgeSessionId)
    {
        var wsUri = new Uri($"ws://localhost:5001/ws/playback/{Uri.EscapeDataString(bridgeSessionId)}");
        using var ws = new ClientWebSocket();

        try
        {
            await ws.ConnectAsync(wsUri, relay.Cts.Token);
            _logger.LogInformation("[PlaybackRelay] WS connected session={sid}", relay.SessionId);

            var buf = new byte[512 * 1024];
            while (ws.State == WebSocketState.Open && !relay.Cts.IsCancellationRequested)
            {
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buf), relay.Cts.Token);
                if (result.MessageType == WebSocketMessageType.Close) break;
                if (result.Count == 0) continue;

                relay.Touch();
                var frame = new ArraySegment<byte>(buf, 0, result.Count);

                var remoteWs = relay.RemoteWebSocket;
                if (remoteWs?.State == WebSocketState.Open)
                {
                    try { await remoteWs.SendAsync(frame, WebSocketMessageType.Binary, true, relay.Cts.Token); }
                    catch { /* Remote disconnected */ }
                }
                // TODO: WebRTC path same as LiveStreamRelay
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _logger.LogError("[PlaybackRelay] Error session={sid}: {err}", relay.SessionId, ex.Message);
        }
        finally
        {
            await _store.RemoveAsync(relay.SessionId);
        }
    }

    public async Task AttachRemoteWebSocketAsync(string sessionId, WebSocket remoteWs, CancellationToken ct)
    {
        var relay = _store.Get(sessionId);
        if (relay == null)
        {
            await remoteWs.CloseAsync(WebSocketCloseStatus.InvalidPayloadData, "Session not found", ct);
            return;
        }
        relay.RemoteWebSocket = remoteWs;
        var buf = new byte[64];
        try
        {
            while (remoteWs.State == WebSocketState.Open && !relay.Cts.IsCancellationRequested)
            {
                var r = await remoteWs.ReceiveAsync(buf, ct);
                if (r.MessageType == WebSocketMessageType.Close) break;
            }
        }
        catch { }
        finally { relay.RemoteWebSocket = null; }
    }

    public async Task StopAsync(string sessionId)
    {
        await _store.RemoveAsync(sessionId);
        await _bridge.ProxyPostAsync($"/api/playback/stop/{sessionId}", new StringContent(""), CancellationToken.None);
    }
}
