using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Vms.Core.Models;
using Vms.Core.Services;

namespace Vms.SdkAdapter.Services
{
    public class GenericOnvifService : IOnvifService
    {
        private static readonly HttpClient _httpClient;
        private static void LogToFile(string msg) {
            try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ptz_status.log"), $"[{DateTime.Now:HH:mm:ss}] {msg}\n"); } catch {}
        }
        private static readonly ConcurrentDictionary<string, (string? url, string? token, string? user, string? pwd)> _resolvedPTZ = new();
        private static readonly ConcurrentDictionary<string, byte[]> _xmlCache = new();

        static GenericOnvifService()
        {
            var handler = new HttpClientHandler { 
                UseProxy = false, 
                Proxy = null,
                AllowAutoRedirect = false 
            };
            _httpClient = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) };
#pragma warning disable SYSLIB0014
            System.Net.ServicePointManager.DefaultConnectionLimit = 64;
            System.Net.ServicePointManager.Expect100Continue = false;
#pragma warning restore SYSLIB0014
        }

        public async Task<bool> PtzControlAsync(DeviceInfo device, int channelIndex, string command, int speed, bool stop)
        {
            if (device == null || string.IsNullOrEmpty(device.IpAddress)) return false;

            string cacheKey = $"{device.IpAddress}_ptz";
            
            if (!_resolvedPTZ.TryGetValue(cacheKey, out var cache))
            {
                LogToFile($"[NEW] Probing IP: {device.IpAddress}");
                var result = await DiscoverDeviceAsync(device);
                if (string.IsNullOrEmpty(result.url)) {
                    LogToFile($"[FAIL] Could not find ONVIF for {device.IpAddress}");
                    return false;
                }
                _resolvedPTZ[cacheKey] = result;
                cache = result;
            }

            string requestKey = $"{cacheKey}_{command}_{speed}_{stop}";
            if (!_xmlCache.TryGetValue(requestKey, out byte[]? xmlBytes) || xmlBytes == null)
            {
                string soap = BuildPtzSoapRequest(cache.user ?? "", cache.pwd ?? "", command, speed, stop, cache.token ?? "");
                xmlBytes = Encoding.UTF8.GetBytes(soap);
                _xmlCache.TryAdd(requestKey, xmlBytes);
            }

            try
            {
                var content = new ByteArrayContent(xmlBytes);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/xml");

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                var response = await _httpClient.PostAsync(cache.url, content, cts.Token).ConfigureAwait(false);
                
                if (!response.IsSuccessStatusCode)
                {
                    string errContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    LogToFile($"[FAIL] {command} -> {device.IpAddress} ({cache.url}). HTTP {response.StatusCode}. Resp: {errContent.Substring(0, Math.Min(errContent.Length, 500))}");
                    return false;
                }

                LogToFile($"[OK] {command} (speed={speed}) -> {device.IpAddress}");
                return true;
            }
            catch (Exception ex)
            {
                LogToFile($"[ERROR] {command} -> {device.IpAddress}. Ex: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> PresetControlAsync(DeviceInfo device, int channelIndex, string command, int presetIndex)
        {
            if (device == null || string.IsNullOrEmpty(device.IpAddress)) return false;
            string cacheKey = $"{device.IpAddress}_ptz";
            
            if (!_resolvedPTZ.TryGetValue(cacheKey, out var cache))
            {
                var result = await DiscoverDeviceAsync(device);
                if (string.IsNullOrEmpty(result.url)) return false;
                _resolvedPTZ[cacheKey] = result;
                cache = result;
            }

            string soap = BuildPresetSoapRequest(cache.user ?? "", cache.pwd ?? "", command, presetIndex, cache.token ?? "");
            byte[] xmlBytes = Encoding.UTF8.GetBytes(soap);

            try
            {
                var content = new ByteArrayContent(xmlBytes);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/xml");
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                var response = await _httpClient.PostAsync(cache.url, content, cts.Token).ConfigureAwait(false);
                LogToFile($"[PRESET] {command} ({presetIndex}) -> {device.IpAddress}. Status: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                LogToFile($"[PRESET ERROR] {command} -> {device.IpAddress}. Ex: {ex.Message}");
                return false;
            }
        }

        private async Task<(string? url, string? token, string? user, string? pwd)> DiscoverDeviceAsync(DeviceInfo device)
        {
            // PROBING STRATEGY: Try known first, then common ONVIF ports
            var ports = new[] { device.Port, 80, 8000, 8899, 8080, 9008 }.Where(p => p > 0).Distinct().ToList();
            var users = new[] { device.Username, "admin" }.Where(u => !string.IsNullOrEmpty(u)).Distinct().ToList();
            var passwords = new[] { device.Password, "123456", "admin", "" }.Distinct().ToList();

            foreach (var p in ports)
            {
                foreach (var user in users)
                {
                    foreach (var pwd in passwords)
                    {
                        try
                        {
                            string devUrl = $"http://{device.IpAddress}:{p}/onvif/device_service";
                            LogToFile($"[DEBUG] Trying Discovery: {devUrl} (User={user})");
                            var caps = await GetPtzMetadata(devUrl, user, pwd);
                            
                            if (!string.IsNullOrEmpty(caps.ptzUrl)) 
                            {
                                string absPtz = caps.ptzUrl;
                                if (!absPtz.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                                {
                                    var uri = new Uri(devUrl);
                                    absPtz = $"{uri.Scheme}://{uri.Host}:{uri.Port}{caps.ptzUrl}";
                                }

                                string mediaUrl = caps.mediaUrl ?? "";
                                if (!string.IsNullOrEmpty(mediaUrl) && !mediaUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                                {
                                    var uri = new Uri(devUrl);
                                    mediaUrl = $"{uri.Scheme}://{uri.Host}:{uri.Port}{caps.mediaUrl}";
                                }
                                else if (string.IsNullOrEmpty(mediaUrl))
                                {
                                    mediaUrl = devUrl.Replace("device_service", "media_service");
                                }

                                LogToFile($"[DEBUG] Found PTZ={absPtz}, Media={mediaUrl}. Fetching Token...");
                                string? token = await GetProfileToken(mediaUrl, user, pwd);
                                if (!string.IsNullOrEmpty(token))
                                {
                                    LogToFile($"[FOUND] {device.IpAddress} (Port={p}) -> PTZ: {absPtz}, Token: {token}");
                                    return (absPtz, token, user, pwd);
                                }
                                else LogToFile($"[FAIL] No ProfileToken found at {mediaUrl}");
                            }
                        }
                        catch (Exception ex) { LogToFile($"[DEBUG] Prob Error: {ex.Message}"); }
                    }
                }
            }
            return (null, null, null, null);
        }

        private async Task<(string? ptzUrl, string? mediaUrl)> GetPtzMetadata(string devUrl, string user, string pwd)
        {
            try
            {
                string sec = BuildSecurityXml(user, pwd);
                string soap = @"<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tds=""http://www.onvif.org/ver10/device/wsdl""><s:Header>" + sec + @"</s:Header><s:Body><tds:GetCapabilities><tds:Category>All</tds:Category></tds:GetCapabilities></s:Body></s:Envelope>";

                var content = new StringContent(soap, Encoding.UTF8, "text/xml");
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                var resp = await _httpClient.PostAsync(devUrl, content, cts.Token).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode) {
                    if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized && pwd != "") LogToFile($"[DEBUG] Unauthorized {devUrl} with user={user}");
                    return (null, null);
                }

                string xml = await resp.Content.ReadAsStringAsync();
                
                // Namespace-agnostic matching for high compatibility
                string ptz = Regex.Match(xml, @"<[^>]*:PTZ>.*?<[^>]*:XAddr>(.*?)</[^>]*:XAddr>", RegexOptions.Singleline).Groups[1].Value.Trim();
                string media = Regex.Match(xml, @"<[^>]*:Media>.*?<[^>]*:XAddr>(.*?)</[^>]*:XAddr>", RegexOptions.Singleline).Groups[1].Value.Trim();
                
                if (string.IsNullOrEmpty(ptz)) LogToFile($"[DEBUG] Capabilities OK but no PTZ service in XML from {devUrl}");

                return (ptz, media);
            }
            catch { return (null, null); }
        }

        private async Task<string?> GetProfileToken(string mediaUrl, string user, string pwd)
        {
            try
            {
                string sec = BuildSecurityXml(user, pwd);
                string soap = @"<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:trt=""http://www.onvif.org/ver10/media/wsdl""><s:Header>" + sec + @"</s:Header><s:Body><trt:GetProfiles/></s:Body></s:Envelope>";

                var content = new StringContent(soap, Encoding.UTF8, "text/xml");
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                var resp = await _httpClient.PostAsync(mediaUrl, content, cts.Token).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode) return null;

                string xml = await resp.Content.ReadAsStringAsync();
                var match = Regex.Match(xml, @"token=""([^""]+)""");
                return match.Success ? match.Groups[1].Value : null;
            }
            catch { return null; }
        }

        private string BuildPtzSoapRequest(string user, string pwd, string command, int speed, bool stop, string token)
        {
            float velX = 0, velY = 0, velZ = 0;
            if (!stop)
            {
                switch (command)
                {
                    case "LEFT": velX = -1.0f; break;
                    case "RIGHT": velX = 1.0f; break;
                    case "UP": velY = 1.0f; break;
                    case "DOWN": velY = -1.0f; break;
                    case "ZOOM_IN": velZ = 1.0f; break;
                    case "ZOOM_OUT": velZ = -1.0f; break;
                    case "PTZ_UP_LEFT": velX = -1.0f; velY = 1.0f; break;
                    case "PTZ_UP_RIGHT": velX = 1.0f; velY = 1.0f; break;
                    case "PTZ_DOWN_LEFT": velX = -1.0f; velY = -1.0f; break;
                    case "PTZ_DOWN_RIGHT": velX = 1.0f; velY = -1.0f; break;
                }
                float finalSpeed = Math.Clamp(speed / 8.0f, 0.1f, 1.0f);
                velX *= finalSpeed; velY *= finalSpeed; velZ *= finalSpeed;
            }

            string securityXml = BuildSecurityXml(user, pwd);
            if (stop)
            {
                return $@"<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tptz=""http://www.onvif.org/ver20/ptz/wsdl""><s:Header>{securityXml}</s:Header><s:Body><tptz:Stop><tptz:ProfileToken>{token}</tptz:ProfileToken><tptz:PanTilt>true</tptz:PanTilt><tptz:Zoom>true</tptz:Zoom></tptz:Stop></s:Body></s:Envelope>";
            }

            string xStr = velX.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
            string yStr = velY.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
            string zStr = velZ.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tptz=""http://www.onvif.org/ver20/ptz/wsdl"" xmlns:tt=""http://www.onvif.org/ver10/schema""><s:Header>{securityXml}</s:Header><s:Body><tptz:ContinuousMove><tptz:ProfileToken>{token}</tptz:ProfileToken><tptz:Velocity><tt:PanTilt x=""{xStr}"" y=""{yStr}"" /><tt:Zoom x=""{zStr}"" /></tptz:Velocity></tptz:ContinuousMove></s:Body></s:Envelope>";
        }

        private string BuildPresetSoapRequest(string user, string pwd, string command, int presetIndex, string token)
        {
            string securityXml = BuildSecurityXml(user, pwd);
            string presetToken = (presetIndex + 1).ToString(); // Some devices use 1-based tokens
            
            string xmlAction = command switch
            {
                "GOTO_PRESET" => $@"<tptz:GotoPreset><tptz:ProfileToken>{token}</tptz:ProfileToken><tptz:PresetToken>{presetToken}</tptz:PresetToken></tptz:GotoPreset>",
                "SET_PRESET" => $@"<tptz:SetPreset><tptz:ProfileToken>{token}</tptz:ProfileToken><tptz:PresetToken>{presetToken}</tptz:PresetToken><tptz:PresetName>Preset {presetToken}</tptz:PresetName></tptz:SetPreset>",
                "CLR_PRESET" => $@"<tptz:RemovePreset><tptz:ProfileToken>{token}</tptz:ProfileToken><tptz:PresetToken>{presetToken}</tptz:PresetToken></tptz:RemovePreset>",
                _ => ""
            };

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tptz=""http://www.onvif.org/ver20/ptz/wsdl""><s:Header>{securityXml}</s:Header><s:Body>{xmlAction}</s:Body></s:Envelope>";
        }

        private string BuildSecurityXml(string user, string pwd)
        {
            string created = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture);
            byte[] nonceBytes = new byte[16];
            System.Security.Cryptography.RandomNumberGenerator.Fill(nonceBytes);
            string nonceBase64 = Convert.ToBase64String(nonceBytes);
            
            byte[] createdBytes = Encoding.UTF8.GetBytes(created);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(pwd);
            byte[] combined = new byte[nonceBytes.Length + createdBytes.Length + passwordBytes.Length];
            Buffer.BlockCopy(nonceBytes, 0, combined, 0, nonceBytes.Length);
            Buffer.BlockCopy(createdBytes, 0, combined, nonceBytes.Length, createdBytes.Length);
            Buffer.BlockCopy(passwordBytes, 0, combined, nonceBytes.Length + createdBytes.Length, passwordBytes.Length);
            
            string digest;
            using (var sha1 = System.Security.Cryptography.SHA1.Create()) { 
                digest = Convert.ToBase64String(sha1.ComputeHash(combined)); 
            }

            return @"<wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"" xmlns:wsu=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd""><wsse:UsernameToken><wsse:Username>" + user + @"</wsse:Username><wsse:Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest"">" + digest + @"</wsse:Password><wsse:Nonce EncodingType=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"">" + nonceBase64 + @"</wsse:Nonce><wsu:Created>" + created + @"</wsu:Created></wsse:UsernameToken></wsse:Security>";
        }
    }
}
