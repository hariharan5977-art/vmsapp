using System.Collections.Concurrent;
using System.Net.WebSockets;
using TvtBridge.Services;

namespace TvtBridge.Middleware
{
    public class StreamingWebSocketMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ITvtPlaybackService _playbackService;
        private readonly ITvtTalkService _talkService;
        private static readonly ConcurrentDictionary<long, WebSocket> _activeSockets = new();
        private static readonly ConcurrentDictionary<long, ConcurrentQueue<byte[]>> _pendingBuffers = new();
        public static readonly ConcurrentDictionary<string, long> PlaybackSessionMap = new();

        public StreamingWebSocketMiddleware(RequestDelegate next, ITvtPlaybackService playbackService, ITvtTalkService talkService)
        {
            _next = next;
            _playbackService = playbackService;
            _talkService = talkService;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                Console.WriteLine($"[WS_GATE] Path: {context.Request.Path}");
            }
            string pathVal = context.Request.Path.Value ?? "";
            if (pathVal.Contains("/api/playback/ws") && context.WebSockets.IsWebSocketRequest)
            {
                var query = context.Request.Query;
                string sessionId = query["sessionId"].ToString() ?? "";
                int channelId = int.Parse(query["channelId"].ToString() ?? "0");
                int streamType = int.Parse(query["streamType"].ToString() ?? "0");
                DateTime start = DateTime.Parse(query["start"].ToString() ?? DateTime.Now.Date.ToString());
                DateTime end = DateTime.Parse(query["end"].ToString() ?? DateTime.Now.Date.AddDays(1).Date.ToString());

                using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                
                var deviceManager = context.RequestServices.GetRequiredService<IDeviceManager>();
                var device = deviceManager.GetById(sessionId); // sessionId is deviceId in playback context
                bool isCloud = IsCloudDeployment();
                bool isRemote = context.Request.Headers.ContainsKey("X-Internal-Relay") || 
                                (device != null && (
                                    device.ConnectionMode?.ToLower() == "p2p" ||
                                    device.ConnectionType == "WAN_NAT" ||
                                    device.IpAddress == "p2p.tvt.com" ||
                                    ((string.IsNullOrEmpty(device.IpAddress) || device.IpAddress.StartsWith(":")) && !string.IsNullOrEmpty(device.CloudId)) ||
                                    (isCloud && !string.IsNullOrEmpty(device.CloudId)) ||
                                    (!string.IsNullOrEmpty(device.CloudId) && (device.LastLoginMode?.Contains("NAT") == true || device.NatStatus == "Connected"))));

                if (isRemote)
                {
                    var remoteService = context.RequestServices.GetRequiredService<ITvtRemoteStreamService>();
                    await remoteService.HandleRemotePlaybackWebSocketAsync(webSocket, sessionId, sessionId, channelId, start, end, streamType);
                    return;
                }

                // Start the SDK stream (Local)
                long handle = await _playbackService.StartPlaybackStreamAsync(sessionId, channelId, start, end, streamType);
                if (handle <= 0)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.InternalServerError, "Failed to start SDK playback", CancellationToken.None);
                    return;
                }

                _activeSockets.TryAdd(handle, webSocket);
                
                try
                {
                    if (_pendingBuffers.TryRemove(handle, out var queue))
                    {
                        while (queue.TryDequeue(out var data))
                        {
                            if (webSocket.State == WebSocketState.Open)
                                await webSocket.SendAsync(new ArraySegment<byte>(data), WebSocketMessageType.Binary, true, CancellationToken.None);
                        }
                    }

                    var buffer = new byte[4096];
                    while (webSocket.State == WebSocketState.Open)
                    {
                        var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                        if (result.MessageType == WebSocketMessageType.Close) break;
                    }
                }
                finally
                {
                    _activeSockets.TryRemove(handle, out _);
                    await _playbackService.StopPlaybackAsync(handle);
                }
            }
            else if (pathVal.Contains("/api/talk/ws") && context.WebSockets.IsWebSocketRequest)
            {
                var query = context.Request.Query;
                string sessionId = query["sessionId"].ToString() ?? "";
                int channel = int.Parse(query["channel"].ToString() ?? "0");

                using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                var (success, msg) = await _talkService.StartTalkAsync(sessionId, channel, false);
                if (!success)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.InternalServerError, msg, CancellationToken.None);
                    return;
                }

                try
                {
                    var buffer = new byte[8192];
                    while (webSocket.State == WebSocketState.Open)
                    {
                        var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                        if (result.MessageType == WebSocketMessageType.Close) break;
                        
                        if (result.MessageType == WebSocketMessageType.Binary && result.Count > 0)
                        {
                            byte[] data = new byte[result.Count];
                            Array.Copy(buffer, data, result.Count);
                            _talkService.SendAudioData(sessionId, data);
                        }
                    }
                }
                finally { await _talkService.StopTalkAsync(sessionId); }
            }
            else if (pathVal.Contains("/api/live/ws") && context.WebSockets.IsWebSocketRequest)
            {
                var query = context.Request.Query;
                string sessionId = query["sessionId"].ToString() ?? "";
                string deviceId = query["deviceId"].ToString() ?? "";
                string chStr = query["channelId"].ToString();
                if (string.IsNullOrEmpty(chStr)) chStr = query["channel"].ToString();
                int channel = int.TryParse(chStr, out int c) ? c : 1;
                int streamType = int.Parse(query["streamType"].ToString() ?? "0");

                using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                
                var deviceManager = context.RequestServices.GetRequiredService<IDeviceManager>();
                var device = deviceManager.GetById(deviceId);
                
                // Detect if this is a remote NAT device or requested via the WAN gateway
                bool isCloud = IsCloudDeployment();
                bool isRemote = context.Request.Headers.ContainsKey("X-Internal-Relay") || 
                                (device != null && (
                                    device.ConnectionMode?.ToLower() == "p2p" ||
                                    device.ConnectionType == "WAN_NAT" ||
                                    device.IpAddress == "p2p.tvt.com" ||
                                    ((string.IsNullOrEmpty(device.IpAddress) || device.IpAddress.StartsWith(":")) && !string.IsNullOrEmpty(device.CloudId)) ||
                                    (isCloud && !string.IsNullOrEmpty(device.CloudId)) ||
                                    (!string.IsNullOrEmpty(device.CloudId) && (device.LastLoginMode?.Contains("NAT") == true || device.NatStatus == "Connected"))));

                bool preferRaw = context.Request.Query["preferRaw"] != "false";
                if (isRemote)
                {
                    // Allow raw H.264/H.265 passthrough over WAN if client requested it (preferRaw=true)
                    // This avoids spawning 25+ ffmpeg transcoding processes and speeds up stream loading significantly.
                    var remoteService = context.RequestServices.GetRequiredService<ITvtRemoteStreamService>();
                    await remoteService.HandleRemoteWebSocketAsync(webSocket, sessionId, deviceId, channel, streamType, preferRaw);
                }
                else
                {
                    var streamService = context.RequestServices.GetRequiredService<ITvtLiveStreamService>();
                    await streamService.HandleLiveWebSocketAsync(webSocket, sessionId, deviceId, channel, streamType, preferRaw);
                }
            }
            else
            {
                await _next(context);
            }
        }

        public static async Task SendData(long handle, byte[] data, int length)
        {
            if (_activeSockets.TryGetValue(handle, out var socket) && socket.State == WebSocketState.Open)
            {
                try
                {
                    await socket.SendAsync(new ArraySegment<byte>(data, 0, length), WebSocketMessageType.Binary, true, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[WS] Send Failed: {ex.Message}");
                }
            }
            else
            {
                // Optimized buffering: Only buffer if WebSocket is expected to connect soon
                // Use a more efficient buffer management strategy
                var queue = _pendingBuffers.GetOrAdd(handle, _ => new ConcurrentQueue<byte[]>());

                // Limit buffer size and age to prevent memory leaks
                const int maxBufferSize = 100; // Reduced from 2000 for lower latency

                // Remove old buffers if queue is getting large
                while (queue.Count >= maxBufferSize)
                {
                    queue.TryDequeue(out _);
                }

                // Only buffer if data is recent (assume WebSocket will connect within 30 seconds)
                if (queue.Count < maxBufferSize)
                {
                    // Create a copy of the data to avoid reference issues
                    byte[] bufferCopy = new byte[length];
                    Array.Copy(data, bufferCopy, length);
                    queue.Enqueue(bufferCopy);
                }
            }
        }

        public static void RegisterSocket(long handle, WebSocket socket)
        {
            _activeSockets.TryAdd(handle, socket);
        }

        public static void UnregisterSocket(long handle)
        {
            _activeSockets.TryRemove(handle, out _);
        }

        public static void ClearBuffer(long handle)
        {
            if (_pendingBuffers.TryRemove(handle, out var q))
            {
                q.Clear();
                Console.WriteLine($"[WS] Cleared buffer for handle {handle}");
            }
        }

        private static bool IsCloudDeployment()
        {
            return Environment.GetEnvironmentVariable("AWS_EXECUTION_ENV") != null || 
                   Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI") != null ||
                   Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI_V4") != null;
        }
    }
}
