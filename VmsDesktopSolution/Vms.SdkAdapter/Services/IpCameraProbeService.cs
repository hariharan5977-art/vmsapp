using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Vms.Core.Models;
using Vms.Core.Services;

namespace Vms.SdkAdapter.Services
{
    /// <summary>
    /// Implements ONVIF Discovery and basic device info fetching.
    /// Handles SOAP/XML for DeviceManagement service.
    /// </summary>
    public class IpCameraProbeService : IIpCameraProbeService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public async Task<IpCameraDeviceInfo?> FetchDeviceInfoAsync(string ip, int port, string user, string pwd)
        {
            try
            {
                string url = $"http://{ip}:{port}/onvif/device_service";
                string xml = @"<s:Envelope xmlns:s=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tds=""http://www.onvif.org/ver10/device/wsdl"">
                    <s:Body>
                        <tds:GetDeviceInformation />
                    </s:Body>
                </s:Envelope>";

                var response = await PostSoapAsync(url, xml, user, pwd);
                if (response == null) return null;

                XElement xdoc = XElement.Parse(response);
                XNamespace tds = "http://www.onvif.org/ver10/device/wsdl";

                var info = new IpCameraDeviceInfo
                {
                    Manufacturer = xdoc.Descendants(tds + "Manufacturer").FirstOrDefault()?.Value ?? "",
                    Model = xdoc.Descendants(tds + "Model").FirstOrDefault()?.Value ?? "",
                    FirmwareVersion = xdoc.Descendants(tds + "FirmwareVersion").FirstOrDefault()?.Value ?? "",
                    SerialNumber = xdoc.Descendants(tds + "SerialNumber").FirstOrDefault()?.Value ?? ""
                };
                
                return info;
            }
            catch { return null; }
        }

        public async Task<bool> ProbeOnvifAvailabilityAsync(string ip, int port)
        {
            try
            {
                using var tcp = new System.Net.Sockets.TcpClient();
                var task = tcp.ConnectAsync(ip, port);
                return await Task.WhenAny(task, Task.Delay(2000)) == task && tcp.Connected;
            }
            catch { return false; }
        }

        private async Task<string?> PostSoapAsync(string url, string xml, string user, string pwd)
        {
            try
            {
                var content = new StringContent(xml, Encoding.UTF8, "application/soap+xml");
                var authBytes = Encoding.ASCII.GetBytes($"{user}:{pwd}");
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));
                _httpClient.Timeout = TimeSpan.FromSeconds(3);

                var res = await _httpClient.PostAsync(url, content);
                if (!res.IsSuccessStatusCode) return null;
                return await res.Content.ReadAsStringAsync();
            }
            catch { return null; }
        }
    }
}
