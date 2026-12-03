using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace Vms.Desktop.Avalonia.Services
{
    public class WanApiService
    {
        private readonly HttpClient _http;
        private string _baseUrl = "https://vms-wan-gateway.onrender.com";
        private string? _accessToken;

        public bool IsAuthenticated => !string.IsNullOrEmpty(_accessToken);
        public string BaseUrl => _baseUrl;

        public WanApiService()
        {
            _http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        }

        public void SetBaseUrl(string url)
        {
            if (!string.IsNullOrWhiteSpace(url))
            {
                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                {
                    url = "https://" + url;
                }
                _baseUrl = url.TrimEnd('/');
            }
        }

        public async Task<(bool Success, string Message, string? Token)> LoginAsync(string username, string password, CancellationToken ct = default)
        {
            try
            {
                var payload = new { Username = username, Password = password };
                var resp = await _http.PostAsJsonAsync($"{_baseUrl}/wan/auth/login", payload, ct);

                if (!resp.IsSuccessStatusCode)
                {
                    return (false, $"Login failed: HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}", null);
                }

                var json = await resp.Content.ReadFromJsonAsync<JsonNode>(cancellationToken: ct);
                var token = json?["accessToken"]?.ToString();
                if (string.IsNullOrEmpty(token))
                {
                    return (false, "Invalid response from gateway (missing accessToken)", null);
                }

                _accessToken = token;
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
                return (true, "Authentication successful", token);
            }
            catch (Exception ex)
            {
                return (false, $"Connection error: {ex.Message}", null);
            }
        }

        public async Task<List<JsonNode>> GetDeviceListAsync(CancellationToken ct = default)
        {
            try
            {
                var resp = await _http.GetAsync($"{_baseUrl}/wan/device/list", ct);
                if (resp.IsSuccessStatusCode)
                {
                    var data = await resp.Content.ReadFromJsonAsync<List<JsonNode>>(cancellationToken: ct);
                    return data ?? new List<JsonNode>();
                }
            }
            catch { }
            return new List<JsonNode>();
        }

        public async Task<List<JsonNode>> GetChannelsAsync(string deviceId, CancellationToken ct = default)
        {
            try
            {
                var resp = await _http.GetAsync($"{_baseUrl}/wan/device/{deviceId}/channels", ct);
                if (resp.IsSuccessStatusCode)
                {
                    var data = await resp.Content.ReadFromJsonAsync<List<JsonNode>>(cancellationToken: ct);
                    return data ?? new List<JsonNode>();
                }
            }
            catch { }
            return new List<JsonNode>();
        }

        public async Task<(bool Success, string? SessionId, string? WsUrl)> StartLiveStreamAsync(string deviceId, int channelId, CancellationToken ct = default)
        {
            try
            {
                var payload = new { DeviceId = deviceId, ChannelId = channelId, StreamType = 1, PreferRaw = true };
                var resp = await _http.PostAsJsonAsync($"{_baseUrl}/wan/stream/live/start", payload, ct);
                if (resp.IsSuccessStatusCode)
                {
                    var json = await resp.Content.ReadFromJsonAsync<JsonNode>(cancellationToken: ct);
                    var sessionId = json?["sessionId"]?.ToString();
                    var wsUrl = json?["wsUrl"]?.ToString();
                    return (true, sessionId, wsUrl);
                }
            }
            catch { }
            return (false, null, null);
        }

        public async Task StopLiveStreamAsync(string sessionId, CancellationToken ct = default)
        {
            try
            {
                await _http.PostAsync($"{_baseUrl}/wan/stream/live/stop/{sessionId}", null, ct);
            }
            catch { }
        }

        public async Task<bool> SendPtzCommandAsync(string deviceId, int channelId, string command, int speed = 4, CancellationToken ct = default)
        {
            try
            {
                var payload = new { DeviceId = deviceId, ChannelId = channelId, Command = command, Speed = speed, Action = "start" };
                var resp = await _http.PostAsJsonAsync($"{_baseUrl}/wan/ptz/control", payload, ct);
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }
}
