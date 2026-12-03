using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Vms.Core.Models;

namespace Vms.Core.Services
{
    public interface IIpCameraProbeService
    {
        Task<IpCameraDeviceInfo?> FetchDeviceInfoAsync(string ip, int port, string user, string pwd);
        Task<bool> ProbeOnvifAvailabilityAsync(string ip, int port);
    }

    public interface IOnvifProfileService
    {
        Task<List<IpCameraOnvifProfile>> GetProfilesAsync(string ip, int port, string user, string pwd);
        Task<string?> GetStreamUriAsync(string ip, int port, string profileToken, string user, string pwd);
        Task<bool> HasPtzServiceAsync(string ip, int port);
    }

    public interface IIpCameraLiveStreamService
    {
        Task<IpCameraStreamInfo?> StartLiveStreamAsync(string devId, string ip, int port, string user, string pwd, IntPtr hwnd);
        void StopLiveStream(string streamKey);
        Task<bool> ReconnectIfBrokenAsync(string streamKey);
    }

    public interface IDecoderService
    {
        Task<bool> InitializeAsync(IntPtr hwnd, string rtspUrl, string options = "");
        void Stop();
        long GetReceivedBytes();
        string GetDetectedCodec();
        double GetCurrentFps();
    }
}
