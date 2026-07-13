using System.Net.Http.Json;

namespace VmsWanGateway.Adapters;

/// <summary>
/// Typed HttpClient wrapper for all calls to the local TvtBridge (localhost:5001).
/// VmsWanGateway NEVER talks to the TVT SDK or devices directly — only through this client.
/// </summary>
public class TvtBridgeClient
{
    private readonly HttpClient _http;
    private readonly ILogger<TvtBridgeClient> _logger;

    public TvtBridgeClient(HttpClient http, ILogger<TvtBridgeClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string path, CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.GetAsync(path, ct);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError("[Bridge] GET {path} HTTP error: {err}", path, ex.Message);
            return default;
        }
        catch (Exception ex)
        {
            _logger.LogError("[Bridge] GET {path} failed: {err}", path, ex.Message);
            return default;
        }
    }

    public async Task<T?> PostAsync<T>(string path, object body, CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.PostAsJsonAsync(path, body, ct);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError("[Bridge] POST {path} HTTP error: {err}", path, ex.Message);
            return default;
        }
        catch (Exception ex)
        {
            _logger.LogError("[Bridge] POST {path} failed: {err}", path, ex.Message);
            return default;
        }
    }

    /// <summary>Transparent proxy: returns raw HttpResponseMessage for streaming.</summary>
    public async Task<HttpResponseMessage> ProxyGetAsync(string path, CancellationToken ct = default)
    {
        try { return await _http.GetAsync(path, HttpCompletionOption.ResponseHeadersRead, ct); }
        catch (Exception ex)
        {
            _logger.LogError("[Bridge] ProxyGET {path} failed: {err}", path, ex.Message);
            return new HttpResponseMessage(System.Net.HttpStatusCode.BadGateway);
        }
    }

    /// <summary>Transparent proxy: returns raw HttpResponseMessage for streaming.</summary>
    public async Task<HttpResponseMessage> ProxyPostAsync(string path, HttpContent content, CancellationToken ct = default)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Post, path) { Content = content };
            return await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError("[Bridge] ProxyPOST {path} failed: {err}", path, ex.Message);
            return new HttpResponseMessage(System.Net.HttpStatusCode.BadGateway);
        }
    }

    /// <summary>Transparent proxy: returns raw HttpResponseMessage for streaming.</summary>
    public async Task<HttpResponseMessage> ProxyPutAsync(string path, HttpContent content, CancellationToken ct = default)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Put, path) { Content = content };
            return await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError("[Bridge] ProxyPUT {path} failed: {err}", path, ex.Message);
            return new HttpResponseMessage(System.Net.HttpStatusCode.BadGateway);
        }
    }

    /// <summary>Transparent proxy: returns raw HttpResponseMessage for streaming.</summary>
    public async Task<HttpResponseMessage> ProxyDeleteAsync(string path, CancellationToken ct = default)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Delete, path);
            return await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError("[Bridge] ProxyDELETE {path} failed: {err}", path, ex.Message);
            return new HttpResponseMessage(System.Net.HttpStatusCode.BadGateway);
        }
    }

    /// <summary>Check if TvtBridge is reachable.</summary>
    public async Task<bool> IsAliveAsync(CancellationToken ct = default)
    {
        try
        {
            var resp = await _http.GetAsync("/api/device/health", ct);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
