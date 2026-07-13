using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading.Tasks;
using Vms.Core.Models;
using Vms.Core.Services;
using Vms.Desktop.Services;

namespace Vms.Desktop.Wan
{
    public class RemotePlaybackService : IPlaybackService
    {
        private class StreamSession
        {
            public IntPtr Hwnd { get; }
            public WanLiveStreamer? Streamer { get; set; }
            public string? GatewaySessionId { get; set; }
            public bool IsCancelled { get; set; }

            public StreamSession(IntPtr hwnd)
            {
                Hwnd = hwnd;
            }
        }

        private readonly ApiService _api;
        private readonly ConcurrentDictionary<string, StreamSession> _sessions = new();

        public RemotePlaybackService(ApiService api)
        {
            _api = api;
        }

        private static bool IsSocketConnectable(string ip, int port)
        {
            if (string.IsNullOrEmpty(ip)) return false;
            if (ip == "localhost" || ip == "127.0.0.1") return true;

            try
            {
                using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                var result = socket.BeginConnect(ip, port, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(300); // 300ms timeout
                if (success)
                {
                    socket.EndConnect(result);
                    return true;
                }
            }
            catch {}
            return false;
        }

        private static bool IsRemoteP2pDevice(DeviceInfo device)
        {
            if (device == null)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(device.CloudId))
            {
                return true;
            }

            return !string.IsNullOrWhiteSpace(device.IpAddress) &&
                   device.IpAddress.IndexOf("p2p", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsDeviceReachable(DeviceInfo device)
        {
            if (device == null) return false;
            if (!string.IsNullOrEmpty(device.CloudId)) return true;
            if (string.IsNullOrEmpty(device.IpAddress)) return false;
            
            int port = device.Port;
            if (port <= 0 || port == 80 || port == 443)
            {
                port = 6036; // Default TVT SDK Port
            }

            if (IsSocketConnectable(device.IpAddress, port)) return true;
            if (port != 6036 && IsSocketConnectable(device.IpAddress, 6036)) return true;

            return false;
        }

        public List<RecordFile> SearchRecords(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            if (device == null || string.IsNullOrEmpty(device.Id)) return new List<RecordFile>();

            if (IsDeviceReachable(device))
            {
                try
                {
                    if (device.SdkSessionId <= 0)
                    {
                        device.SdkSessionId = -2; // Force local login
                    }
                    return Vms.Desktop.Entry.App.PlaybackService.SearchRecords(device, channel, start, end);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[RemotePlayback] Local SearchRecords fallback to remote due to: {ex.Message}");
                }
            }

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
            var session = new StreamSession(hwnd);
            _sessions[key] = session;

            if (IsDeviceReachable(device))
            {
                Task.Run(() =>
                {
                    try
                    {
                        if (device.SdkSessionId <= 0)
                        {
                            device.SdkSessionId = -2;
                        }
                        string localKey = Vms.Desktop.Entry.App.PlaybackService.StartPlayback(device, channel, time, stopTime, hwnd, streamType);
                        lock (session)
                        {
                            if (session.IsCancelled)
                            {
                                if (!string.IsNullOrEmpty(localKey))
                                {
                                    Vms.Desktop.Entry.App.PlaybackService.StopPlayback(localKey);
                                }
                                return;
                            }

                            if (!string.IsNullOrEmpty(localKey))
                            {
                                session.GatewaySessionId = "LOCAL:" + localKey;
                            }
                            else
                            {
                                _ = StartRemotePlaybackAsync(device, channel, time, stopTime, streamType, session);
                            }
                        }
                    }
                    catch
                    {
                        _ = StartRemotePlaybackAsync(device, channel, time, stopTime, streamType, session);
                    }
                });
            }
            else
            {
                _ = StartRemotePlaybackAsync(device, channel, time, stopTime, streamType, session);
            }

            return key;
        }

        private async Task StartRemotePlaybackAsync(DeviceInfo device, int channel, DateTime time, DateTime stopTime, int streamType, StreamSession session)
        {
            try
            {
                lock (session)
                {
                    if (session.IsCancelled) return;
                }

                var streamInfo = await _api.StartPlaybackWebSocketAsync(device.Id, channel, time, stopTime, streamType);
                
                lock (session)
                {
                    if (streamInfo != null)
                    {
                        session.GatewaySessionId = streamInfo.SessionId;
                    }

                    if (session.IsCancelled)
                    {
                        if (streamInfo != null && !string.IsNullOrEmpty(streamInfo.SessionId))
                        {
                            _ = _api.StopPlaybackStreamAsync(streamInfo.SessionId);
                        }
                        return;
                    }

                    if (streamInfo != null && !string.IsNullOrEmpty(streamInfo.WebSocketUrl))
                    {
                        var streamer = new WanLiveStreamer(streamInfo.WebSocketUrl, session.Hwnd, msg => System.Diagnostics.Debug.WriteLine(msg));
                        session.Streamer = streamer;
                        session.Streamer.Start();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RemotePlayback] StartPlayback remote connection failed: {ex.Message}");
            }
        }

        public void StopPlayback(string sessionKey)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            if (_sessions.TryRemove(sessionKey, out var session))
            {
                lock (session)
                {
                    session.IsCancelled = true;
                    if (session.Streamer != null)
                    {
                        session.Streamer.Stop();
                        session.Streamer.Dispose();
                    }
                    if (!string.IsNullOrEmpty(session.GatewaySessionId))
                    {
                        if (session.GatewaySessionId.StartsWith("LOCAL:"))
                        {
                            string localKey = session.GatewaySessionId.Substring(6);
                            Vms.Desktop.Entry.App.PlaybackService.StopPlayback(localKey);
                        }
                        else
                        {
                            _ = _api.StopPlaybackStreamAsync(session.GatewaySessionId);
                        }
                    }
                }
            }
        }

        public void PausePlayback(string sessionKey, bool pause)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            if (_sessions.TryGetValue(sessionKey, out var session))
            {
                lock (session)
                {
                    if (!string.IsNullOrEmpty(session.GatewaySessionId))
                    {
                        if (session.GatewaySessionId.StartsWith("LOCAL:"))
                        {
                            string localKey = session.GatewaySessionId.Substring(6);
                            Vms.Desktop.Entry.App.PlaybackService.PausePlayback(localKey, pause);
                        }
                        else
                        {
                            _ = Task.Run(() => _api.ControlPlayback(session.GatewaySessionId, pause ? "pause" : "resume"));
                        }
                    }
                }
            }
        }

        public void SetAudio(string sessionKey, bool enable, int volume = 50)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            if (_sessions.TryGetValue(sessionKey, out var session))
            {
                lock (session)
                {
                    if (!string.IsNullOrEmpty(session.GatewaySessionId))
                    {
                        if (session.GatewaySessionId.StartsWith("LOCAL:"))
                        {
                            string localKey = session.GatewaySessionId.Substring(6);
                            Vms.Desktop.Entry.App.PlaybackService.SetAudio(localKey, enable, volume);
                        }
                    }
                    if (session.Streamer != null)
                    {
                        session.Streamer.IsMuted = !enable;
                    }
                }
            }
        }

        public bool CaptureSnapshot(string sessionKey, string filePath)
        {
            if (string.IsNullOrEmpty(sessionKey)) return false;

            if (_sessions.TryGetValue(sessionKey, out var session))
            {
                lock (session)
                {
                    if (!string.IsNullOrEmpty(session.GatewaySessionId))
                    {
                        if (session.GatewaySessionId.StartsWith("LOCAL:"))
                        {
                            string localKey = session.GatewaySessionId.Substring(6);
                            return Vms.Desktop.Entry.App.PlaybackService.CaptureSnapshot(localKey, filePath);
                        }
                        else if (session.Streamer != null)
                        {
                            return session.Streamer.CaptureSnapshot(filePath);
                        }
                    }
                }
            }
            return false;
        }

        public bool DownloadFile(DeviceInfo device, int channel, DateTime start, DateTime end)
        {
            if (device == null || string.IsNullOrEmpty(device.Id)) return false;

            if (IsDeviceReachable(device))
            {
                try
                {
                    if (device.SdkSessionId <= 0)
                    {
                        device.SdkSessionId = -2;
                    }
                    return Vms.Desktop.Entry.App.PlaybackService.DownloadFile(device, channel, start, end);
                }
                catch {}
            }

            string downloadDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Downloads");
            if (!System.IO.Directory.Exists(downloadDir)) System.IO.Directory.CreateDirectory(downloadDir);
            
            string safeName = $"Clip_{channel}_{start:yyyyMMdd_HHmmss}.mp4";
            string fullPath = System.IO.Path.Combine(downloadDir, safeName);

            _ = Task.Run(async () =>
            {
                var (success, msg) = await _api.DownloadClipAsync(device.Id, channel, start, end, fullPath);
                if (!success) System.Diagnostics.Debug.WriteLine($"[RemotePlayback] Download failed: {msg}");
                else System.Diagnostics.Debug.WriteLine($"[RemotePlayback] Download succeeded: {msg}");
            });

            return true;
        }
    }
}
