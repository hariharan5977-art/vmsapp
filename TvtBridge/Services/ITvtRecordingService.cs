using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TvtBridge.Models;
using DevSdkByCS;

namespace TvtBridge.Services
{
    /// <summary>
    /// Recording search, playback, and download service
    /// </summary>
    public interface ITvtRecordingService
    {
        Task<(bool Success, List<RecordingFileInfo> Files, string Message)> SearchRecordingsAsync(
            string sessionId, RecordingSearchRequest request);

        Task<(bool Success, string? PlaybackUrl, string Message)> GetPlaybackUrlAsync(
            string sessionId, int channelId, DateTime startTime, DateTime endTime);

        Task<(bool Success, string? DownloadUrl, string Message)> GetDownloadUrlAsync(
            string sessionId, string fileId, string outputFilename);

        Task<(bool Success, List<string> Dates, string Message)> GetRecordingDatesAsync(
            string sessionId, int channelId, DateTime month);
    }

    public class TvtRecordingService : ITvtRecordingService
    {
        private readonly ILogger<TvtRecordingService> _logger;
        private readonly ITvtDeviceService _deviceService;

        public TvtRecordingService(ILogger<TvtRecordingService> logger, ITvtDeviceService deviceService)
        {
            _logger = logger;
            _deviceService = deviceService;
        }

        public async Task<(bool Success, List<RecordingFileInfo> Files, string Message)> SearchRecordingsAsync(
            string sessionId, RecordingSearchRequest request)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _logger.LogInformation($"Searching recordings for channel {request.ChannelId} " +
                        $"from {request.StartTime:yyyy-MM-dd HH:mm:ss} to {request.EndTime:yyyy-MM-dd HH:mm:ss}");

                    if (request.StartTime >= request.EndTime)
                        return (false, new List<RecordingFileInfo>(), "StartTime must be before EndTime");

                    var session = _deviceService.GetSessionInfo(sessionId);
                    if (session == null)
                        return (false, new List<RecordingFileInfo>(), "Session not found");

                    var files = new List<RecordingFileInfo>();

                    int userId = (int)session.Handle;

                        // SDK expects 0-based channel
                        int channelIndex = request.ChannelId; 

                        _logger.LogInformation($"[SearchRecordings] Request ChannelId: {request.ChannelId} -> SDK ChannelIndex: {channelIndex}"); 

                        // Prepare DD_TIME with Year-1900 and WDay
                        var start = new DevSdkByCS.DD_TIME 
                        { 
                            year = (ushort)(request.StartTime.Year - 1900),
                            month = (byte)(request.StartTime.Month - 1), // Month 0-11
                            mday = (byte)request.StartTime.Day,
                            hour = (byte)request.StartTime.Hour,
                            minute = (byte)request.StartTime.Minute,
                            second = (byte)request.StartTime.Second,
                            wday = (byte)request.StartTime.DayOfWeek
                        };
                        var end = new DevSdkByCS.DD_TIME 
                        { 
                            year = (ushort)(request.EndTime.Year - 1900),
                            month = (byte)(request.EndTime.Month - 1), // Month 0-11
                            mday = (byte)request.EndTime.Day,
                            hour = (byte)request.EndTime.Hour,
                            minute = (byte)request.EndTime.Minute,
                            second = (byte)request.EndTime.Second,
                            wday = (byte)request.EndTime.DayOfWeek
                        };

                        _logger.LogInformation($"[SearchRecordings] Calling NET_SDK_FindFile(UserId={userId}, Ch={channelIndex})...");
                        _logger.LogInformation($"[SearchRecordings] Start: {request.StartTime} | End: {request.EndTime}");
                        
                        // Handle is Int64 (POINTERHANDLE)
                        long findHandle = DevSdkByCS.DevSdkHelper.NET_SDK_FindFile(userId, channelIndex, ref start, ref end);
                        
                        _logger.LogInformation($"[SearchRecordings] NET_SDK_FindFile returned handle: {findHandle}");

                        // Check validity: -1 is failure, 0 might be failure or valid? 
                        // Test showed -1 when parameters were wrong (or Year-1900 worked but returned -1 for empty channels).
                        // Test showed valid positive handle for Channel 2.
                        bool isValid = findHandle != -1 && findHandle != 0; 

                        if (isValid)
                        {
                            try
                            {
                                int count = 0;
                                while (count < 2000) // Safety limit
                                {
                                    var fileData = new DevSdkByCS.NET_SDK_REC_FILE();
                                    int ret = DevSdkByCS.DevSdkHelper.NET_SDK_FindNextFile(findHandle, ref fileData);
                                    
                                    // 85 = NET_SDK_FILE_SUCCESS. 0 might also be Success in some versions?
                                    if (ret == 85 || ret == 0)
                                    {
                                        int rYear = fileData.startTime.year;
                                        if (rYear < 1900) rYear += 1900;
                                        int rMonth = fileData.startTime.month + 1; // 0-based to 1-based
                                        
                                        int sYear = fileData.stopTime.year;
                                        if (sYear < 1900) sYear += 1900;
                                        int sMonth = fileData.stopTime.month + 1;

                                        try {
                                            var startTime = new DateTime(rYear, rMonth, fileData.startTime.mday, fileData.startTime.hour, fileData.startTime.minute, fileData.startTime.second);
                                            var endTime = new DateTime(sYear, sMonth, fileData.stopTime.mday, fileData.stopTime.hour, fileData.stopTime.minute, fileData.stopTime.second);
                                            
                                            string syntheticFileId = $"{request.ChannelId}_{startTime.Ticks}_{fileData.dwFileIndex}";
    
                                            var f = new RecordingFileInfo
                                            {
                                                FileId = syntheticFileId,
                                                ChannelId = request.ChannelId,
                                                StartTime = startTime,
                                                EndTime = endTime,
                                                FileSizeBytes = 0, 
                                                RecordingType = RecordingType.Schedule
                                            };
                                            files.Add(f);
                                        } catch (Exception e) {
                                            _logger.LogWarning($"Skipping invalid date in recording: {rYear}-{rMonth} ... Error: {e.Message}");
                                        }
                                        count++;
                                    }
                                    else
                                    {
                                        // Ret != 85 (e.g. 86 NOMOREFILE or 87)
                                        break; 
                                    }
                                }
                            }
                            finally
                            {
                                DevSdkByCS.DevSdkHelper.NET_SDK_FindClose(findHandle);
                            }
                        }
                        else
                        {
                             _logger.LogWarning($"NET_SDK_FindFile failed (Handle={findHandle}). Error: {DevSdkByCS.DevSdkHelper.NET_SDK_GetLastError()}");
                        }

                    if (files.Count == 0)
                    {
                         _logger.LogInformation("No recordings found via SDK.");
                    }

                    return (true, files, $"Found {files.Count} recording(s)");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"SearchRecordings exception: {ex.Message}");
                    return (false, new List<RecordingFileInfo>(), $"Error: {ex.Message}");
                }
            });
        }

        public async Task<(bool Success, string? PlaybackUrl, string Message)> GetPlaybackUrlAsync(
            string sessionId, int channelId, DateTime startTime, DateTime endTime)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _logger.LogInformation($"Getting playback URL for channel {channelId} " +
                        $"from {startTime:yyyy-MM-dd HH:mm:ss} to {endTime:yyyy-MM-dd HH:mm:ss}");

                    var session = _deviceService.GetSessionInfo(sessionId);
                    if (session == null)
                        return (false, string.Empty, "Session not found");

                    // Construct RTSP playback URL using TVT pattern
                    // rtsp://ip:554/Streaming/Channels/101?start=...&end=... ?
                    // Or rtsp://ip:port/rtsp/playback?channel=1&subtype=0&starttime=...&endtime=...
                    
                    // TVT typically supports: 
                    // rtsp://user:pwd@ip:port/rtsp/playback?channel=1&subtype=0&starttime=20230101120000&endtime=20230101130000
                    
                    string playbackUrl = "";
                    dynamic? handleObj = session.Handle;
                    string? username = session.Username;
                    // string? password = ... (we don't have password easily unless we store it. Fallback to admin:123456 or similar if needed in URL, or assume client handles auth if we pass user/pass in URL)
                    
                    int urlChannelId = channelId + 1; // 1-based
                    
                    string startStr = startTime.ToString("yyyyMMddHHmmss");
                    string endStr = endTime.ToString("yyyyMMddHHmmss");
                    
                    playbackUrl = $"rtsp://{session.IpAddress}:{session.Port}/rtsp/playback?channel={urlChannelId}&subtype=0&starttime={startStr}&endtime={endStr}";
                    
                    // Note: Authentication might be needed in the URL for some players (VLC, etc.)
                    // but browser-based players might handle it differently or we proxy.
                    // For now returning the standard URL.

                    return (true, playbackUrl, "Playback URL retrieved");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"GetPlaybackUrl exception: {ex.Message}");
                    return (false, string.Empty, $"Error: {ex.Message}");
                }
            });
        }

        public async Task<(bool Success, string? DownloadUrl, string Message)> GetDownloadUrlAsync(
            string sessionId, string fileId, string outputFilename)
        {
            // Placeholder: Download usually requires downloading to local disk via SDK `NET_SDK_GetFileByName`
            // and then serving it. Implementing direct download URL via SDK is hard if SDK doesn't support HTTP download.
            // We'll return a calculated URL that hypothetical backend endpoint (if we implemented one) would serve.
            return await Task.FromResult((true, (string?)null, "Download not implemented fully"));
        }

        public async Task<(bool Success, List<string> Dates, string Message)> GetRecordingDatesAsync(
            string sessionId, int channelId, DateTime month)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _logger.LogInformation($"[GetRecordingDates] Channel {channelId} for month {month:yyyy-MM}");

                    var session = _deviceService.GetSessionInfo(sessionId);
                    if (session == null)
                        return (false, new List<string>(), "Session not found");

                    int userId = (int)session.Handle;
                    int channelIndex = channelId; 

                    var foundDates = new List<string>();
                    var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
                    
                    for (int day = 1; day <= daysInMonth; day++)
                    {
                         var dateToCheck = new DateTime(month.Year, month.Month, day);
                         if (dateToCheck > DateTime.Now) continue;

                         bool hasRec = CheckDayForRecording(userId, channelIndex, dateToCheck);
                         if (hasRec) foundDates.Add(dateToCheck.ToString("yyyy-MM-dd"));
                    }

                    return (true, foundDates, $"Found {foundDates.Count} days");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"GetRecordingDates exception: {ex.Message}");
                    return (false, new List<string>(), $"Error: {ex.Message}");
                }
            });
        }

        private bool CheckDayForRecording(int userId, int channelIndex, DateTime date)
        {
            // Search 00:00:00 to 23:59:59
            var start = new DevSdkByCS.DD_TIME 
            { 
                year = (ushort)(date.Year - 1900),
                month = (byte)(date.Month - 1),
                mday = (byte)date.Day,
                hour = 0, minute = 0, second = 0, wday = (byte)date.DayOfWeek
            };
            var end = new DevSdkByCS.DD_TIME 
            { 
                year = (ushort)(date.Year - 1900),
                month = (byte)(date.Month - 1),
                mday = (byte)date.Day,
                hour = 23, minute = 59, second = 59, wday = (byte)date.DayOfWeek
            };

            long findHandle = DevSdkByCS.DevSdkHelper.NET_SDK_FindFile(userId, channelIndex, ref start, ref end);
            bool isValid = findHandle != -1 && findHandle != 0; 

            if (!isValid) return false;

            try 
            {
                var fileData = new DevSdkByCS.NET_SDK_REC_FILE();
                // Find JUST ONE file
                int ret = DevSdkByCS.DevSdkHelper.NET_SDK_FindNextFile(findHandle, ref fileData);
                if (ret == 85 || ret == 0) return true;
                return false;
            }
            finally
            {
                DevSdkByCS.DevSdkHelper.NET_SDK_FindClose(findHandle);
            }
        }
    }
}
