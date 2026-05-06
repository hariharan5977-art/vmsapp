// =============================================================================
// ⚠️  STABLE PIPELINE — DO NOT MODIFY WITHOUT RUNNING FULL PLAYBACK TESTS
//    NVR Recording Search (NET_SDK_FindEvent) + Playback (NET_SDK_PlayBackByTimeEx)
//    Channel isolation enforced — do NOT remove the channel validation guard
//    Last verified: Working — per-channel search + GCHandle pinning for stability
// =============================================================================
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

        // Per-device search semaphores — different NVRs can be searched in parallel
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, System.Threading.SemaphoreSlim> _deviceSearchLocks = new();

        // ⚠️ CRITICAL: TVT native DLL is NOT thread-safe.
        // ALL SDK calls from ANY method must go through this lock.
        private static readonly object _sdkLock = new object();

        public List<RecordFile> SearchRecords(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            var sem = _deviceSearchLocks.GetOrAdd(device.SdkSessionId, _ => new System.Threading.SemaphoreSlim(1, 1));
            sem.Wait();
            try { return SearchRecordsInternal(device, channel, start, end).OrderBy(f => f.StartTime).ToList(); }
            finally { sem.Release(); }
        }

        private List<RecordFile> SearchRecordsInternal(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            var files = new List<RecordFile>();
            if (device == null || device.SdkSessionId <= 0) return files;

            string logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_debug.log");
            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss.fff}] [SDK_Search] START: Dev={device.Name}, CH={channel}, Range={start:yyyy-MM-dd} to {end:yyyy-MM-dd}\n"); } catch { }

            DD_TIME startTime = DD_TIME.FromDateTime(start);
            DD_TIME stopTime = DD_TIME.FromDateTime(end);
            uint dwRecType = 0xFFFFFFFF;

            try
            {
                long findHandle;
                lock (_sdkLock) { findHandle = DevSdkHelper.NET_SDK_FindEvent(device.SdkSessionId, channel, dwRecType, ref startTime, ref stopTime); }

                if (findHandle > 0)
                {
                    try
                    {
                        var findData = new NET_SDK_REC_EVENT();
                        int rawCount = 0;
                        while (true)
                        {
                            int ret;
                            lock (_sdkLock) { ret = DevSdkHelper.NET_SDK_FindNextEvent(findHandle, ref findData); }

                            if (ret == (int)NET_SDK_ERROR.NET_SDK_FILE_SUCCESS || ret == (int)NET_SDK_ERROR.NET_SDK_SUCCESS)
                            {
                                rawCount++;
                                if (rawCount <= 20)
                                    try { System.IO.File.AppendAllText(logPath, $"  [SDK_Result] Row {rawCount}: CH={findData.dwChannel}, Start={findData.startTime.ToDateTime():HH:mm:ss}, Stop={findData.stopTime.ToDateTime():HH:mm:ss}, Type={findData.dwRecType:X}\n"); } catch { }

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
                                    try { System.IO.File.AppendAllText(logPath, $"[Search] Loop exit with code: {ret}\n"); } catch { }
                                break;
                            }
                        }
                        try { System.IO.File.AppendAllText(logPath, $"[Search] END. Found {files.Count} (raw: {rawCount})\n"); } catch { }
                    }
                    finally
                    {
                        lock (_sdkLock) { DevSdkHelper.NET_SDK_FindEventClose(findHandle); }
                    }
                }
                else
                {
                    try { System.IO.File.AppendAllText(logPath, $"[Search] FAILED. FindHandle={findHandle}\n"); } catch { }
                }
            }
            catch (Exception ex)
            {
                try { System.IO.File.AppendAllText(logPath, $"[SDK_Search] EXCEPTION: {ex.Message}\n"); } catch { }
            }
            return files;
        }

        public string StartPlayback(DeviceInfo device, int channel, DateTime time, DateTime providedStopTime, IntPtr hwnd, int streamType = 0)
        {
            if (device == null || device.SdkSessionId <= 0 || hwnd == IntPtr.Zero) return string.Empty;

            try
            {
                DD_TIME startTime = DD_TIME.FromDateTime(time < new DateTime(2000, 1, 1) ? DateTime.Now.AddHours(-1) : time);
                if (providedStopTime <= time) providedStopTime = time.AddMinutes(5);
                DD_TIME stopTime = DD_TIME.FromDateTime(providedStopTime);

                uint[] channelsArr = new uint[] { (uint)channel };
                IntPtr[] hwndsArr = new IntPtr[] { hwnd };

                GCHandle hChannels = GCHandle.Alloc(channelsArr, GCHandleType.Pinned);
                GCHandle hHwnds = GCHandle.Alloc(hwndsArr, GCHandleType.Pinned);

                long playHandle = 0;
                try
                {
                    bool isMain = (streamType == 0);
                    lock (_sdkLock)
                    {
                        playHandle = DevSdkHelper.NET_SDK_PlayBackByTimeEx(device.SdkSessionId, channelsArr, 1, ref startTime, ref stopTime, hwndsArr, isMain);
                        if (playHandle <= 0)
                            playHandle = DevSdkHelper.NET_SDK_PlayBackByTimeEx(device.SdkSessionId, channelsArr, 1, ref startTime, ref stopTime, hwndsArr, !isMain);
                        if (playHandle <= 0)
                            playHandle = DevSdkHelper.NET_SDK_PlayBackByTime(device.SdkSessionId, channelsArr, 1, ref startTime, ref stopTime, hwndsArr);
                    }
                }
                catch
                {
                    hChannels.Free(); hHwnds.Free();
                    throw;
                }

                if (playHandle > 0)
                {
                    lock (_handleLock) { _pinnedHandles[playHandle] = (hChannels, hHwnds); }

                    // Mute audio synchronously — no background race
                    var buf = new int[1];
                    lock (_sdkLock) { DevSdkHelper.NET_SDK_PlayBackControl(playHandle, 8, 0, buf); }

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
                lock (_sdkLock)
                {
                    var buf = new int[1];
                    DevSdkHelper.NET_SDK_PlayBackControl(handle, 8, 0, buf); // mute first
                    DevSdkHelper.NET_SDK_StopPlayBack(handle);
                }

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

        public void PausePlayback(string sessionKey, bool pause)
        {
            if (!long.TryParse(sessionKey, out long handle) || handle <= 0) return;
            try
            {
                var buf = new int[1];
                int cmd = pause ? 0 : 3; // 0=PAUSE, 3=RESUME
                lock (_sdkLock) { DevSdkHelper.NET_SDK_PlayBackControl(handle, cmd, 0, buf); }
            }
            catch (Exception ex) { Debug.WriteLine($"[PlaybackPause] {ex.Message}"); }
        }

        public void SetAudio(string sessionKey, bool enable, int volume = 100)
        {
            if (!long.TryParse(sessionKey, out long handle) || handle <= 0) return;
            var buf = new int[1];
            try
            {
                lock (_sdkLock)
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
            }
            catch (Exception ex) { Debug.WriteLine($"[PlaybackAudio] {ex.Message}"); }
        }

        public bool CaptureSnapshot(string sessionKey, string filePath)
        {
            if (long.TryParse(sessionKey, out long handle) && handle > 0)
            {
                lock (_sdkLock) { return DevSdkHelper.NET_SDK_CapturePicture(handle, filePath); }
            }
            return false;
        }

        public bool DownloadFile(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            if (device == null || device.SdkSessionId <= 0) return false;

            string folder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "VMS_Downloads");
            if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);

            string fileName = System.IO.Path.Combine(folder, $"Clip_{device.Name}_{channel}_{start:yyyyMMdd_HHmmss}.mp4");

            DD_TIME startTime = DD_TIME.FromDateTime(start);
            DD_TIME stopTime = DD_TIME.FromDateTime(end);

            long handle;
            lock (_sdkLock) { handle = DevSdkHelper.NET_SDK_GetFileByTime(device.SdkSessionId, (uint)channel, ref startTime, ref stopTime, fileName); }
            return handle > 0;
        }
    }
}
