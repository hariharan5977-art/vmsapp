using System;
using System.Collections.Generic;

namespace TvtBridge.Models
{
    public class NatAddResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public string? DeviceId { get; set; }
        public int ChannelCount { get; set; }
        public string DeviceType { get; set; } = "Unknown";
        public List<ChannelInfo> Channels { get; set; } = new();
    }
}
