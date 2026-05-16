using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Vms.Core.Models;
using Vms.Core.Services;
using Vms.Desktop.Services;

namespace Vms.Desktop.Wan
{
    public class RemotePlaybackService : IPlaybackService
    {
        private readonly ApiService _api;
        private readonly ConcurrentDictionary<string, WanLiveStreamer> _streamers = new();

        public RemotePlaybackService(ApiService api)
        {
            _api = api;
        }

        public List<RecordFile> SearchRecords(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            if (device == null || string.IsNullOrEmpty(device.Id)) return new List<RecordFile>();

            try
            {
                var dtos = _api.SearchPlaybackFilesAsync(device.Id, channel, start, end).GetAwaiter().GetResult();
                var results = new List<RecordFile>();
                foreach (var dto in dtos)
                {
                    results.Add(new RecordFile
                    {
                        StartTime = dto.StartTime,
                        EndTime = dto.EndTime,
                        Channel = dto.ChannelId,
                        FileName = dto.FileId ?? "",
                        FileSize = dto.FileSizeBytes,
                        RecordType = (uint)dto.RecordingType
                    });
                }
                return results;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemotePlayback] SearchRecords failed: {ex.Message}");
                return new List<RecordFile>();
            }
        }

        public string StartPlayback(DeviceInfo device, int channel, DateTime time, DateTime stopTime, IntPtr hwnd, int streamType = 0)
        {
            if (device == null || string.IsNullOrEmpty(device.Id) || hwnd == IntPtr.Zero) return string.Empty;

            string key = $"wan_pb_{Guid.NewGuid():N}";

            Task.Run(async () =>
            {
                try
                {
                    var streamInfo = await _api.StartPlaybackWebSocketAsync(device.Id, channel, time, stopTime, streamType);
                    if (streamInfo != null && !string.IsNullOrEmpty(streamInfo.WebSocketUrl))
                    {
                        var streamer = new WanLiveStreamer(streamInfo.WebSocketUrl, hwnd, msg => System.Diagnostics.Debug.WriteLine(msg));
                        _streamers[key] = streamer;
                        _streamers[key].Start();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[RemotePlayback] StartPlayback failed: {ex.Message}");
                }
            });

            return key;
        }

        public void StopPlayback(string sessionKey)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            if (_streamers.TryRemove(sessionKey, out var streamer))
            {
                streamer.Stop();
                streamer.Dispose();
            }
        }

        public void PausePlayback(string sessionKey, bool pause)
        {
            // For WebSocket streams, pause/resume can be handled if backend supports it via session ID.
            // Since WanLiveStreamer consumes continuous JPEG frames, pausing simply ignores/stops rendering or backend pauses.
            _ = Task.Run(() => _api.ControlPlayback(sessionKey, pause ? "pause" : "resume"));
        }

        public void SetAudio(string sessionKey, bool enable, int volume = 50)
        {
            // Remote playback audio control if relayed over WebSocket
        }

        public bool CaptureSnapshot(string sessionKey, string filePath)
        {
            // Handled via standard client screenshot or unsupported in thin-client WAN streaming mode
            return false;
        }

        public bool DownloadFile(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            // File downloading over WAN can be requested via backend bridge download endpoints
            return false;
        }
    }
}
