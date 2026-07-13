using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TvtBridge.Models;
using System.Runtime.InteropServices;
using DevSdkByCS;

namespace TvtBridge.Services
{
    public interface ITvtPlaybackService
    {
        Task<List<RecordingFileInfo>> FindFilesAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime);
        Task<(bool Success, List<RecordingFileInfo> Files, string Message)> SearchRecordingsAsync(string sessionId, RecordingSearchRequest request);
        Task<long> StartPlaybackAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, IntPtr hWnd);
        Task<long> StartPlaybackAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, IntPtr hWnd, int streamType);
        Task<long> StartPlaybackStreamAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime);
        Task<long> StartPlaybackStreamAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, int streamType);
        Task StopPlaybackAsync(long playbackHandle);
        Task<(bool Success, string Message)> ControlPlaybackAsync(long playbackHandle, string command, int speedOrPos);
        Task<(bool Success, string Message, string JobId)> DownloadClipAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, string fileName);
        Task<int> GetDownloadProgressAsync(string jobId);
        Task<string?> GetDownloadFilePathAsync(string jobId);
    }

    public class TvtPlaybackService : ITvtPlaybackService
    {
        private readonly ILogger<TvtPlaybackService> _logger;
        private readonly ITvtDeviceService _deviceService;
        private readonly ISdkSessionManager _sessionManager;
        private readonly IDeviceManager _deviceManager;
        private static readonly System.Threading.SemaphoreSlim _sdkLock = new(1, 1);
        // Keep callbacks alive to prevent GC

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<long, DevSdkByCS.PLAY_DATA_CALLBACK> _activeCallbacks = new();
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<long, GCHandle> _callbackPins = new();
        // Keep track of dummy windows created for headless playback
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<long, IntPtr> _activeWindows = new();
        

        
        // Caching for recording segments: Key = sessionId-channelId-date (YYYYMMDD)
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (DateTime CachedAt, List<RecordingFileInfo> Segments)> _recordingCache = new();
        private static readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(10);

        public TvtPlaybackService(ILogger<TvtPlaybackService> logger, ITvtDeviceService deviceService, ISdkSessionManager sessionManager, IDeviceManager deviceManager)
        {
            _logger = logger;
            _deviceService = deviceService;
            _sessionManager = sessionManager;
            _deviceManager = deviceManager;
        }

        public async Task<(bool Success, List<RecordingFileInfo> Files, string Message)> SearchRecordingsAsync(string sessionId, RecordingSearchRequest request)
        {
            // Adapt existing FindFilesAsync logic or wrap it
            try
            {
                var files = await FindFilesAsync(sessionId, request.ChannelId, request.StartTime, request.EndTime);
                // No mapping needed if types match now
                return (true, files, "");
            }
            catch (Exception ex)
            {
                return (false, new List<RecordingFileInfo>(), ex.Message);
            }
        }

        public async Task<List<RecordingFileInfo>> FindFilesAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime)
        {
            // Requirement 2.1: One-time recording query + cached segments
            string cacheKey = $"{sessionId}-{channelId}-{startTime:yyyyMMdd}";
            if (_recordingCache.TryGetValue(cacheKey, out var cached) && DateTime.Now - cached.CachedAt < _cacheDuration)
            {
                _logger.LogInformation($"[Playback] Using cached segments for {cacheKey}");
                return cached.Segments;
            }

            var files = await Task.Run(async () =>
            {
                var resultFiles = new List<RecordingFileInfo>();
                
                // Try to resolve handle via session manager
                int userId = -1;
                var device = _deviceManager.GetById(sessionId); // Assuming sessionId is deviceId here as per bridge convention
                if (device != null)
                {
                    var loginResult = await _sessionManager.LoginAsync(device);
                    if (loginResult.Success) userId = loginResult.Handle;
                }

                if (userId <= 0) 
                {
                    var session = _deviceService.GetSessionInfo(sessionId);
                    if (session != null) userId = (int)session.Handle;
                }

                if (userId <= 0)
                {
                    _logger.LogWarning($"FindFiles: Unable to resolve valid SDK login handle for SessionId/DeviceId={sessionId}");
                    return resultFiles;
                }

                var start = DateTimeToDdTime(startTime);
                var end = DateTimeToDdTime(endTime);

                _logger.LogInformation($"FindFiles: Searching Ch={channelId} Time={startTime:yyyy-MM-dd HH:mm:ss} - {endTime:yyyy-MM-dd HH:mm:ss}");
                _logger.LogInformation($"FindFiles: Serialized DD_TIME Start -> Year={start.year} (Absolute={start.year + 1900}), Month={start.month}, Day={start.mday}, Hour={start.hour}, Min={start.minute}, Sec={start.second}, TotalSec={start.nTotalseconds}");
                _logger.LogInformation($"FindFiles: Serialized DD_TIME End   -> Year={end.year} (Absolute={end.year + 1900}), Month={end.month}, Day={end.mday}, Hour={end.hour}, Min={end.minute}, Sec={end.second}, TotalSec={end.nTotalseconds}");

                await _sdkLock.WaitAsync();
                try
                {
                    long findHandle = DevSdkHelper.NET_SDK_FindFile((int)userId, channelId, ref start, ref end);
                    _logger.LogInformation($"FindFiles: SDK Request sent. Handle={findHandle}. Ch={channelId}");

                    if (findHandle <= 0) 
                    {
                        uint err = DevSdkHelper.NET_SDK_GetLastError();
                        _logger.LogWarning($"FindFiles: NVR returned <= 0 handle. NET_SDK_GetLastError() = {err} (0x{err:X}) for Ch={channelId}, UserId={userId}");
                        return resultFiles;
                    }

                    try
                    {
                        while (true)
                        {
                            var recFile = new NET_SDK_REC_FILE();
                            int ret = DevSdkHelper.NET_SDK_FindNextFile(findHandle, ref recFile);

                            if (ret == (int)NET_SDK_ERROR.NET_SDK_FILE_SUCCESS)
                            {
                                var st = DdTimeToDateTime(recFile.startTime);
                                var et = DdTimeToDateTime(recFile.stopTime);
                                _logger.LogDebug($"FindFiles: Found [{resultFiles.Count}] Start={st:HH:mm:ss} End={et:HH:mm:ss}");
                                resultFiles.Add(new RecordingFileInfo
                                {
                                    FileId = $"{recFile.dwChannel}_{st.Ticks}_{recFile.dwFileIndex}",
                                    ChannelId = (int)recFile.dwChannel,
                                    StartTime = st,
                                    EndTime = et,
                                    RecordingType = RecordingType.All
                                });
                            }
                            else 
                            {
                                uint nextErr = DevSdkHelper.NET_SDK_GetLastError();
                                _logger.LogInformation($"FindFiles: Search finished for Ch={channelId}. FindNextFile ret: {ret}, SDK LastError: {nextErr}. Total files found: {resultFiles.Count}");
                                break;
                            }
                        }
                    }
                    finally
                    {
                        DevSdkHelper.NET_SDK_FindClose(findHandle);
                    }
                }
                finally
                {
                    _sdkLock.Release();
                }

                return resultFiles;
            });

            if (files.Count > 0)
            {
                _recordingCache[cacheKey] = (DateTime.Now, files);
            }

            return files;
        }

        public async Task<long> StartPlaybackAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, IntPtr hWnd)
        {
            // Forward to new overload with default streamType 0 (Main)
            return await StartPlaybackAsync(sessionId, channelId, startTime, endTime, hWnd, 0);
        }

        public async Task<long> StartPlaybackAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, IntPtr hWnd, int streamType)
        {
            return await Task.Run(async () =>
           {
               // Try to resolve handle via session manager
               int userId = -1;
               string? deviceType = "";
               var device = _deviceManager.GetById(sessionId);
               if (device != null)
               {
                   var loginResult = await _sessionManager.LoginAsync(device);
                   if (loginResult.Success) 
                   {
                       userId = loginResult.Handle;
                       deviceType = device.Type;
                   }
               }

               if (userId <= 0)
               {
                   var session = _deviceService.GetSessionInfo(sessionId);
                   if (session != null) 
                   {
                       userId = (int)session.Handle;
                       deviceType = session.DeviceType;
                   }
               }

               if (userId <= 0) return -1L;


               var start = DateTimeToDdTime(startTime);
               var end = DateTimeToDdTime(endTime);

               // Requirement 1.1: Logical Channel ID formula for standalone IP cameras
               // $ID = (Camera * 100) + Stream$ (Stream 1 = Main, 2 = Sub)
               int logicalChannel = channelId;
               if (!string.IsNullOrEmpty(deviceType) && deviceType.Contains("camera", StringComparison.OrdinalIgnoreCase))
               {
                   logicalChannel = (1 * 100) + (streamType == 0 ? 1 : 2);
                   _logger.LogInformation($"[LogicalChannel] Standalone IP Camera detected. Remapping CH {channelId} -> {logicalChannel}");
               }

               uint[] channels = new uint[] { (uint)logicalChannel };
               
               // DEBUG: Log struct values to verify correctness
               _logger.LogInformation($"[SDK-DEBUG] StartTime: Y={start.year} M={start.month} D={start.mday} H={start.hour} m={start.minute} s={start.second}");
               _logger.LogInformation($"[SDK-DEBUG] EndTime:   Y={end.year} M={end.month} D={end.mday} H={end.hour} m={end.minute} s={end.second}");
               _logger.LogInformation($"[SDK-DEBUG] ChannelId: {channelId} (UInt: {channels[0]})");

               // Use provided window handle. If Zero, SDK might expect callbacks for data.
               IntPtr targetWnd = hWnd;
               if (targetWnd == IntPtr.Zero)
               {
                   _logger.LogInformation($"StartPlayback: Using IntPtr.Zero (No Window) for playback request. StreamType={streamType}");
               }

               IntPtr[] hwnds = new IntPtr[] { targetWnd };

               _logger.LogInformation($"StartPlayback: {startTime} - {endTime} (hWnd={targetWnd}) Type={streamType}");

               // Use NET_SDK_PlayBackByTimeEx with proper stream type support
               // Parameter: bool firstStream - true = Main stream (0), false = Sub stream (1)
               long handle = 0;
               
               _sdkLock.Wait();
               try
               {
                   bool useMainStream = (streamType == 0); // 0 = Main, 1 = Sub
                   handle = DevSdkHelper.NET_SDK_PlayBackByTimeEx(
                       userId,
                       channels,
                       1, // channel count
                       ref start,
                       ref end,
                       hwnds,
                       useMainStream // true = main stream, false = sub stream
                   );
                   _logger.LogInformation($"StartPlayback: Using NET_SDK_PlayBackByTimeEx with {(useMainStream ? "Main" : "Sub")} stream. Handle={handle}");
               }
               catch (Exception ex)
               {
                   _logger.LogError($"PlayBackByTimeEx failed with exception: {ex.Message}");
                   return -1L;
               }
               finally
               {
                   _sdkLock.Release();
               }

               if (handle <= 0)
               {
                   uint err = DevSdkHelper.NET_SDK_GetLastError();
                   _logger.LogError($"StartPlayback failed. Handle={handle}, ErrorCode={err} (0x{err:X})");
                   return -1L;
               }


               return handle;
           });
        }

        public async Task<long> StartPlaybackStreamAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime)
        {
             return await StartPlaybackStreamAsync(sessionId, channelId, startTime, endTime, 0); // Default to Main
        }

        public async Task<long> StartPlaybackStreamAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, int streamType)
        {
             return await Task.Run(() =>
            {
                // Start playback with stream type selection
                long handle = StartPlaybackAsync(sessionId, channelId, startTime, endTime, IntPtr.Zero, streamType).Result;

                // Fallback Logic: If Main/Sub fails with "Invalid Parameter" (likely stream not found), try the other one.
                if (handle <= 0)
                {
                    int altStreamType = (streamType == 0) ? 1 : 0;
                    _logger.LogWarning($"[Playback] Initial stream type {streamType} failed. Retrying with type {altStreamType}...");
                    handle = StartPlaybackAsync(sessionId, channelId, startTime, endTime, IntPtr.Zero, altStreamType).Result;
                }

                if (handle > 0)
                {
                    DevSdkByCS.PLAY_DATA_CALLBACK cb = (long lLiveHandle, DevSdkByCS.NET_SDK_FRAME_INFO frameInfo, IntPtr pBuffer, IntPtr pUser) =>
                    {
                        try
                        {
                            if (pBuffer == IntPtr.Zero || frameInfo.length <= 0) return;

                            if (frameInfo.frameType == 2) // Audio
                            {
                                byte[] rawAudio = new byte[frameInfo.length];
                                Marshal.Copy(pBuffer, rawAudio, 0, (int)frameInfo.length);
                                uint audioLen = (uint)rawAudio.Length;
                                byte[] wrapped = new byte[audioLen + 5];
                                wrapped[0] = 2; // Type 2
                                BitConverter.TryWriteBytes(wrapped.AsSpan(1, 4), audioLen);
                                Buffer.BlockCopy(rawAudio, 0, wrapped, 5, (int)audioLen);
                                TvtBridge.Middleware.StreamingWebSocketMiddleware.SendData(lLiveHandle, wrapped, wrapped.Length).Wait();
                                return;
                            }

                            if (frameInfo.frameType == 1) // Video
                            {
                                byte[] rawVideo = new byte[frameInfo.length];
                                Marshal.Copy(pBuffer, rawVideo, 0, (int)frameInfo.length);

                                int payOff = -1;
                                for (int i = 10; i < Math.Min(512, rawVideo.Length - 4); i++)
                                {
                                    if (rawVideo[i] == 0 && rawVideo[i + 1] == 0)
                                    {
                                        if (rawVideo[i + 2] == 1) { payOff = i; break; }
                                        if (rawVideo[i + 2] == 0 && rawVideo[i + 3] == 1) { payOff = i; break; }
                                    }
                                }

                                byte[] payload = payOff >= 0 ? rawVideo[payOff..] : rawVideo;
                                bool isH265 = false;
                                if (payOff >= 0)
                                {
                                    int scLen = (rawVideo[payOff + 2] == 1) ? 3 : 4;
                                    byte b1 = rawVideo[payOff + scLen];
                                    isH265 = (b1 >> 1) == 0x20 || (b1 >> 1) == 0x21 || (b1 >> 1) == 0x22 || b1 == 0x40;
                                }

                                 // Pure Raw Passthrough:
                                 // Package raw H.264/H.265 frame using the 9-byte header and send.
                                 // Width and height default to 640x360 for playback since we don't have frame metadata.
                                 // (The decoder will decode it to its native resolution regardless of what we specify).
                                 try
                                 {
                                     byte packetType = isH265 ? (byte)4 : (byte)1;
                                     byte[] wrapped = TvtLiveStreamService.BuildVideoPacket(packetType, 640, 360, payload);
                                     TvtBridge.Middleware.StreamingWebSocketMiddleware.SendData(lLiveHandle, wrapped, wrapped.Length).Wait();
                                 }
                                 catch (Exception ex)
                                 {
                                     _logger.LogError(ex, $"[Playback] Passthrough error on handle {lLiveHandle}: {ex.Message}");
                                 }
                            }
                        }
                        catch (Exception ex) { _logger.LogError(ex, "Playback Callback Error"); }
                    };

                    _activeCallbacks[handle] = cb;
                    // Requirement 2.1: Use GCHandle to pin the callback to prevent GC collection
                    GCHandle pin = GCHandle.Alloc(cb);
                    _callbackPins[handle] = pin;

                    DevSdkHelper.NET_SDK_SetPlayDataCallBack(handle, cb, IntPtr.Zero);
                    
                    try { DevSdkHelper.NET_SDK_OpenSound(handle); } catch {}
                    try {
                        int[] o = new int[1];
                        DevSdkHelper.NET_SDK_PlayBackControl(handle, (int)DevSdkByCS.NET_SDK_PLAYCTRL_TYPE.NET_SDK_PLAYCTRL_RESUME, 0, o);
                    } catch {}
                }

                return handle;
            });
        }

        public async Task StopPlaybackAsync(long playbackHandle)
        {
            await Task.Run(() =>
            {
                if (playbackHandle > 0)
                {
                    DevSdkHelper.NET_SDK_StopPlayBack(playbackHandle);
                    _activeCallbacks.TryRemove(playbackHandle, out _);
                    
                    if (_callbackPins.TryRemove(playbackHandle, out GCHandle pin))
                    {
                        if (pin.IsAllocated) pin.Free();
                    }

                    TvtBridge.Middleware.StreamingWebSocketMiddleware.ClearBuffer(playbackHandle);

                    /*
                    if (_activeWindows.TryRemove(playbackHandle, out IntPtr hwnd))
                    {
                        DevSdkHelper.DestroyWindow(hwnd);
                        _logger.LogInformation($"Destroyed dummy window {hwnd} for handle {playbackHandle}");
                    }
                    */

                    _logger.LogInformation($"Stopped playback handle {playbackHandle}");
                }
            });
        }

        public async Task<(bool Success, string Message)> ControlPlaybackAsync(long playbackHandle, string command, int speedOrPos)
        {
            return await Task.Run(() =>
            {
                if (playbackHandle <= 0) return (false, "Invalid handle");

                uint controlCode = 0;
                uint inValue = 0;

                switch (command.ToLower())
                {
                    case "pause":
                        controlCode = (uint)DevSdkByCS.NET_SDK_PLAYCTRL_TYPE.NET_SDK_PLAYCTRL_PAUSE;
                        break;
                    case "resume":
                        controlCode = (uint)DevSdkByCS.NET_SDK_PLAYCTRL_TYPE.NET_SDK_PLAYCTRL_RESUME;
                        break;
                    case "fast":
                        controlCode = (uint)DevSdkByCS.NET_SDK_PLAYCTRL_TYPE.NET_SDK_PLAYCTRL_FF;
                        inValue = (uint)speedOrPos; // enum value from NET_SDK_RPB_SPEED
                        break;
                    case "slow":
                        controlCode = (uint)DevSdkByCS.NET_SDK_PLAYCTRL_TYPE.NET_SDK_PLAYCTRL_REW;
                        inValue = (uint)speedOrPos; // enum value
                        break;
                    case "seek":
                        // Requirement 2.2: Keyframe-aligned seek strategy
                        // Some SDKs are faster if we jump to nearest previous keyframe.
                        // For NVMS/TVT, SETPOS usually target specific second.
                        controlCode = (uint)DevSdkByCS.NET_SDK_PLAYCTRL_TYPE.NET_SDK_PLAYCTRL_SETPOS;
                        inValue = (uint)speedOrPos; // absolute time (epoch seconds)
                        break;
                    default:
                        return (false, $"Unknown command: {command}");
                }

                int[] outVal = new int[1];
                bool res = DevSdkHelper.NET_SDK_PlayBackControl(playbackHandle, (int)controlCode, (int)inValue, outVal);

                if (res) return (true, "Success");
                return (false, "SDK call failed");
            });
        }

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (long Handle, string FilePath)> _activeDownloads = new();

        public async Task<(bool Success, string Message, string JobId)> DownloadClipAsync(string sessionId, int channelId, DateTime startTime, DateTime endTime, string fileName)
        {
            return await Task.Run(() =>
            {
                var session = _deviceService.GetSessionInfo(sessionId);
                if (session == null) return (false, "Invalid session", "");

                int userId = (int)session.Handle;
                var start = DateTimeToDdTime(startTime);
                var end = DateTimeToDdTime(endTime);

                _logger.LogInformation($"[ClipExport] Requested Download: {startTime:HH:mm:ss} - {endTime:HH:mm:ss} to {fileName}");

                // Strategy: Use NET_SDK_GetFileByTime to download the specific period
                // We'll save it to a relative path in the app directory for now
                long downloadHandle = DevSdkHelper.NET_SDK_GetFileByTime(userId, channelId, ref start, ref end, fileName);

                if (downloadHandle > 0)
                {
                    string jobId = Guid.NewGuid().ToString("N");
                    _activeDownloads[jobId] = (downloadHandle, fileName);
                    _logger.LogInformation($"[ClipExport] Download started successfully. Handle={downloadHandle}, JobId={jobId}");
                    // We'll return success and let the bridge monitor the progress in the background if needed
                    return (true, "Download started accurately. Please check the Downloads folder in a moment.", jobId);
                }

                uint err = DevSdkHelper.NET_SDK_GetLastError();
                _logger.LogError($"[ClipExport] SDK Download call failed. Error: {err}");
                return (false, $"Download failed at NVR Level. Error: {err}", "");
            });
        }

        public Task<int> GetDownloadProgressAsync(string jobId)
        {
            if (_activeDownloads.TryGetValue(jobId, out var jobInfo))
            {
                int progress = DevSdkHelper.NET_SDK_GetDownloadPos((int)jobInfo.Handle);
                
                // If 100 or error, we might want to stop the download handle, but usually SDK automatically closes it or we need to close it.
                // DevSdkHelper.NET_SDK_StopGetFile((int)jobInfo.Handle); 
                // Wait, it returns 100 when done, or -1 for error.
                if (progress >= 100 || progress < 0)
                {
                    DevSdkHelper.NET_SDK_StopGetFile((int)jobInfo.Handle);
                }
                return Task.FromResult(progress);
            }
            return Task.FromResult(-1);
        }

        public Task<string?> GetDownloadFilePathAsync(string jobId)
        {
            if (_activeDownloads.TryGetValue(jobId, out var jobInfo))
            {
                return Task.FromResult<string?>(jobInfo.FilePath);
            }
            return Task.FromResult<string?>(null);
        }

        // Helpers
        private DD_TIME DateTimeToDdTime(DateTime dt)
        {
            // Calculate Unix timestamp (Total seconds since 1970-01-01)
            long unixTime = ((DateTimeOffset)dt).ToUnixTimeSeconds();

            return new DD_TIME
            {
                year = (ushort)(dt.Year - 1900),
                month = (byte)(dt.Month - 1),
                mday = (byte)dt.Day,
                hour = (byte)dt.Hour,
                minute = (byte)dt.Minute,
                second = (byte)dt.Second,
                wday = (byte)dt.DayOfWeek,
                nTotalseconds = (int)unixTime
            };
        }

        private DateTime DdTimeToDateTime(DD_TIME dt)
        {
            try
            {
                return new DateTime(dt.year + 1900, dt.month + 1, (int)dt.mday, (int)dt.hour, (int)dt.minute, (int)dt.second);
            }
            catch { return DateTime.MinValue; }
        }
    }
}
