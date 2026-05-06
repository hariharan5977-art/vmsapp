using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Vms.Core.Models;
using Vms.Core.Services;
using DevSdkByCS;

namespace Vms.SdkAdapter.Services
{
    public class PlaybackStreamService : Vms.Core.Services.IPlaybackService
    {
        private static readonly Dictionary<long, (GCHandle Channels, GCHandle Hwnds)> _pinnedHandles = new();
        private static readonly object _handleLock = new object();
        private static readonly System.Threading.SemaphoreSlim _searchLock = new System.Threading.SemaphoreSlim(1, 1);

        public List<RecordFile> SearchRecords(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            _searchLock.Wait();
            try { return SearchRecordsInternal(device, channel, start, end).OrderBy(f => f.StartTime).ToList(); }
            finally { _searchLock.Release(); }
        }

        private List<RecordFile> SearchRecordsInternal(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            var files = new List<RecordFile>();
            if (device == null || device.SdkSessionId <= 0) return files;

            DD_TIME startTime = DD_TIME.FromDateTime(start);
            DD_TIME stopTime = DD_TIME.FromDateTime(end);

            uint dwRecType = 0xFFFFFFFF; // DD_RECORD_TYPE_ALL
            try
            {
                long findHandle = DevSdkHelper.NET_SDK_FindEvent(device.SdkSessionId, channel, dwRecType, ref startTime, ref stopTime);
                if (findHandle > 0)
                {
                    try
                    {
                        var findData = new NET_SDK_REC_EVENT();
                        while (true)
                        {
                            int ret = DevSdkHelper.NET_SDK_FindNextEvent(findHandle, ref findData);
                            
                            // Loosened success check: Some NVRs return 0 (Success) instead of 85 (FileSuccess)
                            if (ret == (int)NET_SDK_ERROR.NET_SDK_FILE_SUCCESS || ret == (int)NET_SDK_ERROR.NET_SDK_SUCCESS)
                            {
                                // Strict Channel Validation: Prevent neighboring camera data from leaking into this timeline
                                if (findData.dwChannel != (uint)channel) continue;

                                files.Add(new RecordFile
                                {
                                    Channel = (int)findData.dwChannel,
                                    StartTime = findData.startTime.ToDateTime(),
                                    EndTime = findData.stopTime.ToDateTime(),
                                    RecordType = findData.dwRecType
                                });
                            }
                            else 
                            {
                                if (ret != (int)NET_SDK_ERROR.NET_SDK_NOMOREFILE)
                                    Debug.WriteLine($"[PlaybackSearch] Loop exit for CH {channel} with code: {ret}");
                                break;
                            }
                        }
                    }
                    finally { DevSdkHelper.NET_SDK_FindEventClose(findHandle); }
                }
                else {
                    Debug.WriteLine($"[PlaybackSearch] FindEvent failed for CH {channel}, handle: {findHandle}. Range: {start:HH:mm} - {end:HH:mm}");
                }
            }
            catch (Exception ex) { Debug.WriteLine($"[PlaybackSearch] CRITICAL ERROR CH {channel}: {ex.Message}"); }
            return files;
        }

        public string StartPlayback(DeviceInfo device, int channel, DateTime time, DateTime providedStopTime, IntPtr hwnd)
        {
            if (device == null || device.SdkSessionId <= 0 || hwnd == IntPtr.Zero) return string.Empty;

            try 
            {
                DD_TIME startTime = DD_TIME.FromDateTime(time < new DateTime(2000, 1, 1) ? DateTime.Now.AddHours(-1) : time);
                if (providedStopTime <= time) providedStopTime = time.AddMinutes(5);
                DD_TIME stopTime = DD_TIME.FromDateTime(providedStopTime);

                uint[] channelsArr = new uint[] { (uint)channel };
                IntPtr[] hwndsArr = new IntPtr[] { hwnd };
                
                // Pin these arrays for the ENTIRE duration of playback to prevent memory corruption in the SDK
                GCHandle hChannels = GCHandle.Alloc(channelsArr, GCHandleType.Pinned);
                GCHandle hHwnds = GCHandle.Alloc(hwndsArr, GCHandleType.Pinned);

                long playHandle = 0;
                try 
                {
                    playHandle = DevSdkHelper.NET_SDK_PlayBackByTimeEx(device.SdkSessionId, channelsArr, 1, ref startTime, ref stopTime, hwndsArr, false);
                    if (playHandle <= 0)
                        playHandle = DevSdkHelper.NET_SDK_PlayBackByTimeEx(device.SdkSessionId, channelsArr, 1, ref startTime, ref stopTime, hwndsArr, true);
                    
                    if (playHandle <= 0)
                        playHandle = DevSdkHelper.NET_SDK_PlayBackByTime(device.SdkSessionId, channelsArr, 1, ref startTime, ref stopTime, hwndsArr);
                }
                catch
                {
                    hChannels.Free(); hHwnds.Free();
                    throw;
                }

                if (playHandle > 0)
                {
                    lock (_handleLock) { _pinnedHandles[playHandle] = (hChannels, hHwnds); }

                    // Enable audio in background
                    Task.Run(async () =>
                    {
                        await Task.Delay(500);
                        lock (_handleLock) { if (!_pinnedHandles.ContainsKey(playHandle)) return; }
                        var safeOutBuf = new int[1];
                        if (DevSdkHelper.NET_SDK_PlayBackControl(playHandle, 7, 0, safeOutBuf))
                            DevSdkHelper.NET_SDK_PlayBackControl(playHandle, 9, 100, safeOutBuf);
                    });

                    return playHandle.ToString();
                }
                else
                {
                    hChannels.Free(); hHwnds.Free();
                }
            }
            catch (Exception ex) { Debug.WriteLine($"[PlaybackStart] {ex.Message}"); }
            return string.Empty;
        }

        public void StopPlayback(string sessionKey)
        {
            if (!long.TryParse(sessionKey, out long handle) || handle <= 0) return;
            try
            {
                var buf = new int[1];
                DevSdkHelper.NET_SDK_PlayBackControl(handle, 8, 0, buf);
                DevSdkHelper.NET_SDK_StopPlayBack(handle);
                
                lock (_handleLock)
                {
                    if (_pinnedHandles.TryGetValue(handle, out var pins))
                    {
                        pins.Channels.Free();
                        pins.Hwnds.Free();
                        _pinnedHandles.Remove(handle);
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine($"[PlaybackStop] {ex.Message}"); }
        }

        public void SetAudio(string sessionKey, bool enable, int volume = 100)
        {
            if (!long.TryParse(sessionKey, out long handle) || handle <= 0) return;
            var buf = new int[1];
            try
            {
                if (enable)
                {
                    DevSdkHelper.NET_SDK_PlayBackControl(handle, 7, 0, buf);
                    DevSdkHelper.NET_SDK_PlayBackControl(handle, 9, 0xFFFF, buf);
                }
                else
                {
                    DevSdkHelper.NET_SDK_PlayBackControl(handle, 8, 0, buf);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[PlaybackAudio] {ex.Message}");
            }
        }

        public bool CaptureSnapshot(string sessionKey, string filePath)
        {
            if (long.TryParse(sessionKey, out long handle) && handle > 0)
            {
                return DevSdkHelper.NET_SDK_CapturePicture(handle, filePath);
            }
            return false;
        }
    }
}
