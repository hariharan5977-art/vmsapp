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
    private readonly string _bridgeWsBase;

    public PlaybackRelay(TvtBridgeClient bridge, RelaySessionStore store, ILogger<PlaybackRelay> logger, IConfiguration config)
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
        relay.BridgeSessionId = startResult.SessionId;
        _logger.LogInformation("[PlaybackRelay] Session {sid} created (Bridge session={bsid}) for device={did} ch={ch}", relay.SessionId, relay.BridgeSessionId, deviceId, channelId);

        _ = Task.Run(() => RunRelayLoopAsync(relay, startResult.SessionId ?? relay.SessionId, startTime, endTime), relay.Cts.Token);

        return relay.SessionId;
    }

    private async Task RunRelayLoopAsync(RelaySession relay, string bridgeSessionId, DateTime startTime, DateTime endTime)
    {
        // Build TvtBridge WebSocket URL using configured base (supports cloud service discovery)
        var wsUri = new Uri(
            $"{_bridgeWsBase}/api/playback/ws?sessionId={Uri.EscapeDataString(relay.DeviceId)}" +
            $"&channelId={relay.ChannelId}&streamType=0" +
            $"&start={Uri.EscapeDataString(startTime.ToString("o"))}" +
            $"&end={Uri.EscapeDataString(endTime.ToString("o"))}" +
            $"&playSessionId={Uri.EscapeDataString(bridgeSessionId)}");
        _logger.LogInformation("[PlaybackRelay] Connecting to bridge WS: {uri}", wsUri);
        using var ws = new ClientWebSocket();
        ws.Options.SetRequestHeader("X-Internal-Relay", "1");

        try
        {
            await ws.ConnectAsync(wsUri, relay.Cts.Token);
            _logger.LogInformation("[PlaybackRelay] WS connected session={sid}", relay.SessionId);

            // Use MemoryStream accumulator to handle fragmented WS messages correctly
            var buf = new byte[64 * 1024]; // 64KB chunk reads
            using var msgStream = new MemoryStream(512 * 1024); // 512KB frame buffer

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

                if (result.MessageType == WebSocketMessageType.Close) break;
                if (msgStream.Length == 0) continue;

                relay.FirstFrameReceivedAt ??= DateTime.UtcNow;
                relay.AddBytesTransferred(msgStream.Length);
                relay.BridgeState = "Connected";
                relay.Touch();

                var remoteWs = relay.RemoteWebSocket;
                if (remoteWs?.State == WebSocketState.Open)
                {
                    if (relay.TryStartSend())
                    {
                        try
                        {
                            var frameData = msgStream.GetBuffer();
                            var frameLen  = (int)msgStream.Length;
                            await remoteWs.SendAsync(
                                new ArraySegment<byte>(frameData, 0, frameLen),
                                WebSocketMessageType.Binary, true, relay.Cts.Token);
                        }
                        catch { /* Remote disconnected */ }
                        finally
                        {
                            relay.EndSend();
                        }
                    }
                }
                // TODO: WebRTC path same as LiveStreamRelay
            }
        }
        catch (OperationCanceledException) 
        { 
            relay.BridgeState = "Cancelled";
        }
        catch (Exception ex)
        {
            relay.BridgeState = $"Error: {ex.Message}";
            _logger.LogError("[PlaybackRelay] Error session={sid}: {err}", relay.SessionId, ex.Message);
        }
        finally
        {
            if (!string.IsNullOrEmpty(bridgeSessionId))
            {
                try
                {
                    _logger.LogInformation("[PlaybackRelay] Finally cleaning up bridgeSessionId={bsid}", bridgeSessionId);
                    await _bridge.PostAsync<object>($"/api/playback/stop/{bridgeSessionId}", new { }, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("[PlaybackRelay] Failed to clean up bridgeSessionId={bsid} in finally: {err}", bridgeSessionId, ex.Message);
                }
            }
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
            while (remoteWs.State == WebSocketState.Open && !relay.Cts.IsCancellationRequested)
            {
                var r = await remoteWs.ReceiveAsync(buf, ct);
                if (r.MessageType == WebSocketMessageType.Close) break;
            }
        }
        catch { }
        finally 
        { 
            keepAliveCts.Cancel();
            keepAliveCts.Dispose();
            relay.RemoteWebSocket = null; 
        }
    }

    public async Task StopAsync(string sessionId)
    {
        var relay = _store.Get(sessionId);
        if (relay != null && !string.IsNullOrEmpty(relay.BridgeSessionId))
        {
            try
            {
                _logger.LogInformation("[PlaybackRelay] Explicitly invoking TvtBridge stop endpoint for bridgeSessionId={bsid}", relay.BridgeSessionId);
                await _bridge.PostAsync<object>($"/api/playback/stop/{relay.BridgeSessionId}", new { }, CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("[PlaybackRelay] Failed to call TvtBridge stop endpoint for {bsid}: {err}", relay.BridgeSessionId, ex.Message);
            }
        }
        await _store.RemoveAsync(sessionId);
        _logger.LogInformation("[PlaybackRelay] Stopped session {sid} (cleaned up via WebSocket connection closure)", sessionId);
    }
}
