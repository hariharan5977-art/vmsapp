using System;
using System.Collections.Generic;
using Vms.Core.Models;

namespace Vms.Core.Services
{
    public interface IDeviceService
    {
        bool InitSdk();
        void CleanupSdk();
        
        bool Login(DeviceInfo device);
        void Logout(DeviceInfo device);
        int GetActiveSessionId(string ip);
        
        List<ChannelInfo> GetChannels(DeviceInfo device);
        System.Threading.Tasks.Task<StorageInfo> GetStorageInfoAsync(DeviceInfo device);
        
        event Action<AlarmInfo> AlarmReceived;
    }

    public interface ILiveService
    {
        // Returns a handle/session key for the live stream
        string StartLive(DeviceInfo device, int channelIndex, StreamType streamType, IntPtr hwnd);
        void RequestStopLive(string sessionKey);
        void PtzControl(DeviceInfo device, int channelIndex, int command, int speed, bool stop);
        void PtzPreset(DeviceInfo device, int channelIndex, int command, int presetIndex);
        void SetAudio(string sessionKey, bool enable, int volume = 50);
        bool CaptureSnapshot(string sessionKey, string filePath);
        bool StartTalk(DeviceInfo device, int channelIndex);
        void StopTalk(DeviceInfo device);
    }

    public interface IPlaybackService
    {
        // Playback search and control
        List<RecordFile> SearchRecords(DeviceInfo device, int channel, DateTime start, DateTime end);
        string StartPlayback(DeviceInfo device, int channel, DateTime time, DateTime stopTime, IntPtr hwnd, int streamType = 0);
        void StopPlayback(string sessionKey);
        void PausePlayback(string sessionKey, bool pause);
        void SetAudio(string sessionKey, bool enable, int volume = 50);
        bool CaptureSnapshot(string sessionKey, string filePath);
        bool DownloadFile(DeviceInfo device, int channel, DateTime start, DateTime end);
    }

    public interface IOnvifService
    {
        System.Threading.Tasks.Task<bool> PtzControlAsync(DeviceInfo device, int channel, string command, int speed, bool stop);
        System.Threading.Tasks.Task<bool> PresetControlAsync(DeviceInfo device, int channel, string command, int presetIndex);
    }

    public interface IMediaEngine
    {
        // Internal engine control
    }
}
