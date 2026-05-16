using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using Vms.Desktop.Models;

namespace Vms.Desktop.Services
{
    /// <summary>
    /// ApiService — dual-mode HTTP client.
    ///
    ///  Local mode  → talks directly to TvtBridge (localhost:5001). No auth headers.
    ///  Remote mode → talks to VmsWanGateway (your-domain.com). Sends JWT Bearer token.
    ///
    /// Switch modes by calling SetRemoteMode() / SetLocalMode().
    /// The rest of the app code does not change — all operations go through this service.
    /// </summary>
    public class ApiService : IDisposable
    {
        // ── Mode config ──────────────────────────────────────────────────
        private const string LocalBaseUrl = "http://localhost:5001/api/";

        // These are overridable at runtime so LoginViewModel can inject the user-entered gateway URL
        public static string RemoteGatewayBase = "https://your-domain.com/wan/";
        public static string RemoteHubBase = "https://your-domain.com/hubs/events";

        private bool _isRemoteMode = false;
        private string _accessToken = "";
        private string _refreshToken = "";
        private DateTime _tokenExpiry = DateTime.MinValue;

        private readonly HttpClient _client;

        // SignalR hub connection (remote mode only)
        private HubConnection? _hubConnection;
        public event Action<AlarmEventDto>? OnAlarmReceived;
        public event Action<DeviceStatusDto>? OnDeviceStatusChanged;
        public event Action<BridgeDeviceDto>? OnDeviceUpdated;
        public event Action<bool>? OnBridgeStatusChanged;

        public bool IsRemoteMode => _isRemoteMode;

        // ── Constructor ──────────────────────────────────────────────────
        public ApiService(string server = "localhost")
        {
            string baseUrl = server;
            if (!baseUrl.StartsWith("http")) baseUrl = $"http://{server}:5001/api/";
            if (!baseUrl.EndsWith("/")) baseUrl += "/";

            _client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        // ═══════════════════════════════════════════════════════════════
        // Mode switching
        // ═══════════════════════════════════════════════════════════════

        /// <summary>Switch to remote WAN mode using server's auth flow.</summary>
        public async Task<bool> SetRemoteMode(string username, string password)
        {
            try
            {
                using var loginClient = new HttpClient { BaseAddress = new Uri(RemoteGatewayBase) };
                var resp = await loginClient.PostAsJsonAsync("auth/login",
                    new { Username = username, Password = password });

                if (!resp.IsSuccessStatusCode) return false;

                var loginResp = await resp.Content.ReadFromJsonAsync<WanLoginResponse>();
                if (loginResp == null || string.IsNullOrEmpty(loginResp.AccessToken)) return false;

                _accessToken = loginResp.AccessToken;
                _refreshToken = loginResp.RefreshToken ?? "";
                _tokenExpiry = DateTime.UtcNow.AddSeconds(loginResp.ExpiresIn - 30);

                _client.BaseAddress = new Uri(RemoteGatewayBase);
                _client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);

                _isRemoteMode = true;
                await ConnectSignalRAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ApiService] SetRemoteMode failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>Switch back to local mode.</summary>
        public async Task SetLocalMode()
        {
            _isRemoteMode = false;
            _accessToken = "";
            _refreshToken = "";
            _client.BaseAddress = new Uri(LocalBaseUrl);
            _client.DefaultRequestHeaders.Authorization = null;

            if (_hubConnection != null)
            {
                await _hubConnection.DisposeAsync();
                _hubConnection = null;
            }
            
            // Re-connect to LOCAL Hub
            await ConnectSignalRAsync();
        }

        /// <summary>Returns the current base address for direct HttpClient usage if needed.</summary>
        public Uri? GetBaseAddress() => _client.BaseAddress;

        // ═══════════════════════════════════════════════════════════════
        // Token refresh (called automatically before expiry)
        // ═══════════════════════════════════════════════════════════════

        private async Task EnsureTokenFreshAsync()
        {
            if (!_isRemoteMode || DateTime.UtcNow < _tokenExpiry) return;
            if (string.IsNullOrEmpty(_refreshToken)) return;

            try
            {
                using var refreshClient = new HttpClient { BaseAddress = new Uri(RemoteGatewayBase) };
                var resp = await refreshClient.PostAsJsonAsync("auth/refresh",
                    new { RefreshToken = _refreshToken });

                if (resp.IsSuccessStatusCode)
                {
                    var r = await resp.Content.ReadFromJsonAsync<WanLoginResponse>();
                    if (r != null)
                    {
                        _accessToken = r.AccessToken;
                        _refreshToken = r.RefreshToken ?? _refreshToken;
                        _tokenExpiry = DateTime.UtcNow.AddSeconds(r.ExpiresIn - 30);
                        _client.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
                    }
                }
            }
            catch { /* Will retry on next request */ }
        }

        // ═══════════════════════════════════════════════════════════════
        // SignalR — real-time events in remote mode
        // ═══════════════════════════════════════════════════════════════

        private async Task ConnectSignalRAsync()
        {
            if (_hubConnection != null) await _hubConnection.DisposeAsync();

            string hubUrl = _isRemoteMode 
                ? $"{RemoteHubBase}?access_token={_accessToken}" 
                : "http://localhost:5001/hubs/events";

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(hubUrl)
                .WithAutomaticReconnect(new[] { TimeSpan.Zero, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(30) })
                .Build();

            _hubConnection.On<AlarmEventDto>("AlarmEvent", alarm =>
                OnAlarmReceived?.Invoke(alarm));

            _hubConnection.On<DeviceStatusDto>("DeviceStatusChange", (statusDto) =>
            {
                OnDeviceStatusChanged?.Invoke(statusDto);
            });

            _hubConnection.On<BridgeDeviceDto>("DeviceUpdated", (device) =>
            {
                OnDeviceUpdated?.Invoke(device);
            });

            _hubConnection.On<BridgeStatusDto>("BridgeStatus", status =>
                OnBridgeStatusChanged?.Invoke(status.Online));

            _hubConnection.Reconnected += async _ =>
            {
                // Re-subscribe after reconnect
                await _hubConnection.SendAsync("SubscribeToAllDevices");
            };

            await _hubConnection.StartAsync();
            await _hubConnection.SendAsync("SubscribeToAllDevices");
        }

        /// <summary>Subscribe to real-time events for a specific device (call when entering Live View).</summary>
        public async Task SubscribeToDeviceAsync(string deviceId)
        {
            if (_hubConnection?.State == HubConnectionState.Connected)
                await _hubConnection.SendAsync("SubscribeToDevice", deviceId);
        }

        /// <summary>Unsubscribe when leaving Live View.</summary>
        public async Task UnsubscribeFromDeviceAsync(string deviceId)
        {
            if (_hubConnection?.State == HubConnectionState.Connected)
                await _hubConnection.SendAsync("UnsubscribeFromDevice", deviceId);
        }

        // ═══════════════════════════════════════════════════════════════
        // HTTP helpers — automatically refresh token & apply auth
        // ═══════════════════════════════════════════════════════════════

        public static void EnsureBridgeRunning()
        {
            try
            {
                var processes = System.Diagnostics.Process.GetProcessesByName("TvtBridge");
                if (processes.Length == 0)
                {
                    string bridgePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TvtBridge.exe");
                    if (System.IO.File.Exists(bridgePath))
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = bridgePath,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ApiService] Failed to ensure bridge: {ex.Message}");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HTTP helpers — automatically refresh token & apply auth
        // ═══════════════════════════════════════════════════════════════

        private async Task<T?> GetAsync<T>(string relativeUrl, CancellationToken ct = default)
        {
            await EnsureTokenFreshAsync();
            try
            {
                return await _client.GetFromJsonAsync<T>(relativeUrl, ct);
            }
            catch (HttpRequestException)
            {
                if (!_isRemoteMode)
                {
                    EnsureBridgeRunning();
                    await Task.Delay(2000, ct); // Wait for bridge to start
                    try { return await _client.GetFromJsonAsync<T>(relativeUrl, ct); } catch { }
                }
                return default;
            }
            catch { return default; }
        }

        private async Task<bool> PostAsync(string relativeUrl, object body, CancellationToken ct = default)
        {
            await EnsureTokenFreshAsync();
            try
            {
                var resp = await _client.PostAsJsonAsync(relativeUrl, body, ct);
                return resp.IsSuccessStatusCode;
            }
            catch (HttpRequestException)
            {
                if (!_isRemoteMode)
                {
                    EnsureBridgeRunning();
                    await Task.Delay(2000, ct);
                    try { 
                        var resp = await _client.PostAsJsonAsync(relativeUrl, body, ct); 
                        return resp.IsSuccessStatusCode;
                    } catch { }
                }
                return false;
            }
            catch { return false; }
        }

        private async Task<T?> PostAsync<T>(string relativeUrl, object body, CancellationToken ct = default)
        {
            await EnsureTokenFreshAsync();
            try
            {
                var resp = await _client.PostAsJsonAsync(relativeUrl, body, ct);
                if (!resp.IsSuccessStatusCode) return default;
                var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return await resp.Content.ReadFromJsonAsync<T>(opts, ct);
            }
            catch (HttpRequestException)
            {
                if (!_isRemoteMode)
                {
                    EnsureBridgeRunning();
                    await Task.Delay(2000, ct);
                    try {
                        var resp = await _client.PostAsJsonAsync(relativeUrl, body, ct);
                        if (!resp.IsSuccessStatusCode) return default;
                        var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        return await resp.Content.ReadFromJsonAsync<T>(opts, ct);
                    } catch { }
                }
                return default;
            }
            catch { return default; }
        }

        // ═══════════════════════════════════════════════════════════════
        // User / Auth APIs
        // ═══════════════════════════════════════════════════════════════

        public async Task<SavedUser?> RegisterUser(string username, string password, string displayName, string role = "Viewer")
        {
            // Registration is local-only; not exposed via WAN for security
            if (_isRemoteMode) return null;
            var resp = await PostAsync<ApiResponse<SavedUser>>("user/register", new { username, password, displayName, role });
            return resp?.Data;
        }

        public async Task<(SavedUser? User, string? ErrorMessage)> LoginUser(string username, string password)
        {
            if (_isRemoteMode)
            {
                // In remote mode, login is handled by SetRemoteMode()
                // This returns a stub user object
                return (new SavedUser { Username = username, DisplayName = username }, null);
            }

            async Task<(SavedUser? User, string? ErrorMessage)> TryLogin()
            {
                try
                {
                    var resp = await _client.PostAsJsonAsync("user/login", new { Username = username, Password = password });
                    if (resp == null) return (null, "Bridge connection lost.");

                    if (!resp.IsSuccessStatusCode)
                    {
                        if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                            return (null, "Invalid credentials. Please try again.");

                        return (null, "The bridge responded with an error. Please check bridge status and try again.");
                    }

                    var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var payload = await resp.Content.ReadFromJsonAsync<ApiResponse<SavedUser>>(opts);
                    return (payload?.Data, payload == null ? "Invalid response from bridge." : null);
                }
                catch (System.Net.Http.HttpRequestException)
                {
                    return (null, "BRIDGE_DOWN");
                }
                catch (TaskCanceledException)
                {
                    return (null, "Login timed out. Please ensure the bridge is running.");
                }
                catch (Exception ex)
                {
                    return (null, $"Login error: {ex.Message}");
                }
            }

            var firstAttempt = await TryLogin();
            if (firstAttempt.ErrorMessage == "BRIDGE_DOWN")
            {
                EnsureBridgeRunning();
                await Task.Delay(2500); // Wait for bridge to warm up
                var secondAttempt = await TryLogin();
                if (secondAttempt.ErrorMessage == "BRIDGE_DOWN")
                    return (null, "Unable to reach the local bridge service. Please ensure TvtBridge.exe is running.");
                return secondAttempt;
            }

            return firstAttempt;
        }

        // ═══════════════════════════════════════════════════════════════
        // Device APIs  (work in both local + remote mode)
        // ═══════════════════════════════════════════════════════════════

        public async Task<bool> AddDevice(object device)
        {
            if (_isRemoteMode) return false; // Device add is admin-only; skip in default remote mode
            return await PostAsync("device/add", device);
        }

        public async Task<List<T>> GetDevices<T>(string? ownerId = null)
        {
            // Local: /api/device/list    Remote: /wan/device/list
            var url = _isRemoteMode ? "device/list" : $"device/list{(ownerId != null ? $"?ownerId={ownerId}" : "")}";
            return await GetAsync<List<T>>(url) ?? new List<T>();
        }

        public async Task<List<LanDeviceInfo>> LanSearchAsync(int timeout = 10, string? ownerId = null)
        {
            // LAN search is only possible in local mode
            if (_isRemoteMode) return new List<LanDeviceInfo>();
            var url = $"device/lan-search?timeout={timeout}";
            if (!string.IsNullOrEmpty(ownerId)) url += $"&ownerId={ownerId}";
            var resp = await GetAsync<ApiResponse<List<LanDeviceInfo>>>(url);
            return resp?.Data ?? new List<LanDeviceInfo>();
        }

        public async Task<bool> UpdateDeviceStatusAsync(string deviceId, string status)
        {
            // Route: api/device/update-status (under DeviceManagementController [Route("api/device")])
            return await PostAsync("device/update-status", new { DeviceId = deviceId, Status = status });
        }

        // ═══════════════════════════════════════════════════════════════
        // Live stream APIs (work in both modes — URL prefix differs)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Returns the correct WebSocket URL for live streaming based on mode.
        /// Local:  ws://localhost:5001/ws/live?...
        /// Remote: wss://your-domain.com/wan/stream/live/ws/{sessionId}?access_token=...
        /// </summary>
        public async Task<LiveStreamInfo?> StartLiveStreamAsync(string deviceId, int channelId, int streamType = 0)
        {
            if (_isRemoteMode)
            {
                await EnsureTokenFreshAsync();
                var result = await PostAsync<WanStreamStartResponse>(
                    "stream/live/start",
                    new { DeviceId = deviceId, ChannelId = channelId, StreamType = streamType });

                if (result == null) return null;

                // Append token to WS URL for auth
                var wsUrl = result.WsUrl?.Replace("https://", "wss://").Replace("http://", "ws://")
                    + $"?access_token={_accessToken}";

                return new LiveStreamInfo
                {
                    SessionId = result.SessionId ?? "",
                    WebSocketUrl = wsUrl ?? "",
                    IceServers = result.IceServers
                };
            }
            else
            {
                // Local mode: direct TvtBridge WebSocket URL
                var sessionId = Guid.NewGuid().ToString();
                string host = _client.BaseAddress?.Host ?? "localhost";
                int port = _client.BaseAddress?.Port ?? 5001;
                
                return new LiveStreamInfo
                {
                    SessionId = sessionId,
                    WebSocketUrl = $"ws://{host}:{port}/api/live/ws?sessionId={sessionId}&deviceId={deviceId}&channelId={channelId}&streamType={streamType}",
                    IceServers = null
                };
            }
        }

        public async Task<bool> StopLiveStreamAsync(string sessionId)
        {
            var url = _isRemoteMode ? $"stream/live/stop/{sessionId}" : $"stream/stop/{sessionId}";
            return await PostAsync(url, new { });
        }

        // ═══════════════════════════════════════════════════════════════
        // Playback APIs
        // ═══════════════════════════════════════════════════════════════

        public async Task<List<RecordingFileInfoDto>> SearchPlaybackFilesAsync(string deviceId, int channelId, DateTime start, DateTime end)
        {
            await EnsureTokenFreshAsync();
            string sStr = Uri.EscapeDataString(start.ToString("o"));
            string eStr = Uri.EscapeDataString(end.ToString("o"));

            if (_isRemoteMode)
            {
                var url = $"playback/search?sessionId={deviceId}&channelId={channelId}&startTime={sStr}&endTime={eStr}";
                return await GetAsync<List<RecordingFileInfoDto>>(url) ?? new List<RecordingFileInfoDto>();
            }
            else
            {
                var url = $"playback/search?sessionId={deviceId}&channelId={channelId}&startTime={sStr}&endTime={eStr}";
                return await GetAsync<List<RecordingFileInfoDto>>(url) ?? new List<RecordingFileInfoDto>();
            }
        }

        public async Task<LiveStreamInfo?> StartPlaybackWebSocketAsync(string deviceId, int channelId, DateTime start, DateTime end, int streamType = 0)
        {
            await EnsureTokenFreshAsync();
            string sStr = Uri.EscapeDataString(start.ToString("o"));
            string eStr = Uri.EscapeDataString(end.ToString("o"));

            if (_isRemoteMode)
            {
                // Try remote start POST if available on WAN gateway
                var result = await PostAsync<WanStreamStartResponse>(
                    "stream/playback/start",
                    new { DeviceId = deviceId, ChannelId = channelId, StartTime = start, EndTime = end, StreamType = streamType });

                if (result != null && !string.IsNullOrEmpty(result.WsUrl))
                {
                    var wsUrl = result.WsUrl.Replace("https://", "wss://").Replace("http://", "ws://")
                        + $"?access_token={_accessToken}";

                    return new LiveStreamInfo
                    {
                        SessionId = result.SessionId ?? Guid.NewGuid().ToString(),
                        WebSocketUrl = wsUrl,
                        IceServers = result.IceServers
                    };
                }

                // Fallback to direct routing format if gateway uses proxy pass
                string hostRem = _client.BaseAddress?.Host ?? "your-domain.com";
                return new LiveStreamInfo
                {
                    SessionId = Guid.NewGuid().ToString(),
                    WebSocketUrl = $"wss://{hostRem}/wan/api/playback/ws?sessionId={deviceId}&channelId={channelId}&streamType={streamType}&start={sStr}&end={eStr}&access_token={_accessToken}"
                };
            }
            else
            {
                var sessionId = Guid.NewGuid().ToString();
                string host = _client.BaseAddress?.Host ?? "localhost";
                int port = _client.BaseAddress?.Port ?? 5001;

                return new LiveStreamInfo
                {
                    SessionId = sessionId,
                    WebSocketUrl = $"ws://{host}:{port}/api/playback/ws?sessionId={deviceId}&channelId={channelId}&streamType={streamType}&start={sStr}&end={eStr}"
                };
            }
        }

        public async Task<bool> ControlPlayback(string sessionId, string action, long? seekPosition = null)
        {
            var url = _isRemoteMode ? "playback/control" : "playback/control";
            return await PostAsync(url, new { sessionId, action, seekPosition });
        }

        // ═══════════════════════════════════════════════════════════════
        // PTZ  (works in both modes transparently)
        // ═══════════════════════════════════════════════════════════════

        public async Task<bool> PtzControl(string deviceId, int channelId, string command, int speed, string action)
        {
            var url = _isRemoteMode ? "ptz/control" : "ptz/control";
            return await PostAsync(url, new { deviceId, channelId, command, speed, action });
        }

        public async Task<bool> PtzPresetGoto(string deviceId, int channelId, int presetId)
        {
            var url = _isRemoteMode ? "ptz/preset/goto" : "ptz/preset/goto";
            return await PostAsync(url, new { deviceId, channelId, presetId });
        }

        // ═══════════════════════════════════════════════════════════════
        // Dispose
        // ═══════════════════════════════════════════════════════════════

        public void Dispose()
        {
            _client.Dispose();
            _hubConnection?.DisposeAsync().AsTask().Wait(1000);
        }
    }

    // ── DTOs for WAN responses ────────────────────────────────────────
    public class WanLoginResponse
    {
        public string AccessToken { get; set; } = "";
        public string? RefreshToken { get; set; }
        public int ExpiresIn { get; set; } = 900;
        public string TokenType { get; set; } = "Bearer";
    }

    public class WanStreamStartResponse
    {
        public string? SessionId { get; set; }
        public string? WsUrl { get; set; }
        public object[]? IceServers { get; set; }
    }

    public class LiveStreamInfo
    {
        public string SessionId { get; set; } = "";
        public string WebSocketUrl { get; set; } = "";
        public object[]? IceServers { get; set; }
    }

    public class PlaybackStartResult
    {
        public string? SessionId { get; set; }
        public string? WsUrl { get; set; }
    }

    public class AlarmEventDto
    {
        public long SequenceId { get; set; }
        public string DeviceId { get; set; } = "";
        public string AlarmType { get; set; } = "";
        public int Channel { get; set; }
        public DateTime Timestamp { get; set; }
        public int Status { get; set; }
    }

    public class DeviceStatusDto
    {
        public string DeviceId { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class BridgeStatusDto
    {
        public bool Online { get; set; }
    }

    public class RecordingFileInfoDto
    {
        public string FileId { get; set; } = string.Empty;
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public long FileSizeBytes { get; set; }
        public int RecordingType { get; set; }
    }
}
