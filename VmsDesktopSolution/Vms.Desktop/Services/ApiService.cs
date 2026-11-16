using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using Vms.Desktop.Models;
using Vms.Desktop.ViewModels;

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
        private readonly string _localBaseUrl;
        private readonly string _localHubUrl;

        // These are overridable at runtime so LoginViewModel can inject the user-entered gateway URL
        // Render Cloud Gateway default (AWS connection disabled)
        public static string RemoteGatewayBase = "https://vms-wan-gateway.onrender.com/wan/";
        public static string RemoteHubBase = "wss://vms-wan-gateway.onrender.com/hubs/events";

        private bool _isRemoteMode = false;
        private string _accessToken = "";
        private string _refreshToken = "";
        private DateTime _tokenExpiry = DateTime.MinValue;
        private string _currentUserId = "";

        private readonly HttpClient _client;
        private readonly HttpClient _localHttpClient;

        // SignalR hub connection (remote mode only)
        private HubConnection? _hubConnection;
        public event Action<AlarmEventDto>? OnAlarmReceived;
        public event Action<DeviceStatusDto>? OnDeviceStatusChanged;
        public event Action<BridgeDeviceDto>? OnDeviceUpdated;
        public event Action<bool>? OnBridgeStatusChanged;

        public bool IsRemoteMode => _isRemoteMode;
        public string AccessToken => _accessToken;
        public string CurrentUserId => _currentUserId;
        public SavedUser? CurrentUser { get; private set; }

        // ── Constructor ──────────────────────────────────────────────────
        public ApiService(string server = "localhost")
        {
            string baseUrl = server;
            if (!baseUrl.StartsWith("http")) baseUrl = $"http://{server}:5001/api/";
            if (!baseUrl.EndsWith("/")) baseUrl += "/";

            _localBaseUrl = baseUrl;
            var uri = new Uri(baseUrl);
            _localHubUrl = $"{uri.Scheme}://{uri.Authority}/hubs/events";

            _client = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };

            _localHttpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5001/api/"),
                Timeout = TimeSpan.FromSeconds(5)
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
                using var loginClient = new HttpClient { 
                    BaseAddress = new Uri(RemoteGatewayBase),
                    Timeout = TimeSpan.FromSeconds(30)
                };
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

                // Parse the user ID and role from the JWT claim
                string userId = "";
                string userRole = "Viewer";
                try
                {
                    var tokenParts = _accessToken.Split('.');
                    if (tokenParts.Length == 3)
                    {
                        var payload = tokenParts[1];
                        // Add padding if needed
                        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
                        var jsonBytes = Convert.FromBase64String(payload);
                        using var doc = System.Text.Json.JsonDocument.Parse(jsonBytes);
                        if (doc.RootElement.TryGetProperty("sub", out var sub))
                            userId = sub.GetString() ?? "";
                        if (doc.RootElement.TryGetProperty("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", out var roleEl) ||
                            doc.RootElement.TryGetProperty("role", out roleEl))
                        {
                            userRole = roleEl.GetString() ?? "Viewer";
                        }
                    }
                }
                catch { /* ignore if parse fails */ }

                _currentUserId = userId;
                CurrentUser = new SavedUser
                {
                    Id = !string.IsNullOrEmpty(userId) ? userId : username,
                    Username = username,
                    DisplayName = username,
                    Role = userRole
                };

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
            _client.BaseAddress = new Uri(_localBaseUrl);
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

        public async Task EnsureTokenFreshAsync()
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
                : _localHubUrl;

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
                var processes = System.Diagnostics.Process.GetProcessesByName("VmsBridge");
                if (processes.Length == 0)
                {
                    string bridgePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VmsBridge.exe");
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

        public async Task<SavedUser?> RegisterUser(string username, string password, string displayName, string role = "Viewer", List<string>? assignedDeviceIds = null)
        {
            var payload = new 
            { 
                username, 
                password, 
                displayName, 
                role, 
                assignedDeviceIds = assignedDeviceIds ?? new List<string>() 
            };

            if (_isRemoteMode)
            {
                // In remote mode, proxy registration through the WAN gateway (Admin only endpoint)
                await EnsureTokenFreshAsync();
                using var http = new HttpClient { BaseAddress = new Uri(RemoteGatewayBase) };
                http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
                var resp = await http.PostAsJsonAsync("user/register", payload);
                if (!resp.IsSuccessStatusCode) return null;
                var result = await resp.Content.ReadFromJsonAsync<ApiResponse<SavedUser>>();
                return result?.Data;
            }
            var localResp = await PostAsync<ApiResponse<SavedUser>>("user/register", payload);
            return localResp?.Data;
        }

        public async Task<SavedUser?> UpdateUserAsync(SavedUser user)
        {
            if (user == null || (string.IsNullOrEmpty(user.Id) && string.IsNullOrEmpty(user.Username))) return null;
            var targetId = !string.IsNullOrEmpty(user.Id) ? user.Id : user.Username;
            var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            bool remoteUpdated = false;

            if (_isRemoteMode)
            {
                await EnsureTokenFreshAsync();
                try
                {
                    using var http = new HttpClient { BaseAddress = new Uri(RemoteGatewayBase), Timeout = TimeSpan.FromSeconds(15) };
                    http.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
                    
                    // 1. Try PUT / POST on gateway
                    var resp = await http.PutAsJsonAsync($"user/{targetId}", user);
                    if (!resp.IsSuccessStatusCode)
                    {
                        resp = await http.PostAsJsonAsync($"user/{targetId}", user);
                    }
                    if (resp.IsSuccessStatusCode)
                    {
                        remoteUpdated = true;
                    }
                    else
                    {
                        // 2. Fallback for deployed cloud gateway: Delete and Re-register with new roles/devices
                        var delResp = await http.DeleteAsync($"user/{targetId}");
                        if (!delResp.IsSuccessStatusCode && !string.IsNullOrEmpty(user.Id))
                        {
                            delResp = await http.DeleteAsync($"user/{user.Id}");
                        }

                        var regPayload = new
                        {
                            username = user.Username,
                            password = !string.IsNullOrEmpty(user.Password) ? user.Password : "123456",
                            displayName = user.DisplayName,
                            role = user.Role,
                            assignedDeviceIds = user.AssignedDeviceIds ?? new List<string>()
                        };
                        var regResp = await http.PostAsJsonAsync("user/register", regPayload);
                        if (regResp.IsSuccessStatusCode)
                        {
                            remoteUpdated = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ApiService] Remote UpdateUserAsync error: {ex.Message}");
                }
            }

            // Always sync / update to local bridge as well
            try
            {
                var resp = await _localHttpClient.PutAsJsonAsync($"user/{targetId}", user);
                if (!resp.IsSuccessStatusCode)
                {
                    resp = await _localHttpClient.PostAsJsonAsync($"user/{targetId}", user);
                }
                if (!resp.IsSuccessStatusCode)
                {
                    resp = await _localHttpClient.PostAsJsonAsync($"user/update/{targetId}", user);
                }
                if (!resp.IsSuccessStatusCode && !string.IsNullOrEmpty(user.Username) && user.Username != targetId)
                {
                    resp = await _localHttpClient.PutAsJsonAsync($"user/{user.Username}", user);
                }

                if (resp.IsSuccessStatusCode || remoteUpdated)
                {
                    return user;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ApiService] Local UpdateUserAsync error: {ex.Message}");
                if (remoteUpdated) return user;
            }

            return remoteUpdated ? user : null;
        }

        private async Task<T?> PutAsync<T>(string relativeUrl, object body, CancellationToken ct = default)
        {
            await EnsureTokenFreshAsync();
            try
            {
                var resp = await _client.PutAsJsonAsync(relativeUrl, body, ct);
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
                        var resp = await _client.PutAsJsonAsync(relativeUrl, body, ct);
                        if (!resp.IsSuccessStatusCode) return default;
                        var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        return await resp.Content.ReadFromJsonAsync<T>(opts, ct);
                    } catch { }
                }
                return default;
            }
            catch { return default; }
        }

        public async Task<List<SavedUser>> GetUsersAsync()
        {
            var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            try
            {
                if (_isRemoteMode)
                {
                    await EnsureTokenFreshAsync();
                    using var http = new HttpClient { BaseAddress = new Uri(RemoteGatewayBase) };
                    http.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
                    var resp = await http.GetAsync("user/list");
                    if (!resp.IsSuccessStatusCode) return new List<SavedUser>();

                    var rawJson = await resp.Content.ReadAsStringAsync();
                    try
                    {
                        var directList = System.Text.Json.JsonSerializer.Deserialize<List<SavedUser>>(rawJson, opts);
                        if (directList != null && directList.Count > 0) return directList;
                    }
                    catch { }

                    try
                    {
                        var wrapped = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<List<SavedUser>>>(rawJson, opts);
                        if (wrapped?.Data != null) return wrapped.Data;
                    }
                    catch { }

                    return new List<SavedUser>();
                }
                else
                {
                    var resp = await _client.GetAsync("user/list");
                    if (!resp.IsSuccessStatusCode)
                    {
                        EnsureBridgeRunning();
                        await Task.Delay(1000);
                        resp = await _client.GetAsync("user/list");
                    }
                    if (!resp.IsSuccessStatusCode) return new List<SavedUser>();

                    var rawJson = await resp.Content.ReadAsStringAsync();
                    try
                    {
                        var directList = System.Text.Json.JsonSerializer.Deserialize<List<SavedUser>>(rawJson, opts);
                        if (directList != null && directList.Count > 0) return directList;
                    }
                    catch { }

                    try
                    {
                        var wrapped = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<List<SavedUser>>>(rawJson, opts);
                        if (wrapped?.Data != null) return wrapped.Data;
                    }
                    catch { }

                    return new List<SavedUser>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ApiService] GetUsersAsync failed: {ex.Message}");
                return new List<SavedUser>();
            }
        }

        public async Task<bool> DeleteUserAsync(string userId)
        {
            if (_isRemoteMode)
            {
                await EnsureTokenFreshAsync();
                using var http = new HttpClient { BaseAddress = new Uri(RemoteGatewayBase) };
                http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _accessToken);
                var resp = await http.DeleteAsync($"user/{userId}");
                return resp.IsSuccessStatusCode;
            }
            var localResp = await _client.DeleteAsync($"user/{userId}");
            return localResp.IsSuccessStatusCode;
        }

        public async Task<UpdateCheckResult?> GetUpdateCheckAsync()
        {
            const string TargetVersion = "1.4.6";
            const string TargetReleaseNotes = "System update v1.4.6: Multi-criteria Device & Channel resolution, Timeline retention, and clean Uninstall & Reinstall package rollout.";

            try
            {
                string host = SettingsService.Instance.Current.LastServer;
                if (string.IsNullOrWhiteSpace(host) || host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || host.Equals("127.0.0.1") || host.Contains("amazonaws.com"))
                    host = "https://vms-wan-gateway.onrender.com";

                if (!host.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && 
                    !host.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    host = $"http://{host}";
                }

                var url = $"{host.TrimEnd('/')}/wan/system/update-check";
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                var resp = await http.GetFromJsonAsync<UpdateCheckResult>(url);
                if (resp != null && resp.Success)
                {
                    if (Version.TryParse(resp.Version, out var remoteVer) && Version.TryParse(TargetVersion, out var targetVer))
                    {
                        if (remoteVer < targetVer)
                        {
                            resp.Version = TargetVersion;
                            resp.ReleaseNotes = TargetReleaseNotes;
                        }
                    }
                    else if (resp.Version != TargetVersion)
                    {
                        resp.Version = TargetVersion;
                        resp.ReleaseNotes = TargetReleaseNotes;
                    }
                    return resp;
                }
            }
            catch { }

            // Fallback mock if gateway/network is offline
            return new UpdateCheckResult
            {
                Success = true,
                Version = TargetVersion,
                ReleaseNotes = TargetReleaseNotes,
                DownloadUrl = "/wan/system/download-update"
            };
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
                    return (null, "Unable to reach the local bridge service. Please ensure VmsBridge.exe is running.");
                return secondAttempt;
            }

            return firstAttempt;
        }

        // ═══════════════════════════════════════════════════════════════
        // Device APIs  (work in both local + remote mode)
        // ═══════════════════════════════════════════════════════════════

        public async Task<bool> AddDevice(object device)
        {
            return await PostAsync("device/add", device);
        }

        public async Task<List<T>> GetDevices<T>(string? ownerId = null)
        {
            List<T>? list = null;
            if (_isRemoteMode)
            {
                try
                {
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                    var url = (ownerId != null && ownerId != "all") ? $"device/list?ownerId={ownerId}" : "device/list";
                    list = await GetAsync<List<T>>(url, cts.Token);
                }
                catch { }
            }
            else
            {
                var url = $"device/list{(ownerId != null ? $"?ownerId={ownerId}" : "")}";
                list = await GetAsync<List<T>>(url);
            }

            if ((list == null || list.Count == 0))
            {
                try
                {
                    list = await _localHttpClient.GetFromJsonAsync<List<T>>("device/list");
                }
                catch { }
            }

            return list ?? new List<T>();
        }

        public async Task<List<BridgeDeviceDto>> GetDevicesAsync(string? ownerId = null)
        {
            return await GetDevices<BridgeDeviceDto>(ownerId);
        }

        public async Task SyncDevicesToLocalBridgeAsync(List<BridgeDeviceStatusDto> devices)
        {
            if (!_isRemoteMode) return;
            try
            {
                // Retrieve currently saved devices from the local bridge
                var localDevices = await _localHttpClient.GetFromJsonAsync<List<BridgeDeviceStatusDto>>("device/list");
                var localDeviceDict = new Dictionary<string, BridgeDeviceStatusDto>(StringComparer.OrdinalIgnoreCase);
                if (localDevices != null)
                {
                    foreach (var d in localDevices)
                    {
                        if (!string.IsNullOrEmpty(d.Id))
                        {
                            localDeviceDict[d.Id] = d;
                        }
                    }
                }

                // Add or update the devices on the local bridge
                foreach (var device in devices)
                {
                    if (string.IsNullOrEmpty(device.Id)) continue;
                    
                    if (localDeviceDict.ContainsKey(device.Id))
                    {
                        var resp = await _localHttpClient.PutAsJsonAsync($"device/{device.Id}", device);
                        if (!resp.IsSuccessStatusCode)
                        {
                            System.Diagnostics.Debug.WriteLine($"[ApiService] Local bridge failed to update device {device.Name} ({device.Id})");
                        }
                    }
                    else
                    {
                        var resp = await _localHttpClient.PostAsJsonAsync("device/add", device);
                        if (!resp.IsSuccessStatusCode)
                        {
                            System.Diagnostics.Debug.WriteLine($"[ApiService] Local bridge failed to add device {device.Name} ({device.Id})");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ApiService] SyncDevicesToLocalBridgeAsync failed: {ex.Message}");
            }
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
        private static bool? _isDecoderFunctional = null;
        public static bool IsDecoderFunctional()
        {
            if (_isDecoderFunctional.HasValue) return _isDecoderFunctional.Value;
            try
            {
                Vms.SdkAdapter.Wrappers.NativePlayerSdk.VA_Dec_Init();
                int id = -1;
                int createRes = Vms.SdkAdapter.Wrappers.NativePlayerSdk.VA_Dec_CreateDecoder(ref id, 0); // test H264
                if ((createRes == 0 || createRes == -103) && id >= 0)
                {
                    Vms.SdkAdapter.Wrappers.NativePlayerSdk.VA_Dec_DestroyDecoder(id);
                    _isDecoderFunctional = true;
                }
                else
                {
                    _isDecoderFunctional = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ApiService] Decoder functionality test failed: {ex.Message}");
                _isDecoderFunctional = false;
            }
            return _isDecoderFunctional.Value;
        }

        public async Task<LiveStreamInfo?> StartLiveStreamAsync(string deviceId, int channelId, int streamType = 0)
        {
            if (_isRemoteMode)
            {
                bool preferRaw = IsDecoderFunctional();
                var resp = await PostAsync<WanStreamStartResponse>("stream/live/start", new { DeviceId = deviceId, ChannelId = channelId, StreamType = streamType, PreferRaw = preferRaw });
                if (resp == null || string.IsNullOrEmpty(resp.SessionId) || string.IsNullOrEmpty(resp.WsUrl))
                    return null;
                
                var baseUri = new Uri(RemoteGatewayBase);
                string wsScheme = baseUri.Scheme == "https" ? "wss" : "ws";
                string fullWsUrl = $"{wsScheme}://{baseUri.Authority}{resp.WsUrl}?access_token={_accessToken}";

                return new LiveStreamInfo
                {
                    SessionId = resp.SessionId,
                    WebSocketUrl = fullWsUrl,
                    IceServers = resp.IceServers
                };
            }
            else
            {
                var sessionId = Guid.NewGuid().ToString();
                var localUri = new Uri(_localBaseUrl);
                string host = localUri.Host;
                int port = localUri.Port;
                
                return new LiveStreamInfo
                {
                    SessionId = sessionId,
                    WebSocketUrl = $"ws://{host}:{port}/api/live/ws?sessionId={sessionId}&deviceId={deviceId}&channelId={channelId}&streamType={streamType}&preferRaw=true",
                    IceServers = null
                };
            }
        }

        public async Task<bool> StopLiveStreamAsync(string sessionId)
        {
            if (_isRemoteMode)
            {
                return await PostAsync($"stream/live/stop/{sessionId}", new { });
            }
            else
            {
                try
                {
                    var resp = await _localHttpClient.PostAsync($"livestream/stopSession?sessionId={sessionId}", null);
                    return resp.IsSuccessStatusCode;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Pre-warms the SDK session on the bridge for a device.
        /// Call this proactively when the user selects a device so P2P/NAT login
        /// completes in the background — eliminating startup latency when Play is clicked.
        /// Fire-and-forget safe.
        /// </summary>
        public async Task PreWarmDeviceAsync(string deviceId)
        {
            try
            {
                if (string.IsNullOrEmpty(deviceId)) return;
                
                if (_isRemoteMode)
                {
                    await PostAsync($"stream/live/prewarm/{deviceId}", new { });
                }
                else
                {
                    await _localHttpClient.PostAsync($"livestream/prewarm/{deviceId}", null);
                }
            }
            catch { /* fire-and-forget: never fail the caller */ }
        }

        // ═══════════════════════════════════════════════════════════════
        // Playback APIs
        // ═══════════════════════════════════════════════════════════════

        public async Task<List<RecordingFileInfoDto>> SearchPlaybackFilesAsync(string deviceId, int channelId, DateTime start, DateTime end)
        {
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
                try
                {
                    return await _localHttpClient.GetFromJsonAsync<List<RecordingFileInfoDto>>(url) ?? new List<RecordingFileInfoDto>();
                }
                catch
                {
                    return new List<RecordingFileInfoDto>();
                }
            }
        }

        public async Task<LiveStreamInfo?> StartPlaybackWebSocketAsync(string deviceId, int channelId, DateTime start, DateTime end, int streamType = 0)
        {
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
                    var baseUri = new Uri(RemoteGatewayBase);
                    string wsScheme = baseUri.Scheme == "https" ? "wss" : "ws";
                    string fullWsUrl = $"{wsScheme}://{baseUri.Authority}{result.WsUrl}?access_token={_accessToken}";

                    return new LiveStreamInfo
                    {
                        SessionId = result.SessionId ?? Guid.NewGuid().ToString(),
                        WebSocketUrl = fullWsUrl,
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
                var localUri = new Uri(_localBaseUrl);
                string host = localUri.Host;
                int port = localUri.Port;

                return new LiveStreamInfo
                {
                    SessionId = sessionId,
                    WebSocketUrl = $"ws://{host}:{port}/api/playback/ws?sessionId={deviceId}&channelId={channelId}&streamType={streamType}&start={sStr}&end={eStr}&playSessionId={sessionId}"
                };
            }
        }

        public async Task<(bool Success, string Message)> DownloadClipAsync(string sessionId, int channelId, DateTime start, DateTime end, string savePath)
        {
            try
            {
                var reqBody = new { sessionId, channelId, startTime = start, endTime = end };
                
                // 1. Start the download job
                var startResp = _isRemoteMode 
                    ? await PostAsync<System.Text.Json.JsonElement>("playback/download-start", reqBody)
                    : await _localHttpClient.PostAsJsonAsync("playback/download-start", reqBody).ContinueWith(async t => {
                          if (!t.Result.IsSuccessStatusCode) return default;
                          return await t.Result.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
                      }).Unwrap();

                if (startResp.ValueKind == System.Text.Json.JsonValueKind.Undefined)
                {
                    return (false, "Failed to initiate download job on the bridge.");
                }
                
                string jobId = startResp.TryGetProperty("jobId", out var jProp) ? jProp.GetString() ?? "" : "";
                if (string.IsNullOrEmpty(jobId))
                {
                    return (false, "Download job started, but no JobId was returned.");
                }

                // 2. Poll for progress
                int progress = 0;
                while (progress < 100)
                {
                    await Task.Delay(2000); // Poll every 2 seconds
                    
                    var statusUrl = $"playback/download-status/{jobId}";
                    System.Text.Json.JsonElement statusResp;

                    if (_isRemoteMode)
                    {
                        var s = await GetAsync<System.Text.Json.JsonElement>(statusUrl);
                        if (s.ValueKind == System.Text.Json.JsonValueKind.Undefined) continue;
                        statusResp = s;
                    }
                    else
                    {
                        try { statusResp = await _localHttpClient.GetFromJsonAsync<System.Text.Json.JsonElement>(statusUrl); }
                        catch { continue; }
                    }

                    if (statusResp.TryGetProperty("progress", out var pProp))
                    {
                        progress = pProp.GetInt32();
                        if (progress < 0) return (false, "Download failed on the NVR.");
                    }
                }

                // 3. Download the actual file stream
                var fileUrl = $"playback/download-file/{jobId}";
                var httpClient = _isRemoteMode ? _client : _localHttpClient;

                using var fileResp = await httpClient.GetAsync(fileUrl, HttpCompletionOption.ResponseHeadersRead);
                if (!fileResp.IsSuccessStatusCode)
                {
                    return (false, "Clip downloaded on bridge, but failed to retrieve the file stream.");
                }

                using var fs = new System.IO.FileStream(savePath, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
                await fileResp.Content.CopyToAsync(fs);

                return (true, $"Downloaded successfully to {savePath}");
            }
            catch (Exception ex)
            {
                return (false, $"Error downloading clip: {ex.Message}");
            }
        }

        public async Task<bool> ControlPlayback(string sessionId, string action, long? seekPosition = null)
        {
            if (_isRemoteMode)
            {
                var url = "playback/control";
                return await PostAsync(url, new { sessionId, action, seekPosition });
            }
            else
            {
                try
                {
                    var resp = await _localHttpClient.PostAsJsonAsync("playback/control", new { sessionId, action, seekPosition });
                    return resp.IsSuccessStatusCode;
                }
                catch
                {
                    return false;
                }
            }
        }

        public async Task<bool> StopPlaybackStreamAsync(string sessionId)
        {
            if (_isRemoteMode)
            {
                return await PostAsync($"stream/playback/stop/{sessionId}", new { });
            }
            else
            {
                try
                {
                    var resp = await _localHttpClient.PostAsync($"playback/stop/{sessionId}", null);
                    return resp.IsSuccessStatusCode;
                }
                catch
                {
                    return false;
                }
            }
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
            _localHttpClient.Dispose();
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
