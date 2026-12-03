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
using NAudio.CoreAudioApi;
using NAudio.Codecs;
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
        private readonly ConcurrentDictionary<int, IDisposable> _micCapturers = new();
        private readonly ConcurrentDictionary<int, System.Threading.Timer> _talkTimers = new();
        private readonly ConcurrentDictionary<int, byte> _audioFlags = new();
        private readonly TALK_DATA_CALLBACK _talkCallback;
        private readonly BufferedWaveProvider _cameraAudioProvider = new BufferedWaveProvider(new WaveFormat(8000, 16, 1)) { DiscardOnBufferOverflow = true };
        private readonly WaveOutEvent _cameraAudioPlayer = new WaveOutEvent();
        private bool _audioPlayerStarted = false;

        private static string GetLogPath(string fileName)
        {
            try
            {
                string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VmsPro", "Logs");
                Directory.CreateDirectory(logDir);
                return Path.Combine(logDir, fileName);
            }
            catch
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            }
        }

        private static readonly string _logPath = GetLogPath("vms_talk_debug.log");

        private void LogToFile(string message, string logName = "vms_debug.log")
        {
            try
            {
                string path = GetLogPath(logName);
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

        private static readonly object _sdkObjLock = new object();
        // Per-device semaphore: allow max 2 concurrent SDK player calls per device.
        // Prevents Error 98 (channel busy) spam when opening many channels at once.
        private static readonly ConcurrentDictionary<int, SemaphoreSlim> _deviceSemaphores = new();

        // ─────────────────────────────────────────────────────────────────────
        // SDK Serializer Thread (MTA): Ensures all NET_SDK_LivePlay / StopLivePlay
        // calls are serialized (one at a time) on a single background thread.
        //
        // WHY MTA (not STA): The TVT SDK renders video using GDI/DirectX directly
        // to the HWND — it does NOT use COM STA marshaling for rendering. Using STA
        // caused cross-apartment failures because DirectShow VMR9 binds to the
        // HWND's owning STA (the UI thread), not our STA thread.
        //
        // WHY A QUEUE (not lock): lock() on an MTA thread-pool thread caused AppHangB1
        // when multiple background tasks competed while NET_SDK_LivePlay was executing.
        // The queue ensures only ONE SDK player call runs at a time with no lock contention.
        // ─────────────────────────────────────────────────────────────────────
        private static readonly SdkSerializerThread _sdkThread = new SdkSerializerThread();

        private sealed class SdkSerializerThread
        {
            private readonly BlockingCollection<(Action work, TaskCompletionSource<bool> tcs)> _queue
                = new BlockingCollection<(Action, TaskCompletionSource<bool>)>(64);

            public SdkSerializerThread()
            {
                // MTA thread — correct for TVT SDK GDI/DirectX video rendering to HWND
                var t = new Thread(Loop) { Name = "SDK-Serializer-MTA", IsBackground = true };
                t.Start(); // default apartment = MTA
            }

            private void Loop()
            {
                foreach (var item in _queue.GetConsumingEnumerable())
                {
                    try   { item.work(); item.tcs.TrySetResult(true); }
                    catch (Exception ex) { item.tcs.TrySetException(ex); }
                }
            }

            /// <summary>Post SDK work to the serializer thread and block calling thread until done.</summary>
            public void Invoke(Action work)
            {
                var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                _queue.Add((work, tcs));
                tcs.Task.GetAwaiter().GetResult();
            }
        }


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

            // --- 2. TVT SDK Path ---
            if (device.SdkSessionId > 0 || device.SdkSessionId == -2 || device.SdkSessionId <= 0)
            {
                int sid = device.SdkSessionId;
                if (sid <= 0) {
                    device.SdkSessionId = -2;
                    _deviceService.Login(device);
                    sid = device.SdkSessionId;
                }

                long handle = 0;

                if (sid > 0)
                {
                    LogToFile($"[StartLive] SDK: {device.Name} CH {channelIndex}");
                    int lChannel = channelIndex;
                    LogToFile($"[StartLive] SDK: {device.Name} Logical CH: {lChannel}");

                    var client = new NET_SDK_CLIENTINFO { lChannel = lChannel, streamType = (int)streamType, hPlayWnd = hwnd, bNoDecode = 0 };

                    // Per-device semaphore: limit concurrent opens to 2 per NVR to prevent Error 98.
                    var devSem = _deviceSemaphores.GetOrAdd(sid, _ => new SemaphoreSlim(2, 2));
                    devSem.Wait();
                    try
                    {
                        // All SDK player calls go through the dedicated STA thread.
                        // This satisfies DirectShow COM STA requirements and prevents AppHangB1.
                        _sdkThread.Invoke(() =>
                        {
                            handle = DevSdkHelper.NET_SDK_LivePlay(sid, ref client, null, IntPtr.Zero);
                        });

                        if (handle <= 0)
                        {
                            uint sdkErr = DevSdkHelper.NET_SDK_GetLastError();
                            LogToFile($"[StartLive] First attempt failed with error {sdkErr}. Retrying...");
                            for (int i = 0; i < 3 && handle <= 0; i++)
                            {
                                Thread.Sleep(300);
                                _sdkThread.Invoke(() =>
                                {
                                    handle = DevSdkHelper.NET_SDK_LivePlay(sid, ref client, null, IntPtr.Zero);
                                });
                            }
                        }
                    }
                    finally
                    {
                        devSem.Release();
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
                        LogToFile($"[StartLive] SDK FAILED (Err={err}) for {device.IpAddress}. Returning empty without FFmpeg fallback.");
                    }
                    return string.Empty;
                }

                if (handle > 0) {
                    try {
                        long h = handle;
                        _sdkThread.Invoke(() => DevSdkHelper.NET_SDK_SetPlayerBufNumber(h, 50));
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
                    long h = handle;
                    _sdkThread.Invoke(() => DevSdkHelper.NET_SDK_StopLivePlay(h));
                    LogToFile($"[StopLive] Stopped SDK handle {handle}.");
                }
                catch { }
            }
        }

        public string SwitchStreamQuality(string currentSessionKey, DeviceInfo device, int channelIndex, StreamType newStreamType, IntPtr hwnd)
        {
            LogToFile($"[SwitchQuality] Switch to {newStreamType} for {device?.Name} CH{channelIndex} (currentSessionKey={currentSessionKey})");

            // Stop the old stream FIRST so the TVT SDK completely releases the HWND.
            // Otherwise, calling LivePlay on an occupied HWND causes rendering conflicts or ignores the new stream type.
            if (!string.IsNullOrEmpty(currentSessionKey))
            {
                LogToFile($"[SwitchQuality] Stopping old session {currentSessionKey} to release HWND...");
                RequestStopLive(currentSessionKey);
                Thread.Sleep(150); // Small pause for DirectShow/drawing release
            }

            string newKey = StartLive(device, channelIndex, newStreamType, hwnd);

            if (string.IsNullOrEmpty(newKey))
            {
                LogToFile($"[SwitchQuality] Failed to start new quality {newStreamType}. Recovering fallback sub-stream...");
                newKey = StartLive(device, channelIndex, StreamType.Sub, hwnd);
            }

            LogToFile($"[SwitchQuality] Switch complete. New key: {newKey}");
            return newKey;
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
            if (device == null) return false;
            
            // Clean up any pre-existing talk session before starting a fresh one
            StopTalk(device);

            // Release any background VmsBridge process holding duplicate talk socket locks on the NVR
            try
            {
                foreach (var proc in System.Diagnostics.Process.GetProcessesByName("VmsBridge"))
                {
                    try { proc.Kill(); proc.WaitForExit(1000); } catch { }
                }
            }
            catch { }

            int sid = device.SdkSessionId;
            if (sid <= 0 && _deviceService != null) 
            {
                _deviceService.Login(device);
                sid = device.SdkSessionId;
            }
            if (sid <= 0)
            {
                LogToFile($"[Talk] StartTalk failed: invalid SdkSessionId for {device.Name}");
                return false;
            }

            int targetChannel = channelIndex < 0 ? -1 : channelIndex;
            TVT_SDK_HANDLE h = DevSdkHelper.NET_SDK_StartVoiceCom_MR(sid, true, _talkCallback, IntPtr.Zero, targetChannel);
            if (h <= 0 && targetChannel != -1)
            {
                h = DevSdkHelper.NET_SDK_StartVoiceCom_MR(sid, true, _talkCallback, IntPtr.Zero, -1);
            }

            if (h <= 0)
            {
                uint err = DevSdkHelper.NET_SDK_GetLastError();
                LogToFile($"[Talk] NET_SDK_StartVoiceCom_MR failed for {device.Name}. Error={err}");
                return false;
            }

            _talkHandles[sid] = h;
            _audioFlags[sid] = 0;
            DevSdkHelper.NET_SDK_SetVoiceComClientVolume(h, 100);
            LogToFile($"[Talk] 2-Way Talk Handle={h} established (Volume=100) for device {device.Name} (ch={channelIndex})");

            // Allow NVR remote audio socket 100ms to finish hardware audio buffer initialization
            Thread.Sleep(100);

            try {
                // Wasapi capture from active Communications microphone (Bluetooth headset / OnePlus Nord Buds 3 / System Mic)
                var enumerator = new MMDeviceEnumerator();
                MMDevice micDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
                LogToFile($"[Talk] Bound WASAPI Mic: [{micDevice.FriendlyName}] State: {micDevice.State}");

                var pcmFrameQueue = new ConcurrentQueue<byte[]>();
                var sampleQueue = new ConcurrentQueue<short>();
                var wasapi = new WasapiCapture(micDevice);
                
                wasapi.DataAvailable += (s, e) => {
                    if (e.BytesRecorded <= 0) return;
                    
                    short[] pcm8k = ResampleTo8k16BitMono(e.Buffer, e.BytesRecorded, wasapi.WaveFormat);
                    foreach (var s16 in pcm8k) sampleQueue.Enqueue(s16);

                    // Dequeue 320-sample (320 bytes) 40ms G.711 A-Law frames for timer dispatching
                    while (sampleQueue.Count >= 320)
                    {
                        byte[] alawFrame = new byte[320];
                        for (int i = 0; i < 320; i++)
                        {
                            if (sampleQueue.TryDequeue(out short sample))
                            {
                                alawFrame[i] = ALawEncoder.LinearToALawSample(sample);
                            }
                        }
                        pcmFrameQueue.Enqueue(alawFrame);
                    }
                };

                wasapi.StartRecording();
                _micCapturers[sid] = wasapi;
                LogToFile($"[Talk] WASAPI mic recording started for device {device.Name} with G.711 A-Law encoding");

                // Dedicated 40ms Timer Dispatch Engine (decouples socket transmission from WASAPI audio callback thread)
                long sentCount = 0;
                var timer = new System.Threading.Timer(_ => {
                    if (pcmFrameQueue.TryDequeue(out byte[]? alawFrame) && _talkHandles.TryGetValue(sid, out var h2))
                    {
                        GCHandle pin = GCHandle.Alloc(alawFrame, GCHandleType.Pinned);
                        try
                        {
                            IntPtr ptr = pin.AddrOfPinnedObject();
                            bool ok = DevSdkHelper.NET_SDK_VoiceComSendData(h2, ptr, alawFrame.Length);
                            if (ok)
                            {
                                sentCount++;
                                if (sentCount % 50 == 0)
                                    LogToFile($"[Talk] Sent {sentCount} G.711 A-Law audio frames ({sentCount * alawFrame.Length} bytes) to camera speaker...");
                            }
                            else
                            {
                                uint err = DevSdkHelper.NET_SDK_GetLastError();
                                LogToFile($"[Talk] VoiceComSendData returned false: Error={err}");
                            }
                        }
                        finally
                        {
                            pin.Free();
                        }
                    }
                }, null, 40, 40);

                _talkTimers[sid] = timer;
            } 
            catch (Exception ex)
            {
                LogToFile($"[Talk] WASAPI Mic init exception: {ex.Message}. Falling back to WaveIn.");
                try
                {
                    var waveIn = new WaveInEvent { DeviceNumber = 0, WaveFormat = new WaveFormat(8000, 16, 1), BufferMilliseconds = 40 };
                    waveIn.DataAvailable += (s, e) => {
                        if (e.BytesRecorded <= 0 || !_talkHandles.TryGetValue(sid, out var h2)) return;
                        byte[] boostedPcm = new byte[e.BytesRecorded];
                        for (int i = 0; i < e.BytesRecorded; i += 2)
                        {
                            short sample = BitConverter.ToInt16(e.Buffer, i);
                            int boosted = (int)(sample * 6.0f);
                            if (boosted > 32767) boosted = 32767;
                            else if (boosted < -32768) boosted = -32768;
                            byte[] sampleBytes = BitConverter.GetBytes((short)boosted);
                            boostedPcm[i] = sampleBytes[0];
                            boostedPcm[i + 1] = sampleBytes[1];
                        }
                        GCHandle pin = GCHandle.Alloc(boostedPcm, GCHandleType.Pinned);
                        try { DevSdkHelper.NET_SDK_VoiceComSendData(h2, pin.AddrOfPinnedObject(), boostedPcm.Length); }
                        finally { pin.Free(); }
                    };
                    waveIn.StartRecording();
                    _micCapturers[sid] = waveIn;
                }
                catch (Exception ex2)
                {
                    LogToFile($"[Talk] WaveIn fallback exception: {ex2.Message}");
                }
            }
            return true;
        }

        private static short[] ResampleTo8k16BitMono(byte[] buffer, int length, WaveFormat sourceFormat)
        {
            if (buffer == null || length <= 0) return new short[0];

            int sourceRate = sourceFormat.SampleRate;
            int sourceChannels = sourceFormat.Channels;
            int bytesPerSample = sourceFormat.BitsPerSample / 8;
            if (bytesPerSample <= 0) bytesPerSample = 2;

            int totalSamples = length / bytesPerSample;
            int frameCount = totalSamples / sourceChannels;
            if (frameCount <= 0) return new short[0];

            int targetFrameCount = (int)((long)frameCount * 8000 / sourceRate);
            if (targetFrameCount <= 0) return new short[0];

            short[] pcm16 = new short[targetFrameCount];
            double ratio = (double)sourceRate / 8000.0;
            bool isFloat = sourceFormat.Encoding == WaveFormatEncoding.IeeeFloat ||
                          sourceFormat.BitsPerSample == 32 ||
                          sourceFormat.Encoding == WaveFormatEncoding.Extensible;

            for (int i = 0; i < targetFrameCount; i++)
            {
                int sourceFrame = (int)(i * ratio);
                if (sourceFrame >= frameCount) sourceFrame = frameCount - 1;
                int byteIndex = sourceFrame * sourceChannels * bytesPerSample;

                if (byteIndex + bytesPerSample <= length)
                {
                    float floatVal = 0.0f;
                    if (isFloat && bytesPerSample == 4)
                    {
                        float f = BitConverter.ToSingle(buffer, byteIndex);
                        if (float.IsNaN(f) || f > 1.5f || f < -1.5f)
                        {
                            int s32 = BitConverter.ToInt32(buffer, byteIndex);
                            floatVal = s32 / 2147483648.0f;
                        }
                        else
                        {
                            floatVal = f;
                        }
                    }
                    else if (bytesPerSample == 2)
                    {
                        short s16 = BitConverter.ToInt16(buffer, byteIndex);
                        floatVal = s16 / 32768.0f;
                    }

                    int boosted = (int)(floatVal * 32767.0f * 16.0f); // 16x gain boost (+24 dB for loud Bluetooth mic output)
                    if (boosted > 32767) boosted = 32767;
                    else if (boosted < -32768) boosted = -32768;

                    pcm16[i] = (short)boosted;
                }
            }

            return pcm16;
        }

        public void StopTalk(DeviceInfo device) {
            if (device == null) return;
            int sid = device.SdkSessionId;
            if (_talkTimers.TryRemove(sid, out var t)) { try { t.Dispose(); } catch { } }
            if (_micCapturers.TryRemove(sid, out var w)) { 
                try { 
                    if (w is WasapiCapture wasapi) { wasapi.StopRecording(); wasapi.Dispose(); }
                    else if (w is WaveInEvent waveIn) { waveIn.StopRecording(); waveIn.Dispose(); }
                    else { w.Dispose(); }
                } catch { } 
            }
            if (_talkHandles.TryRemove(sid, out var h)) { DevSdkHelper.NET_SDK_StopVoiceCom(h); }
            LogToFile($"[Talk] StopTalk executed for device {device.Name}");
        }

        public bool ToggleLightAlarm(DeviceInfo device, int channelIndex, bool enable)
        {
            if (device == null) return false;
            int sid = device.SdkSessionId;
            if (sid <= 0 && _deviceService != null)
            {
                _deviceService.Login(device);
                sid = device.SdkSessionId;
            }

            LogToFile($"[LightAlarm] Toggling light alarm for device {device.Name} (ch={channelIndex}) state={enable}");

            try
            {
                // Exact channel index matching audio and live streaming
                int effectiveChannel = channelIndex < 0 ? 0 : channelIndex;
                var targetAlarmChannels = new List<int> { effectiveChannel };

                try
                {
                    int alarmOutCount = 64;
                    NET_SDK_ALRAM_OUT_STATUS[] alarmOut = new NET_SDK_ALRAM_OUT_STATUS[alarmOutCount];
                    IntPtr ptrAlarmOut = DevSdkHelper.PointArrayToIntPtr(alarmOut);
                    int bufferSize = Marshal.SizeOf(typeof(NET_SDK_ALRAM_OUT_STATUS)) * alarmOutCount;
                    bool okQuery = DevSdkHelper.NET_SDK_GetAlarmOutStatus(sid, ptrAlarmOut, bufferSize, ref alarmOutCount);
                    if (okQuery && alarmOutCount > 0)
                    {
                        int structSize = Marshal.SizeOf(typeof(NET_SDK_ALRAM_OUT_STATUS));
                        IntPtr pTmp = ptrAlarmOut;
                        for (int i = 0; i < alarmOutCount; i++, pTmp = IntPtr.Add(pTmp, structSize))
                        {
                            byte[] pByte = new byte[structSize];
                            Marshal.Copy(pTmp, pByte, 0, structSize);
                            var status = (NET_SDK_ALRAM_OUT_STATUS)BytesToStruct(pByte, typeof(NET_SDK_ALRAM_OUT_STATUS));
                            string name = DevSdkHelper.ByteToStr(status.szName);

                            if (name.Contains("Two Way", StringComparison.OrdinalIgnoreCase) ||
                                name.Contains($"CH{effectiveChannel + 1}", StringComparison.OrdinalIgnoreCase) ||
                                name.Contains($"Channel{effectiveChannel + 1}", StringComparison.OrdinalIgnoreCase))
                            {
                                targetAlarmChannels.Add(i);
                            }
                        }
                    }
                }
                catch { }

                // Always include AlarmOut 1 as well for active deterrence cameras
                targetAlarmChannels.Add(1);

                int[] pCh = targetAlarmChannels.Distinct().ToArray();
                int[] pVal = new int[pCh.Length];
                for (int i = 0; i < pVal.Length; i++) pVal[i] = enable ? 1 : 0;

                bool ok = DevSdkHelper.NET_SDK_SetDeviceManualAlarm(sid, pCh, pVal, pCh.Length, enable);
                DevSdkHelper.NET_SDK_PTZControl_Other(sid, effectiveChannel, enable ? 99 : 100, 5);

                // Direct Camera White Light & Police Strobe HTTP Trigger
                System.Threading.Tasks.Task.Run(() =>
                {
                    try
                    {
                        string targetIp = (effectiveChannel == 2 || device.Name.Contains("Two Way", StringComparison.OrdinalIgnoreCase)) ? "192.168.1.150" : device.IpAddress;
                        string xmlWhite = $"<?xml version=\"1.0\" encoding=\"utf-8\"?><config version=\"1.7\" xmlns=\"http://www.ipc.com/ver10\"><whiteLightAlarmOut><manualSwitch type=\"boolean\">{(enable ? "true" : "false")}</manualSwitch></whiteLightAlarmOut></config>";
                        string xmlAlarm = $"<?xml version=\"1.0\" encoding=\"utf-8\"?><config version=\"1.7\" xmlns=\"http://www.ipc.com/ver10\"><alarmOut><manualOpen>{(enable ? "true" : "false")}</manualOpen></alarmOut></config>";
                        using var client = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(2) };
                        
                        var contentWhite = new System.Net.Http.StringContent(xmlWhite, global::System.Text.Encoding.UTF8, "application/xml");
                        client.PostAsync($"http://{targetIp}/SetWhiteLightAlarmOutConfig", contentWhite);
                        
                        var contentAlarm = new System.Net.Http.StringContent(xmlAlarm, global::System.Text.Encoding.UTF8, "application/xml");
                        client.PostAsync($"http://{targetIp}/SetAlarmOutConfig/1", contentAlarm);
                        
                        LogToFile($"[LightAlarm] Dispatched HTTP WhiteLight & AlarmOut to {targetIp}");
                    }
                    catch (Exception exHttp)
                    {
                        LogToFile($"[LightAlarm] Direct HTTP Exception: {exHttp.Message}");
                    }
                });

                LogToFile($"[LightAlarm] NET_SDK_SetDeviceManualAlarm for {device.Name} ch={effectiveChannel} (channels=[{string.Join(",", pCh)}]) open={enable} (Result={ok})");
                return ok;
            }
            catch (Exception ex)
            {
                LogToFile($"[LightAlarm] Exception during light alarm control: {ex.Message}");
                return false;
            }
        }

        private static object BytesToStruct(byte[] bytes, Type type)
        {
            int size = Marshal.SizeOf(type);
            IntPtr structPtr = Marshal.AllocHGlobal(size);
            Marshal.Copy(bytes, 0, structPtr, size);
            object obj = Marshal.PtrToStructure(structPtr, type)!;
            Marshal.FreeHGlobal(structPtr);
            return obj;
        }

        private void OnTalkDataReceived(TVT_SDK_HANDLE lVoiceComHandle, IntPtr pData, int dwBufSize, byte byFlag, IntPtr pUser) {
            foreach (var kvp in _talkHandles) if (kvp.Value == lVoiceComHandle) { _audioFlags[kvp.Key] = byFlag; break; }

            if (pData != IntPtr.Zero && dwBufSize > 0)
            {
                try
                {
                    if (!_audioPlayerStarted)
                    {
                        _cameraAudioPlayer.Init(_cameraAudioProvider);
                        _cameraAudioPlayer.Play();
                        _audioPlayerStarted = true;
                        LogToFile("[Talk] PC Audio Playback Engine started for camera microphone stream.");
                    }

                    byte[] rawG711 = new byte[dwBufSize];
                    Marshal.Copy(pData, rawG711, 0, dwBufSize);

                    short[] pcm16 = DecodeALawFromBytes(rawG711);
                    byte[] pcmBytes = new byte[pcm16.Length * 2];
                    Buffer.BlockCopy(pcm16, 0, pcmBytes, 0, pcmBytes.Length);

                    _cameraAudioProvider.AddSamples(pcmBytes, 0, pcmBytes.Length);
                }
                catch (Exception ex)
                {
                    LogToFile($"[Talk] Error playing camera mic audio: {ex.Message}");
                }
            }
        }

        private static short[] DecodeALawFromBytes(byte[] g711a)
        {
            short[] pcm = new short[g711a.Length];
            for (int i = 0; i < g711a.Length; i++)
            {
                byte val = (byte)(g711a[i] ^ 0x55);
                int sign = (val & 0x80) == 0 ? -1 : 1;
                int exponent = (val >> 4) & 0x07;
                int mantissa = val & 0x0F;

                int sample;
                if (exponent == 0)
                    sample = (mantissa << 4) + 8;
                else
                    sample = ((mantissa << 4) + 264) << (exponent - 1);

                pcm[i] = (short)(sign * sample * 4); // 4x gain boost for PC playback
            }
            return pcm;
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
