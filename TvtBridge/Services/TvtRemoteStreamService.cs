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
using TvtBridge.Middleware;

namespace TvtBridge.Services
{
    public interface ITvtRemoteStreamService
    {
        Task HandleRemoteWebSocketAsync(WebSocket webSocket, string sessionId, string deviceId, int channelId, int streamType);
        Task HandleRemotePlaybackWebSocketAsync(WebSocket webSocket, string sessionId, string deviceId, int channelId, DateTime start, DateTime end, int streamType);
        Task StartRemotePlaybackAsync(string sessionId, string deviceId, int channelId, DateTime start, DateTime end, string tileId, IntPtr hWnd);
    }

    public class TvtRemoteStreamService : ITvtRemoteStreamService
    {
        private readonly ILogger<TvtRemoteStreamService> _logger;
        private readonly ISdkSessionManager _sessionManager;
        private readonly IDeviceManager _deviceManager;
        private readonly ITvtLiveStreamService _baseStreamService;
        private readonly ITvtPlaybackService _playbackService;
        private static readonly SemaphoreSlim _remoteLock = new(1, 1);

        public TvtRemoteStreamService(
            ILogger<TvtRemoteStreamService> logger,
            ISdkSessionManager sessionManager,
            IDeviceManager deviceManager,
            ITvtLiveStreamService baseStreamService,
            ITvtPlaybackService playbackService)
        {
            _logger = logger;
            _sessionManager = sessionManager;
            _deviceManager = deviceManager;
            _baseStreamService = baseStreamService;
            _playbackService = playbackService;
        }

        public async Task HandleRemoteWebSocketAsync(WebSocket webSocket, string sessionId, string deviceId, int channelId, int streamType)
        {
            _logger.LogInformation($"[Remote-Stream] 🚀 Dedicated P2P Pipeline Started for Device={deviceId} Ch={channelId}");
            
            // Force Sub-stream (Fluent) for P2P stability
            int optimizedStreamType = 1; 
            await _baseStreamService.HandleLiveWebSocketAsync(webSocket, sessionId, deviceId, channelId, optimizedStreamType);
        }

        public async Task HandleRemotePlaybackWebSocketAsync(WebSocket webSocket, string sessionId, string deviceId, int channelId, DateTime start, DateTime end, int streamType)
        {
            _logger.LogInformation($"[Remote-Playback] 🚀 Dedicated P2P Playback Stream for {deviceId} Ch={channelId}");
            
            // Force Sub-stream (Fluent) for Remote Playback to avoid NAT congestion
            int optimizedStreamType = 1;

            // Use the ITvtPlaybackService from DI
            long handle = await _playbackService.StartPlaybackStreamAsync(deviceId, channelId, start, end, optimizedStreamType);
            
            if (handle <= 0)
            {
                _logger.LogWarning($"[Remote-Playback] Failed to start SDK playback for {deviceId}");
                await webSocket.CloseAsync(WebSocketCloseStatus.InternalServerError, "Failed to start remote playback", CancellationToken.None);
                return;
            }

            // Register socket for the SendData callback
            StreamingWebSocketMiddleware.RegisterSocket(handle, webSocket);
            
            try
            {
                var buffer = new byte[4096];
                while (webSocket.State == WebSocketState.Open)
                {
                    var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                    if (result.MessageType == WebSocketMessageType.Close) break;
                }
            }
            finally
            {
                StreamingWebSocketMiddleware.UnregisterSocket(handle);
                await _playbackService.StopPlaybackAsync(handle);
                _logger.LogInformation($"[Remote-Playback] Pipeline Closed for Handle={handle}");
            }
        }

        public async Task StartRemotePlaybackAsync(string sessionId, string deviceId, int channelId, DateTime start, DateTime end, string tileId, IntPtr hWnd)
        {
            _logger.LogInformation($"[Remote-Playback] 🚀 Dedicated P2P Playback for {deviceId} Ch={channelId}");
            
            var device = _deviceManager.GetById(deviceId);
            if (device == null) throw new Exception("Device not found");

            await _remoteLock.WaitAsync();
            try
            {
                var login = await _sessionManager.LoginAsync(device);
                if (!login.Success) throw new Exception($"Remote login failed: {login.Message}");

                // P2P Playback optimization: Set playback speed to 1x explicitly and wait for buffer
                _logger.LogInformation($"[Remote-Playback] Login Success. Initializing NAT Playback tunnel...");
                
                await _baseStreamService.StartPlaybackOverlayAsync(sessionId, deviceId, channelId, start, end, 1, tileId, hWnd);
            }
            finally
            {
                _remoteLock.Release();
            }
        }
    }
}
