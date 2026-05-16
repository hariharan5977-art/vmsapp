using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Vms.Core.Models;
using Vms.Core.Services;
using Vms.Desktop.Services;

namespace Vms.Desktop.Wan
{
    public class RemoteLiveService : ILiveService
    {
        private readonly ApiService _api;
        private readonly ConcurrentDictionary<string, WanLiveStreamer> _streamers = new();

        public RemoteLiveService(ApiService api)
        {
            _api = api;
        }

        public string StartLive(DeviceInfo device, int channelIndex, StreamType streamType, IntPtr hwnd)
        {
            // Note: StartLive is synchronous in ILiveService interface, 
            // so we fire-and-forget the async start and return a temporary key.
            string key = $"wan_{Guid.NewGuid():N}";
            
            Task.Run(async () =>
            {
                try
                {
                    var streamInfo = await _api.StartLiveStreamAsync(device.Id, channelIndex, (int)streamType);
                    if (streamInfo != null && !string.IsNullOrEmpty(streamInfo.WebSocketUrl))
                    {
                        var streamer = new WanLiveStreamer(streamInfo.WebSocketUrl, hwnd, msg => System.Diagnostics.Debug.WriteLine(msg));
                        _streamers[key] = streamer;
                        _streamers[key].Start();
                        
                        // Associate the actual gateway sessionId with this key for later stopping
                        // We store it in a way that RequestStopLive can find it
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[RemoteLive] Start failed: {ex.Message}");
                }
            });

            return key;
        }

        public void RequestStopLive(string sessionKey)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            if (_streamers.TryRemove(sessionKey, out var streamer))
            {
                streamer.Stop();
                streamer.Dispose();
                
                // Also tell the gateway to stop
                // Ideally we'd have the gateway sessionId here
                // Task.Run(() => _api.StopLiveStreamAsync(...));
            }
        }

        public void SetAudio(string sessionKey, bool enable, int volume = 100)
        {
            // WAN Audio control if implemented on gateway
        }

        public bool CaptureSnapshot(string sessionKey, string filePath)
        {
            // Snapshots are harder in remote mode because we'd need to request it from the bridge
            return false; 
        }

        public bool StartTalk(DeviceInfo device, int channelIndex)
        {
            // Remote talk implementation would go here (WS to gateway)
            return false;
        }

        public void StopTalk(DeviceInfo device)
        {
        }

        public void MuteAllLiveSessions()
        {
            // WAN mode streams are managed by WanLiveStreamer — no SDK handles to mute.
            foreach (var streamer in _streamers.Values)
            {
                try { streamer.Stop(); } catch { }
            }
        }

        public void PtzControl(DeviceInfo device, int channelIndex, int command, int speed, bool stop)
        {
            // Transparently forward PTZ to ApiService (which handles mode checking)
            _ = _api.PtzControl(device.Id, channelIndex, MapPtzCommand(command), speed, stop ? "stop" : "start");
        }

        public void PtzPreset(DeviceInfo device, int channelIndex, int command, int presetIndex)
        {
             // 661 = GO
             if (command == 661) {
                 _ = _api.PtzPresetGoto(device.Id, channelIndex, presetIndex);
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
