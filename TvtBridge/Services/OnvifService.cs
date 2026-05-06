using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace TvtBridge.Services
{
    public interface IOnvifService
    {
        Task<bool> PtzControlAsync(string ip, string user, string pwd, string command, int speed, bool stop);
    }

    public class OnvifService : IOnvifService
    {
        private readonly ILogger<OnvifService> _logger;
        private static readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
        private static readonly ConcurrentDictionary<string, (string ptzUrl, string token, string pwd, string user)> _resolvedPTZ = new();

        public OnvifService(ILogger<OnvifService> logger)
        {
            _logger = logger;
        }

        public async Task<bool> PtzControlAsync(string ip, string user, string pwd, string command, int speed, bool stop)
        {
            try
            {
                string cacheKey = $"{ip}_ptz";
                if (_resolvedPTZ.TryGetValue(cacheKey, out var cache) && !stop)
                {
                    if (await SendPtzMove(cache.user, cache.pwd, cache.ptzUrl, cache.token, command, speed, stop))
                        return true;
                }

                // Exhaustive Probe
                int[] ports = { 80, 8080, 8899, 8000, 8001, 8081, 6036, 5000 };
                string[] users = { user, "admin", "Admin", "superadmin", "root" };
                string[] passwords = { pwd, "123456", "admin123", "admin", "12345", "888888", "666666" };
                
                foreach (var p in ports)
                {
                    foreach (var u in users)
                    {
                        if (string.IsNullOrEmpty(u)) continue;
                        foreach (var w in passwords)
                        {
                            if (string.IsNullOrEmpty(w)) continue;

                            string baseUrl = $"http://{ip}:{p}/onvif/device_service";
                            var (ptzUrl, token) = await GetPtzMetadata(baseUrl, u, w);
                            
                            if (ptzUrl != null && token != null)
                            {
                                if (await SendPtzMove(u, w, ptzUrl, token, command, speed, stop))
                                {
                                    if (!stop) _resolvedPTZ[cacheKey] = (ptzUrl, token, w, u);
                                    _logger.LogInformation($"[ONVIF] DISCOVERED: {ip} on port {p} user={u} pwd={w} token={token}");
                                    return true;
                                }
                            }
                            
                            // Static Failsafe
                            string[] staticPtzUrls = { 
                                $"http://{ip}:{p}/onvif/ptz_service",
                                $"http://{ip}:{p}/onvif/ptz",
                                $"http://{ip}:{p}/ptz"
                            };
                            string[] staticTokens = { "Profile_1", "Profile0", "token-0", "Profile1", "000" };
                            
                            foreach (var sUrl in staticPtzUrls)
                            {
                                foreach (var sTok in staticTokens)
                                {
                                    if (await SendPtzMove(u, w, sUrl, sTok, command, speed, stop))
                                    {
                                        if (!stop) _resolvedPTZ[cacheKey] = (sUrl, sTok, w, u);
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[ONVIF] Probe error: {ex.Message}");
                return false;
            }
        }

        private async Task<(string? ptzUrl, string? token)> GetPtzMetadata(string devUrl, string user, string pwd)
        {
            try
            {
                string created = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                string nonce = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                string soap = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tds=""http://www.onvif.org/ver10/device/wsdl"">
                    <s:Header>
                        <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                            <wsse:UsernameToken>
                                <wsse:Username>{user}</wsse:Username>
                                <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText"">{pwd}</wsse:Password>
                                <wsse:Nonce>{nonce}</wsse:Nonce>
                                <Created xmlns=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">{created}</Created>
                            </wsse:UsernameToken>
                        </wsse:Security>
                    </s:Header>
                    <s:Body><tds:GetCapabilities><tds:Category>All</tds:Category></tds:GetCapabilities></s:Body>
                </s:Envelope>";

                using (var req = new HttpRequestMessage(HttpMethod.Post, devUrl))
                {
                    req.Content = new StringContent(soap, Encoding.UTF8, "text/xml");
                    var resp = await _httpClient.SendAsync(req);
                    if (!resp.IsSuccessStatusCode) return (null, null);

                    string xml = await resp.Content.ReadAsStringAsync();
                    var ptzUrlMatch = Regex.Match(xml, @"<[^>]*XAddr[^>]*>(http://[^<]*ptz[^<]*)</[^>]*XAddr[^>]*>");
                    string? ptzUrl = ptzUrlMatch.Success ? ptzUrlMatch.Groups[1].Value : null;
                    if (ptzUrl != null) return (ptzUrl, "Profile_1"); 
                }
            }
            catch { }
            return (null, null);
        }

        private async Task<bool> SendPtzMove(string user, string pwd, string url, string token, string command, int speed, bool stop)
        {
            try
            {
                string xml = BuildPtzSoapRequest(user, pwd, command, speed, stop, token);
                using (var req = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    req.Content = new StringContent(xml, Encoding.UTF8, "text/xml");
                    string action = stop ? "http://www.onvif.org/ver20/ptz/wsdl/Stop" : "http://www.onvif.org/ver20/ptz/wsdl/ContinuousMove";
                    req.Content.Headers.Add("SOAPAction", $"\"{action}\"");
                    
                    var authBytes = Encoding.ASCII.GetBytes($"{user}:{pwd}");
                    req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));

                    var resp = await _httpClient.SendAsync(req);
                    return resp.IsSuccessStatusCode;
                }
            }
            catch { }
            return false;
        }

        private string BuildPtzSoapRequest(string user, string pwd, string command, int speed, bool stop, string token)
        {
            float velX = 0, velY = 0, velZ = 0;
            if (!stop)
            {
                switch (command.ToUpper())
                {
                    case "LEFT": velX = -1.0f; break;
                    case "RIGHT": velX = 1.0f; break;
                    case "UP": velY = 1.0f; break;
                    case "DOWN": velY = -1.0f; break;
                    case "ZOOMIN": velZ = 1.0f; break;
                    case "ZOOMOUT": velZ = -1.0f; break;
                }
                float finalSpeed = speed / 7.0f;
                velX *= finalSpeed; velY *= finalSpeed; velZ *= finalSpeed;
            }

            string created = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
            string nonce = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            string soapEnv = "http://schemas.xmlsoap.org/soap/envelope/";
            
            string securityXml = $@"
                <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"" 
                               xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">
                    <wsse:UsernameToken>
                        <wsse:Username>{user}</wsse:Username>
                        <wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText"">{pwd}</wsse:Password>
                        <wsse:Nonce EncodingType=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"">{nonce}</wsse:Nonce>
                        <wsu:Created>{created}</wsu:Created>
                    </wsse:UsernameToken>
                </wsse:Security>";

            if (stop)
            {
                return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <s:Envelope xmlns:s=""{soapEnv}"" xmlns:tptz=""http://www.onvif.org/ver20/ptz/wsdl"">
                    <s:Header>{securityXml}</s:Header>
                    <s:Body><tptz:Stop><tptz:ProfileToken>{token}</tptz:ProfileToken><tptz:PanTilt>true</tptz:PanTilt></tptz:Stop></s:Body>
                </s:Envelope>";
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
            <s:Envelope xmlns:s=""{soapEnv}"" 
                        xmlns:tptz=""http://www.onvif.org/ver20/ptz/wsdl"" 
                        xmlns:tt=""http://www.onvif.org/ver10/schema"">
                <s:Header>{securityXml}</s:Header>
                <s:Body>
                    <tptz:ContinuousMove>
                        <tptz:ProfileToken>{token}</tptz:ProfileToken>
                        <tptz:Velocity>
                            <tt:PanTilt x=""{velX.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)}"" y=""{velY.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)}"" />
                        </tptz:Velocity>
                    </tptz:ContinuousMove>
                </s:Body>
            </s:Envelope>";
        }
    }
}
