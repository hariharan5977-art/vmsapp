using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Vms.Desktop
{
    public static class ServiceLocator
    {
        public static Vms.Core.Services.IDeviceService DeviceService { get; set; } = null!;
        public static Vms.Core.Services.IOnvifService OnvifService { get; set; } = null!;
        public static Vms.Core.Services.IIpCameraProbeService ProbeService { get; set; } = null!;
        public static Vms.Core.Services.ILiveService LiveService { get; set; } = null!;
        public static Vms.Core.Services.IPlaybackService PlaybackService { get; set; } = null!;
        public static Vms.Desktop.Services.ApiService ApiService { get; set; } = null!;
    }
}
