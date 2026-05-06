using System;
using System.Collections.Generic;

namespace Vms.Core.Models
{
    public class IpCameraOnvifProfile
    {
        public string Token { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string VideoCodec { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class IpCameraStreamInfo
    {
        public string RtspUri { get; set; } = string.Empty;
        public string Codec { get; set; } = "H.264";
        public string Protocol { get; set; } = "RTSP/TCP";
        public bool IsAuthSuccess { get; set; }
        public string? AuthError { get; set; }
        public long BytesReceived { get; set; }
        public double CurrentFps { get; set; }
    }

    public class IpCameraDeviceInfo
    {
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string FirmwareVersion { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public List<IpCameraOnvifProfile> Profiles { get; } = new();
    }
}
