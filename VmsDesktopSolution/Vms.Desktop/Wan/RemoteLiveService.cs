using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Vms.Core.Models;
using Vms.Core.Services;
using Vms.Desktop.Services;

namespace Vms.Desktop.Wan
{
    public class RemoteLiveService : ILiveService
    {
        private class StreamSession
        {
            public IntPtr Hwnd { get; }
            public WanLiveStreamer? Streamer { get; set; }
            public string? GatewaySessionId { get; set; }
            public bool IsCancelled { get; set; }
            public int ChannelIndex { get; set; }
            public StreamType CurrentStreamType { get; set; }
            public bool MainStreamFallbackAttempted { get; set; }
            public DeviceInfo? Device { get; set; }

            public StreamSession(IntPtr hwnd)
            {
                Hwnd = hwnd;
            }
        }

        private readonly ApiService _api;
        private readonly ConcurrentDictionary<string, StreamSession> _sessions = new();
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _deviceStartLocks = new();

        public RemoteLiveService(ApiService api)
        {
            _api = api;
        }

        private static string GetLogPath(string fileName)
        {
            try
            {
                string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string logDir = System.IO.Path.Combine(localApp, "VmsPro", "Logs");
                if (!System.IO.Directory.Exists(logDir))
                {
                    System.IO.Directory.CreateDirectory(logDir);
                }
                return System.IO.Path.Combine(logDir, fileName);
            }
            catch
            {
                return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            }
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
            if (IsRemoteP2pDevice(device)) return true;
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

        public string StartLive(DeviceInfo device, int channelIndex, StreamType streamType, IntPtr hwnd)
        {
            string key = $"wan_{Guid.NewGuid():N}";
            var session = new StreamSession(hwnd);
            session.Device = device;
            session.ChannelIndex = channelIndex;
            session.CurrentStreamType = streamType;
            _sessions[key] = session;

            bool isLocal = IsDeviceReachable(device);
            string logPath = GetLogPath("vms_login_debug.log");
            try { 
                System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] StartLive for {device.Name} (IP={device.IpAddress}, CloudId={device.CloudId}). Local Reachable: {isLocal}\n"); 
            } catch {}

            if (isLocal)
            {
                Task.Run(() =>
                {
                    try
                    {
                        if (device.SdkSessionId <= 0)
                        {
                            device.SdkSessionId = -2; // Force local SDK login
                        }
                        
                        string localKey = Vms.Desktop.Entry.App.LiveService.StartLive(device, channelIndex, streamType, hwnd);
                        lock (session)
                        {
                            if (session.IsCancelled)
                            {
                                if (!string.IsNullOrEmpty(localKey))
                                {
                                    Vms.Desktop.Entry.App.LiveService.RequestStopLive(localKey);
                                }
                                return;
                            }
                            
                            if (!string.IsNullOrEmpty(localKey))
                            {
                                session.GatewaySessionId = "LOCAL:" + localKey;
                                try { 
                                    System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Started direct local stream: {localKey}\n"); 
                                } catch {}
                            }
                            else
                            {
                                try { 
                                    System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Direct stream fail. Falling back to WAN...\n"); 
                                } catch {}
                                _ = StartRemoteStreamAsync(device, channelIndex, streamType, session);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        try { 
                            System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Local stream exception: {ex.Message}. Falling back to WAN...\n"); 
                        } catch {}
                        _ = StartRemoteStreamAsync(device, channelIndex, streamType, session);
                    }
                });
            }
            else
            {
                Task.Run(() => StartRemoteStreamAsync(device, channelIndex, streamType, session));
            }

            return key;
        }

        private async Task StartRemoteStreamAsync(DeviceInfo device, int channelIndex, StreamType streamType, StreamSession session)
        {
            string logPath = GetLogPath("vms_login_debug.log");
            SemaphoreSlim? startLock = null;
            bool lockHeld = false;
            bool useStartLock = true;
            try
            {
                lock (session)
                {
                    if (session.IsCancelled) return;
                }

                if (useStartLock)
                {
                    startLock = _deviceStartLocks.GetOrAdd(device.Id, _ => new SemaphoreSlim(1, 1));
                    try
                    {
                        System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Waiting for remote start slot: {device.Name} CH {channelIndex}\n");
                    }
                    catch { }

                    await startLock.WaitAsync();
                    lockHeld = true;
                }

                LiveStreamInfo? streamInfo = null;
                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    lock (session)
                    {
                        if (session.IsCancelled) return;
                    }

                    streamInfo = await _api.StartLiveStreamAsync(device.Id, channelIndex, (int)streamType);
                    if (streamInfo != null && !string.IsNullOrEmpty(streamInfo.WebSocketUrl))
                    {
                        break;
                    }

                    try
                    {
                        System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] WAN start retry {attempt}/3 for {device.Name} CH {channelIndex}\n");
                    }
                    catch { }

                    await Task.Delay(700);
                }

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
                            _ = _api.StopLiveStreamAsync(streamInfo.SessionId);
                        }
                        return;
                    }

                    if (streamInfo != null && !string.IsNullOrEmpty(streamInfo.WebSocketUrl))
                    {
                        var streamer = new WanLiveStreamer(streamInfo.WebSocketUrl, session.Hwnd, msg => {
                            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [WanStreamer] {msg}\n"); } catch { }
                            System.Diagnostics.Debug.WriteLine(msg);
                        }, codecType => OnDecoderCreateFailed(session, codecType));
                        session.Streamer = streamer;
                        session.Streamer.Start();
                    }
                }

                if (useStartLock)
                {
                    await Task.Delay(100);
                }
            }
            catch (Exception ex)
            {
                try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] WAN stream start failed: {ex.Message}\n"); } catch {}
                System.Diagnostics.Debug.WriteLine($"[RemoteLive] Start failed: {ex.Message}");
            }
            finally
            {
                if (lockHeld)
                {
                    startLock?.Release();
                }
            }
        }

        private void OnDecoderCreateFailed(StreamSession session, int codecType)
        {
            if (codecType != 1)
            {
                return;
            }

            DeviceInfo? device;
            int channelIndex;
            bool shouldFallback;
            lock (session)
            {
                shouldFallback =
                    !session.IsCancelled &&
                    !session.MainStreamFallbackAttempted &&
                    session.CurrentStreamType == StreamType.Sub &&
                    session.Device != null;

                if (!shouldFallback)
                {
                    return;
                }

                session.MainStreamFallbackAttempted = true;
                device = session.Device;
                channelIndex = session.ChannelIndex;

                try
                {
                    session.Streamer?.Stop();
                    session.Streamer?.Dispose();
                }
                catch { }

                session.Streamer = null;
                if (!string.IsNullOrEmpty(session.GatewaySessionId) && !session.GatewaySessionId.StartsWith("LOCAL:"))
                {
                    _ = _api.StopLiveStreamAsync(session.GatewaySessionId);
                }

                session.GatewaySessionId = null;
                session.CurrentStreamType = StreamType.Main;
            }

            string logPath = GetLogPath("vms_login_debug.log");
            try
            {
                System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] H265 decoder unavailable. Retrying MAIN stream for {device!.Name} CH {channelIndex}\n");
            }
            catch { }

            _ = Task.Run(() => StartRemoteStreamAsync(device!, channelIndex, StreamType.Main, session));
        }

        public void RequestStopLive(string sessionKey)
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
                            Vms.Desktop.Entry.App.LiveService.RequestStopLive(localKey);
                        }
                        else
                        {
                            _ = _api.StopLiveStreamAsync(session.GatewaySessionId);
                        }
                    }
                }
            }
        }

        public string SwitchStreamQuality(string currentSessionKey, DeviceInfo device, int channelIndex, StreamType newStreamType, IntPtr hwnd)
        {
            string logPath = GetLogPath("vms_login_debug.log");
            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] SwitchStreamQuality called for {device.Name} CH {channelIndex} to {newStreamType} (SessionKey={currentSessionKey})\n"); } catch {}

            if (string.IsNullOrEmpty(currentSessionKey))
            {
                return StartLive(device, channelIndex, newStreamType, hwnd);
            }

            if (_sessions.TryGetValue(currentSessionKey, out var session))
            {
                // Local stream branch
                if (session.GatewaySessionId != null && session.GatewaySessionId.StartsWith("LOCAL:"))
                {
                    try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Delegating local SwitchStreamQuality...\n"); } catch {}
                    string localKey = session.GatewaySessionId.Substring(6);
                    string newLocalKey = Vms.Desktop.Entry.App.LiveService.SwitchStreamQuality(localKey, device, channelIndex, newStreamType, hwnd);
                    session.GatewaySessionId = "LOCAL:" + newLocalKey;
                    session.CurrentStreamType = newStreamType;
                    return currentSessionKey;
                }

                // WAN/Remote stream branch: Reconnect internal WebSocket on-the-fly
                if (session.Streamer != null)
                {
                    try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Seamlessly switching WAN stream URL...\n"); } catch {}
                    
                    // Run async so we don't block the UI/calling background thread
                    Task.Run(async () =>
                    {
                        try
                        {
                            var streamInfo = await _api.StartLiveStreamAsync(device.Id, channelIndex, (int)newStreamType);
                            if (streamInfo != null && !string.IsNullOrEmpty(streamInfo.WebSocketUrl))
                            {
                                // Stop old stream on gateway
                                string? oldGatewayId = session.GatewaySessionId;
                                if (!string.IsNullOrEmpty(oldGatewayId) && !oldGatewayId.StartsWith("LOCAL:"))
                                {
                                    _ = _api.StopLiveStreamAsync(oldGatewayId);
                                }

                                // Switch WebSocket URL in place
                                await session.Streamer.SwitchUrlAsync(streamInfo.WebSocketUrl);
                                
                                session.GatewaySessionId = streamInfo.SessionId;
                                session.CurrentStreamType = newStreamType;
                                try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Seamless quality switch succeeded. New GatewaySessionId: {streamInfo.SessionId}\n"); } catch {}
                            }
                            else
                            {
                                try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Seamless quality switch failed: failed to retrieve WebSocket URL.\n"); } catch {}
                            }
                        }
                        catch (Exception ex)
                        {
                            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Seamless quality switch exception: {ex.Message}\n"); } catch {}
                        }
                    });

                    return currentSessionKey; // Return the exact same session key
                }
            }

            // Fallback: stop old and start new
            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [RemoteLive] Switch fallback: stopping and restarting...\n"); } catch {}
            RequestStopLive(currentSessionKey);
            System.Threading.Thread.Sleep(150);
            return StartLive(device, channelIndex, newStreamType, hwnd);
        }

        public void SetAudio(string sessionKey, bool enable, int volume = 100)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            // Trigger Bridge API audio toggle for native TVT SDK stream
            try
            {
                var api = Vms.Desktop.ServiceLocator.ApiService;
                if (api != null)
                {
                    _ = System.Threading.Tasks.Task.Run(async () =>
                    {
                        try
                        {
                            using var http = new System.Net.Http.HttpClient { BaseAddress = api.GetBaseAddress() };
                            var json = System.Text.Json.JsonSerializer.Serialize(new { tileId = sessionKey, volume = enable ? 100 : 0, track = "main" });
                            var content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json");
                            await http.PostAsync("tiles/setvolume", content);
                        }
                        catch { }
                    });
                }
            }
            catch { }

            if (_sessions.TryGetValue(sessionKey, out var session))
            {
                lock (session)
                {
                    if (session.GatewaySessionId != null && session.GatewaySessionId.StartsWith("LOCAL:"))
                    {
                        string localKey = session.GatewaySessionId.Substring(6);
                        Vms.Desktop.Entry.App.LiveService.SetAudio(localKey, enable, volume);
                    }
                    else if (session.Streamer != null)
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
                    if (session.GatewaySessionId != null && session.GatewaySessionId.StartsWith("LOCAL:"))
                    {
                        string localKey = session.GatewaySessionId.Substring(6);
                        return Vms.Desktop.Entry.App.LiveService.CaptureSnapshot(localKey, filePath);
                    }
                    else if (session.Streamer != null)
                    {
                        return session.Streamer.CaptureSnapshot(filePath);
                    }
                }
            }
            return false;
        }

        public bool StartTalk(DeviceInfo device, int channelIndex)
        {
            if (device == null) return false;
            return Vms.Desktop.Entry.App.LiveService.StartTalk(device, channelIndex);
        }

        public void StopTalk(DeviceInfo device)
        {
            if (device != null)
            {
                Vms.Desktop.Entry.App.LiveService.StopTalk(device);
            }
        }

        public bool ToggleLightAlarm(DeviceInfo device, int channelIndex, bool enable)
        {
            if (device == null) return false;
            return Vms.Desktop.Entry.App.LiveService.ToggleLightAlarm(device, channelIndex, enable);
        }

        public void MuteAllLiveSessions()
        {
            foreach (var session in _sessions.Values)
            {
                try 
                { 
                    if (session.GatewaySessionId != null && session.GatewaySessionId.StartsWith("LOCAL:"))
                    {
                        string localKey = session.GatewaySessionId.Substring(6);
                        Vms.Desktop.Entry.App.LiveService.RequestStopLive(localKey);
                    }
                    else
                    {
                        session.Streamer?.Stop(); 
                    }
                } 
                catch { }
            }
        }

        public void PtzControl(DeviceInfo device, int channelIndex, int command, int speed, bool stop)
        {
            if (IsDeviceReachable(device))
            {
                if (device.SdkSessionId <= 0)
                {
                    device.SdkSessionId = -2;
                }
                Vms.Desktop.Entry.App.LiveService.PtzControl(device, channelIndex, command, speed, stop);
            }
            else
            {
                _ = _api.PtzControl(device.Id, channelIndex, MapPtzCommand(command), speed, stop ? "stop" : "start");
            }
        }

        public void PtzPreset(DeviceInfo device, int channelIndex, int command, int presetIndex)
        {
            if (IsDeviceReachable(device))
            {
                if (device.SdkSessionId <= 0)
                {
                    device.SdkSessionId = -2;
                }
                Vms.Desktop.Entry.App.LiveService.PtzPreset(device, channelIndex, command, presetIndex);
            }
            else
            {
                if (command == 661) {
                    _ = _api.PtzPresetGoto(device.Id, channelIndex, presetIndex);
                }
            }
        }

        private string MapPtzCommand(int sdkCmd)
        {
            return sdkCmd switch
            {
                1 => "left", 2 => "right", 3 => "up", 4 => "down",
                12 => "zoom_in", 11 => "zoom_out",
                5 => "up_left", 7 => "up_right", 6 => "down_left", 8 => "down_right",
                _ => "stop"
            };
        }
    }
}
