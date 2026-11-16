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
        private static readonly Dictionary<long, int> _handleChannels = new();
        private static readonly object _handleLock = new object();

        // Per-device search semaphores — different NVRs can be searched in parallel
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, System.Threading.SemaphoreSlim> _deviceSearchLocks = new();

        // ⚠️ CRITICAL: TVT native DLL is NOT thread-safe.
        // ALL SDK calls from ANY method must go through this lock.
        private static readonly object _sdkLock = new object();
        private readonly IDeviceService _deviceService;

        public PlaybackStreamService(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        public List<RecordFile> SearchRecords(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            if (device == null) return new List<RecordFile>();
            if (device.SdkSessionId <= 0)
            {
                device.SdkSessionId = -2;
                _deviceService.Login(device);
            }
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

            // Tier 1: Try NET_SDK_FindFile (Standard API proven robust on Bridge backend)
            try
            {
                long fileHandle;
                lock (_sdkLock) { fileHandle = DevSdkHelper.NET_SDK_FindFile(device.SdkSessionId, channel, ref startTime, ref stopTime); }

                if (fileHandle > 0)
                {
                    try
                    {
                        int rawCount = 0;
                        while (true)
                        {
                            var recFile = new NET_SDK_REC_FILE();
                            int ret;
                            lock (_sdkLock) { ret = DevSdkHelper.NET_SDK_FindNextFile(fileHandle, ref recFile); }

                            if (ret == (int)NET_SDK_ERROR.NET_SDK_FILE_SUCCESS || ret == (int)NET_SDK_ERROR.NET_SDK_SUCCESS)
                            {
                                rawCount++;
                                if (recFile.dwChannel != (uint)channel) continue;

                                files.Add(new RecordFile
                                {
                                    Channel = (int)recFile.dwChannel,
                                    StartTime = recFile.startTime.ToDateTime(),
                                    EndTime = recFile.stopTime.ToDateTime(),
                                    RecordType = recFile.dwRecType != 0 ? recFile.dwRecType : 2
                                });
                            }
                            else
                            {
                                break;
                            }
                        }
                        try { System.IO.File.AppendAllText(logPath, $"[Search_FindFile] END. Found {files.Count} files (raw: {rawCount})\n"); } catch { }
                    }
                    finally
                    {
                        lock (_sdkLock) { DevSdkHelper.NET_SDK_FindClose(fileHandle); }
                    }
                }
            }
            catch (Exception ex)
            {
                try { System.IO.File.AppendAllText(logPath, $"[Search_FindFile] EXCEPTION: {ex.Message}\n"); } catch { }
            }

            // Tier 2: Fallback to NET_SDK_FindEvent if FindFile returned 0 segments
            if (files.Count == 0)
            {
                try { System.IO.File.AppendAllText(logPath, $"[SDK_Search] FindFile yielded 0 results. Executing Fallback Tier 2: NET_SDK_FindEvent...\n"); } catch { }
                uint dwRecType = 0xFFFFFFFF;
                try
                {
                    long eventHandle;
                    lock (_sdkLock) { eventHandle = DevSdkHelper.NET_SDK_FindEvent(device.SdkSessionId, channel, dwRecType, ref startTime, ref stopTime); }

                    if (eventHandle > 0)
                    {
                        try
                        {
                            var findData = new NET_SDK_REC_EVENT();
                            int rawCount = 0;
                            while (true)
                            {
                                int ret;
                                lock (_sdkLock) { ret = DevSdkHelper.NET_SDK_FindNextEvent(eventHandle, ref findData); }

                                if (ret == (int)NET_SDK_ERROR.NET_SDK_FILE_SUCCESS || ret == (int)NET_SDK_ERROR.NET_SDK_SUCCESS)
                                {
                                    rawCount++;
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
                                    break;
                                }
                            }
                            try { System.IO.File.AppendAllText(logPath, $"[Search_FindEvent] END. Found {files.Count} events (raw: {rawCount})\n"); } catch { }
                        }
                        finally
                        {
                            lock (_sdkLock) { DevSdkHelper.NET_SDK_FindEventClose(eventHandle); }
                        }
                    }
                }
                catch (Exception ex)
                {
                    try { System.IO.File.AppendAllText(logPath, $"[Search_FindEvent] EXCEPTION: {ex.Message}\n"); } catch { }
                }
            }

            return files;
        }

        public string StartPlayback(DeviceInfo device, int channel, DateTime time, DateTime providedStopTime, IntPtr hwnd, int streamType = 0)
        {
            if (device == null || hwnd == IntPtr.Zero) return string.Empty;
            if (device.SdkSessionId <= 0)
            {
                device.SdkSessionId = -2;
                _deviceService.Login(device);
            }
            if (device.SdkSessionId <= 0) return string.Empty;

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
                    lock (_handleLock)
                    {
                        _pinnedHandles[playHandle] = (hChannels, hHwnds);
                        _handleChannels[playHandle] = channel;
                    }

                    // Mute on start — STOPAUDIO (cmd 8) confirmed to work for HWND-based playback.
                    var initBuf = new int[1];
                    lock (_sdkLock) { DevSdkHelper.NET_SDK_PlayBackControl(playHandle, 8, 0, initBuf); }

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
                System.Threading.Tasks.Task.Run(() =>
                {
                    try
                    {
                        lock (_sdkLock)
                        {
                            var stopBuf = new int[1];
                            DevSdkHelper.NET_SDK_PlayBackControl(handle, 8, 0, stopBuf); // mute before stop
                            DevSdkHelper.NET_SDK_StopPlayBack(handle);
                        }
                    }
                    catch { }
                });

                lock (_handleLock)
                {
                    if (_pinnedHandles.TryGetValue(handle, out var pins))
                    {
                        pins.Channels.Free();
                        pins.Hwnds.Free();
                        _pinnedHandles.Remove(handle);
                    }
                    _handleChannels.Remove(handle);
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
                        // CRITICAL: call NET_SDK_CloseSound() BEFORE cmd 7 (STARTAUDIO).
                        // The SDK uses an exclusive audio-bus model: only one handle can own
                        // the sound card at a time.  If a live handle currently owns it
                        // (via NET_SDK_OpenSound), cmd 7 activates the session-level audio
                        // bus and live audio bleeds through.  CloseSound() atomically
                        // releases the live handle's exclusive hold BEFORE playback takes
                        // it — zero race window, zero bleed.
                        DevSdkHelper.NET_SDK_CloseSound();
                        DevSdkHelper.NET_SDK_PlayBackControl(handle, 7, 0, buf);      // STARTAUDIO — now exclusive to this playback handle
                        DevSdkHelper.NET_SDK_PlayBackControl(handle, 9, 0xFFFF, buf); // AUDIOVOLUME — full volume
                    }
                    else
                    {
                        DevSdkHelper.NET_SDK_PlayBackControl(handle, 8, 0, buf); // STOPAUDIO
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine($"[PlaybackAudio] {ex.Message}"); }
        }

        public bool CaptureSnapshot(string sessionKey, string filePath)
        {
            if (long.TryParse(sessionKey, out long handle) && handle > 0)
            {
                int channel = 0;
                lock (_handleLock)
                {
                    _handleChannels.TryGetValue(handle, out channel);
                }

                lock (_sdkLock)
                {
                    bool success = DevSdkHelper.NET_SDK_PlayBackCaptureFile(handle, channel, filePath);
                    if (!success)
                    {
                        success = DevSdkHelper.NET_SDK_CapturePicture(handle, filePath);
                    }
                    return success;
                }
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
