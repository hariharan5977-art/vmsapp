// =============================================================================
// ⚠️  STABLE PIPELINE — DO NOT MODIFY WITHOUT RUNNING FULL STREAMING TESTS
//    NVR Live Stream, IPC Fallback (OpenCV RTSP), Audio, PTZ, Talk-back
//    Snapshot: VmsDesktopSolution\_StreamingCore\stable\UnifiedLiveService.cs
//    Last verified: Working — NVR multi-channel + IPC OpenCV RTSP
// =============================================================================
#pragma warning disable // Internal stable component — warnings suppressed intentionally
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;
using System.Linq;
using Vms.Core.Models;
using Vms.Core.Services;
using DevSdkByCS;
using NAudio.Wave;
using TVT_SDK_HANDLE = System.Int64;
using Vms.SdkAdapter.Services;

namespace Vms.SdkAdapter.Unified
{
    public class FinalUnifiedLiveService : ILiveService
    {
        private readonly IOnvifService _onvifService;
        private readonly IDeviceService _deviceService;
        private readonly ConcurrentDictionary<string, NativeIpcStreamer> _ffmpegPipelines = new();
        private readonly ConcurrentDictionary<string, long> _handles = new();
        private readonly ConcurrentDictionary<int, TVT_SDK_HANDLE> _talkHandles = new();
        private readonly ConcurrentDictionary<int, WaveInEvent> _micCapturers = new();
        private readonly ConcurrentDictionary<int, byte> _audioFlags = new();
        private readonly TALK_DATA_CALLBACK _talkCallback;

        private static readonly string _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_talk_debug.log");

        private void LogToFile(string message, string logName = "vms_debug.log")
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logName);
                string logLine = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
                File.AppendAllText(path, logLine + Environment.NewLine);
                Debug.WriteLine(logLine);
            }
            catch { }
        }

        public FinalUnifiedLiveService(IOnvifService onvifService, IDeviceService deviceService)
        {
            _onvifService = onvifService;
            _deviceService = deviceService;
            _talkCallback = OnTalkDataReceived;
            GCHandle.Alloc(_talkCallback); 
            
            // Initialize the dedicated PTZ component
            if (_onvifService is GenericOnvifService concreteOnvif)
            {
                PtzFastPathDispatcher.Initialize(concreteOnvif);
            }

            LogToFile("UnifiedLiveService initialized with Standalone PTZ Fast-Path.");
        }

        private static readonly SemaphoreSlim _sdkLock = new(1, 1);

        public string StartLive(DeviceInfo device, int channelIndex, StreamType streamType, IntPtr hwnd)
        {
            if (device == null || hwnd == IntPtr.Zero) return string.Empty;

            // --- 1. Generic FFmpeg Path (-3 Marker) ---
            if (device.SdkSessionId == -3)
            {
                LogToFile($"[StartLive] OpenCV Pipeline: {device.Name}");
                var pipe = new NativeIpcStreamer(device, channelIndex, _deviceService, hwnd);
                string key = $"ffmpeg_{Guid.NewGuid():N}";
                _ffmpegPipelines[key] = pipe;
                pipe.Start();
                return key;
            }

            // --- 2. TVT SDK Path (Positive sid) ---
            if (device.SdkSessionId > 0 || (device.SdkSessionId == -2)) 
            {
                int sid = device.SdkSessionId;
                if (sid == -2) {
                    _deviceService.Login(device);
                    sid = device.SdkSessionId;
                }
                
                long handle = 0;
                
                if (sid > 0)
                {
                    LogToFile($"[StartLive] SDK: {device.Name} CH {channelIndex}");
                    
                    // Already 0-indexed in ViewModels (from Bridge 0-based IDs or Native SDK)
                    int lChannel = channelIndex;
                    LogToFile($"[StartLive] SDK: {device.Name} Logical CH: {lChannel}");
                    
                    var client = new NET_SDK_CLIENTINFO { lChannel = lChannel, streamType = (int)streamType, hPlayWnd = hwnd, bNoDecode = 0 };
                    handle = DevSdkHelper.NET_SDK_LivePlay(sid, ref client, null, IntPtr.Zero);
                    
                    if (handle <= 0)
                    {
                        uint sdkErr = DevSdkHelper.NET_SDK_GetLastError();
                        LogToFile($"[StartLive] First attempt failed with error {sdkErr}. Retrying...");
                        for (int i = 0; i < 3 && handle <= 0; i++)
                        {
                            Thread.Sleep(50);
                            handle = DevSdkHelper.NET_SDK_LivePlay(sid, ref client, null, IntPtr.Zero);
                        }
                    }
                }
                else
                {
                    LogToFile($"[StartLive] SDK Login FAILED or not supported for {device.IpAddress}. Proceeding to fallback.");
                }
                
                if (handle <= 0)
                {
                    if (sid > 0) 
                    {
                        uint err = DevSdkHelper.NET_SDK_GetLastError();
                        LogToFile($"[StartLive] SDK FAILED (Err={err}) for {device.IpAddress}. Falling back to FFmpeg native streamer...");
                    }
                    
                    try
                    {
                        var fallbackPipe = new NativeIpcStreamer(device, channelIndex, _deviceService, hwnd);
                        string fallbackKey = $"ffmpeg_{Guid.NewGuid():N}";
                        _ffmpegPipelines[fallbackKey] = fallbackPipe;
                        fallbackPipe.Start();
                        return fallbackKey;
                    }
                    catch (Exception ex)
                    {
                        LogToFile($"[CRITICAL] SDK & FFmpeg Fallback BOTH failed: {ex.Message}");
                        return string.Empty;
                    }
                }

                if (handle > 0) {
                    try { 
                        DevSdkHelper.NET_SDK_SetPlayerBufNumber(handle, 50); // Increased from 10 to 50 for real-time smoothness
                    } catch { }
                    LogToFile($"[StartLive] SUCCESS: {device.Name} Handle={handle}.");
                    string key = $"{device.IpAddress}_{channelIndex}_{DateTime.Now.Ticks}";
                    _handles[key] = handle;
                    return key;
                }
            }

            return string.Empty;
        }

        public void RequestStopLive(string sessionKey)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            if (sessionKey.StartsWith("ffmpeg_"))
            {
                if (_ffmpegPipelines.TryRemove(sessionKey, out var pipe)) { 
                    LogToFile($"[StopLive] Stopping FFmpeg pipeline {sessionKey}");
                    pipe.Stop(); 
                    pipe.Dispose(); 
                }
                return;
            }

            if (_handles.TryRemove(sessionKey, out long handle))
            {
                try { 
                    DevSdkHelper.NET_SDK_StopLivePlay(handle);
                    LogToFile($"[StopLive] Stopped SDK handle {handle}");
                } 
                catch { }
            }
        }

        public void SetAudio(string sessionKey, bool enable, int volume = 100)
        {
            if (string.IsNullOrEmpty(sessionKey)) return;

            if (sessionKey.StartsWith("ffmpeg_"))
            {
                if (_ffmpegPipelines.TryGetValue(sessionKey, out var pipe))
                {
                    pipe.IsMuted = !enable;
                }
                return;
            }

            if (!_handles.TryGetValue(sessionKey, out long handle)) return;
            try {
                if (enable) 
                { 
                    bool closeOk = DevSdkHelper.NET_SDK_CloseSound(); // Release sound card lock from prior handle
                    Thread.Sleep(50); // Give DirectSound / driver a moment to release
                    bool openOk = DevSdkHelper.NET_SDK_OpenSound(handle); 
                    bool volOk = DevSdkHelper.NET_SDK_Volume(handle, 0xFFFF); 
                    LogToFile($"[Audio] Unmuted handle {handle}: closeOk={closeOk}, openOk={openOk}, volOk={volOk}");
                }
                else 
                { 
                    bool volOk = DevSdkHelper.NET_SDK_Volume(handle, 0); 
                    bool closeOk = DevSdkHelper.NET_SDK_CloseSound(); // Release sound card lock globally
                    LogToFile($"[Audio] Muted handle {handle}: volOk={volOk}, closeOk={closeOk}");
                }
            } catch (Exception ex) { 
                LogToFile($"[Audio] Error on handle {handle}: {ex.Message}");
            }
        }

        /// <summary>
        /// Force-mutes every active live stream session.
        /// Called by PlaybackViewModel after enabling playback audio to prevent
        /// SDK audio bus bleed (NET_SDK_PlayBackControl cmd 7 is session-wide).
        /// </summary>
        public void MuteAllLiveSessions()
        {
            // Mute all SDK (TVT) live handles
            foreach (var kvp in _handles)
            {
                try { DevSdkHelper.NET_SDK_Volume(kvp.Value, 0); } catch { }
            }

            // Mute all FFmpeg/OpenCV live pipelines
            foreach (var kvp in _ffmpegPipelines)
            {
                try { kvp.Value.IsMuted = true; } catch { }
            }

            LogToFile("[Audio] MuteAllLiveSessions — all live handles silenced.");
        }

        public bool CaptureSnapshot(string sessionKey, string filePath) {
            if (_handles.TryGetValue(sessionKey, out long handle)) return DevSdkHelper.NET_SDK_CapturePicture(handle, filePath);
            return false;
        }

        public bool StartTalk(DeviceInfo device, int channelIndex) {
            int sid = device.SdkSessionId;
            if (sid <= 0) return false;
            TVT_SDK_HANDLE h = DevSdkHelper.NET_SDK_StartVoiceCom(sid, false, _talkCallback, IntPtr.Zero, channelIndex == 0 ? -1 : channelIndex);
            if (h <= 0) return false;
            _talkHandles[sid] = h; _audioFlags[sid] = 0;
            try {
                var (mic, _) = WaveInEvent.DeviceCount == 0 ? (-1, "None") : (0, "Mic");
                var waveIn = new WaveInEvent { DeviceNumber = mic, WaveFormat = new WaveFormat(8000, 16, 1), BufferMilliseconds = 20 };
                waveIn.DataAvailable += (s, e) => {
                    if (e.BytesRecorded <= 0 || !_talkHandles.TryGetValue(sid, out var h2)) return;
                    short[] pcm = new short[e.BytesRecorded / 2]; Buffer.BlockCopy(e.Buffer, 0, pcm, 0, e.BytesRecorded);
                    byte[] encoded = EncodeALaw(pcm);
                    IntPtr b = Marshal.AllocHGlobal(encoded.Length);
                    try { Marshal.Copy(encoded, 0, b, encoded.Length); DevSdkHelper.NET_SDK_VoiceComSendData(h2, b, encoded.Length); }
                    finally { Marshal.FreeHGlobal(b); }
                };
                waveIn.StartRecording(); _micCapturers[sid] = waveIn;
            } catch { }
            return true;
        }

        public void StopTalk(DeviceInfo device) {
            int sid = device.SdkSessionId;
            if (_micCapturers.TryRemove(sid, out var w)) { try { w.StopRecording(); w.Dispose(); } catch { } }
            if (_talkHandles.TryRemove(sid, out var h)) { DevSdkHelper.NET_SDK_StopVoiceCom(h); }
        }

        private void OnTalkDataReceived(TVT_SDK_HANDLE lVoiceComHandle, IntPtr pData, int dwBufSize, byte byFlag, IntPtr pUser) {
            foreach (var kvp in _talkHandles) if (kvp.Value == lVoiceComHandle) { _audioFlags[kvp.Key] = byFlag; break; }
        }

        private static byte[] EncodeALaw(short[] pcm) {
            byte[] encoded = new byte[pcm.Length];
            for (int i = 0; i < pcm.Length; i++) {
                short p = pcm[i]; int mask = p < 0 ? 0x55 : 0xD5; if (p < 0) p = (short)-p;
                int seg = 8; if (p <= 0xFF) seg = 0; else if (p <= 0x1FF) seg = 1; else if (p <= 0x3FF) seg = 2; else if (p <= 0x7FF) seg = 3; else if (p <= 0xFFF) seg = 4; else if (p <= 0x1FFF) seg = 5; else if (p <= 0x3FFF) seg = 6; else if (p <= 0x7FFF) seg = 7;
                if (seg >= 8) encoded[i] = (byte)(0x7F ^ mask);
                else { int aval = seg << 4; if (seg < 2) aval |= (p >> 4) & 0x0F; else aval |= (p >> (seg + 3)) & 0x0F; encoded[i] = (byte)(aval ^ mask); }
            }
            return encoded;
        }

        private static readonly System.Collections.Generic.HashSet<string> _sdkBlacklist = new();

        public void PtzControl(DeviceInfo device, int channelIndex, int command, int speed, bool stop)
        {
            if (device == null) return;
            string ip = device.IpAddress;

            // DEDICATED PTZ COMPONENT DISPATCH: Force ONVIF/Fast-Path for all standalone cameras (IPC)
            bool isStandalone = device.Type?.ToLower() == "camera" || 
                               device.Type?.ToLower() == "ipc" ||
                               device.Port == 554 || device.Port == 80 || device.Port == 8000 || 
                               device.Port == 9008 || device.Port == 8899 || device.Port == 8080 || device.Port == 2000;
            
            // Standardized 0-indexed channel mapping
            int effectiveChannel = isStandalone ? 0 : channelIndex;

            LogToFile($"[PTZ] Request: {device.Name} ({ip}), Type: {device.Type}, IsStandalone: {isStandalone}, Channel: {effectiveChannel}, Command: {command}, Stop: {stop}");

            // Check if we should use ONVIF immediately (if SDK failed before)
            if (_sdkBlacklist.Contains(ip))
            {
                string onvifCmd = MapSdkToOnvifCmd(command);
                if (!string.IsNullOrEmpty(onvifCmd) || stop)
                {
                    PtzFastPathDispatcher.DispatchStandalone(device, effectiveChannel, onvifCmd, speed, stop);
                    return;
                }
            }

            // Normal SDK Path (Prioritized - now also trying for standalone as per user request for LoginEx path)
            System.Threading.Tasks.Task.Run(() => {
                try
                {
                    if (device.SdkSessionId <= 0)
                    {
                        int active = _deviceService.GetActiveSessionId(ip);
                        if (active > 0) device.SdkSessionId = active;
                        else if (effectiveChannel == 0)
                        {
                            if (!_deviceService.Login(device)) lock(_sdkBlacklist) { _sdkBlacklist.Add(ip); }
                        }
                    }

                    int sid = device.SdkSessionId;
                    bool sdkSuccess = false;
                    uint sdkResult = 0;

                    if (sid > 0) 
                    {
                        sdkSuccess = DevSdkHelper.NET_SDK_PTZControl_Other(sid, effectiveChannel, stop ? DevSdkHelper.PTZ_CMD_STOP : command, speed);
                        
                        if (!sdkSuccess) sdkResult = DevSdkHelper.NET_SDK_GetLastError();
                    }

                    LogToFile($"[PTZ_SDK] Handle: {sid}, Success: {sdkSuccess}, Error: {sdkResult}");

                    // FAIL-SAFE FALLTHROUGH: If SDK failed or session missing, force a dispatch to the Fast-Path ONVIF lane.
                    if (!sdkSuccess)
                    {
                        string onvifCmd = MapSdkToOnvifCmd(command);
                        if (!string.IsNullOrEmpty(onvifCmd) || stop)
                        {
                            LogToFile($"[PTZ_SDK] Falling back to ONVIF for {ip} due to SDK failure.");
                            PtzFastPathDispatcher.DispatchStandalone(device, effectiveChannel, onvifCmd, speed, stop);
                        }
                    }
                }
                catch (Exception ex) { LogToFile($"[PTZ_SDK] Exception: {ex.Message}"); }
            });
        }

        public void PtzPreset(DeviceInfo device, int channelIndex, int command, int presetIndex)
        {
            if (device == null) return;
            string ip = device.IpAddress;

            bool isStandalone = device.Type?.ToLower() == "camera" || 
                               device.Type?.ToLower() == "ipc" ||
                               device.Port == 554 || device.Port == 80 || device.Port == 8000 || 
                               device.Port == 9008 || device.Port == 8899 || device.Port == 8080 || device.Port == 2000;
            
            int effectiveChannel = isStandalone ? 0 : channelIndex;
            LogToFile($"[PRESET] Request: {device.Name} ({ip}), Cmd: {command}, Preset: {presetIndex}");

            string onvifCmd = command switch {
                660 => "SET_PRESET",
                661 => "GOTO_PRESET",
                662 => "CLR_PRESET",
                _ => ""
            };

            if (isStandalone)
            {
                PtzFastPathDispatcher.DispatchPreset(device, effectiveChannel, onvifCmd, presetIndex);
                return;
            }

            // NVR Path (SDK)
            System.Threading.Tasks.Task.Run(() => {
                try {
                    int sid = device.SdkSessionId;
                    if (sid <= 0) {
                        sid = _deviceService.GetActiveSessionId(ip);
                        if (sid <= 0) _deviceService.Login(device);
                        sid = device.SdkSessionId;
                    }
                    if (sid > 0) {
                        bool success = DevSdkHelper.NET_SDK_PTZControl_Other(sid, effectiveChannel, command, presetIndex + 1);
                        LogToFile($"[PRESET_SDK] Channel: {effectiveChannel}, Success: {success}");
                    }
                } catch { }
            });
        }

        private string MapSdkToOnvifCmd(int sdkCmd)
        {
            return sdkCmd switch
            {
                1 => "LEFT",
                2 => "RIGHT",
                3 => "UP",
                4 => "DOWN",
                5 => "PTZ_UP_LEFT",
                6 => "PTZ_DOWN_LEFT",
                7 => "PTZ_UP_RIGHT",
                8 => "PTZ_DOWN_RIGHT",
                11 => "ZOOM_OUT",
                12 => "ZOOM_IN",
                9 => "FOCUS_NEAR",
                10 => "FOCUS_FAR",
                _ => ""
            };
        }

    }
}
