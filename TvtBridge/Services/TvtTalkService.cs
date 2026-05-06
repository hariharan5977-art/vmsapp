using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using DevSdkByCS;
using NAudio.Wave;
using POINTERHANDLE = System.Int64;

namespace TvtBridge.Services
{
    public interface ITvtTalkService
    {
        Task<(bool Success, string Message)> StartTalkAsync(string sessionId, int channel = 0, bool useLocalMic = true);
        Task<(bool Success, string Message)> StopTalkAsync(string sessionId);
        void SendAudioData(string sessionId, byte[] data);
        bool IsTalking(string sessionId);
        Action<string, byte[]>? OnAudioReceived { get; set; }
    }

    public class TvtTalkService : ITvtTalkService, IDisposable
    {
        private readonly ILogger<TvtTalkService> _logger;
        private readonly ITvtDeviceService _deviceService;
        private readonly IAudioCaptureService _audioCapture;

        // SDK talk handles keyed by sessionId
        private readonly ConcurrentDictionary<string, POINTERHANDLE> _talkHandles = new();
        // SDK audio encoder handles keyed by sessionId (used to encode PC mic PCM → device format)
        private readonly ConcurrentDictionary<string, POINTERHANDLE> _encoderHandles = new();

        // Keep delegate alive to prevent GC collection
        private readonly TALK_DATA_CALLBACK _talkDataCallback;

        // audio flag received from camera in first callback — tells us the camera's encoding format
        private readonly ConcurrentDictionary<string, byte> _detectedAudioFlags = new();

        public TvtTalkService(
            ILogger<TvtTalkService> logger,
            ITvtDeviceService deviceService,
            IAudioCaptureService audioCapture)
        {
            _logger = logger;
            _deviceService = deviceService;
            _audioCapture = audioCapture;
            _talkDataCallback = OnTalkDataReceived;
            GCHandle.Alloc(_talkDataCallback); // Pin the delegate
        }

        public async Task<(bool Success, string Message)> StartTalkAsync(string sessionId, int channel = 0, bool useLocalMic = true)
        {
            if (_talkHandles.ContainsKey(sessionId))
                return (true, "Talk already active");

            var session = _deviceService.GetSessionInfo(sessionId);
            if (session == null)
                return (false, "Invalid session");

            return await Task.Run(() =>
            {
                try
                {
                    _logger.LogInformation($"[Talk] Starting VoiceComTalk: session={sessionId} userID={(int)session.Handle} channel={channel}");

                    //
                    // Use NET_SDK_StartVoiceComTalk — this variant is designed specifically
                    // for pushing audio TO the camera's built-in speaker.
                    // bNeedCBNoEncData = false → callback delivers encoded data so byAudioFlag tells us the codec.
                    //
                    POINTERHANDLE talkHandle = DevSdkHelper.NET_SDK_StartVoiceComTalk(
                        (int)session.Handle,
                        false,                  // false = callback gives encoded audio (we learn the codec from byAudioFlag)
                        _talkDataCallback,
                        IntPtr.Zero,
                        channel == 0 ? -1 : channel  // -1 = SDK picks default channel (works for IPC and NVR)
                    );

                    if (talkHandle <= 0)
                    {
                        uint err = DevSdkHelper.NET_SDK_GetLastError();
                        _logger.LogError($"[Talk] NET_SDK_StartVoiceComTalk failed. SDK error={err}");

                        // Fallback: try the standard VoiceCom
                        _logger.LogWarning("[Talk] Falling back to NET_SDK_StartVoiceCom...");
                        talkHandle = DevSdkHelper.NET_SDK_StartVoiceCom(
                            (int)session.Handle,
                            false,
                            _talkDataCallback,
                            IntPtr.Zero,
                            channel == 0 ? -1 : channel
                        );

                        if (talkHandle <= 0)
                        {
                            err = DevSdkHelper.NET_SDK_GetLastError();
                            _logger.LogError($"[Talk] NET_SDK_StartVoiceCom also failed. SDK error={err}");
                            return (false, $"SDK error: {err}");
                        }
                    }

                    _logger.LogInformation($"[Talk] Talk handle obtained: {talkHandle}");
                    _talkHandles[sessionId] = talkHandle;

                    // Set volume for incoming camera audio (what we hear)
                    try { DevSdkHelper.NET_SDK_SetVoiceComClientVolume(talkHandle, 100); }
                    catch { }

                    // Start mic capture: PC mic PCM → G.711 encode → send to camera speaker
                    if (useLocalMic)
                    {
                        _audioCapture.StartCapture(sessionId, (pcmData) =>
                        {
                            // pcmData is already G.711 A-law encoded by AudioCaptureService
                            // Send directly to camera — the SDK accepts G.711 in VoiceComSendData
                            SendAudioData(sessionId, pcmData);
                        });
                        _logger.LogInformation($"[Talk] Mic capture started for session {sessionId}");
                    }

                    return (true, "Talk started");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"[Talk] Exception starting talk: {ex.Message}");
                    return (false, ex.Message);
                }
            });
        }

        public void SendAudioData(string sessionId, byte[] data)
        {
            if (!_talkHandles.TryGetValue(sessionId, out var handle)) return;
            if (data == null || data.Length == 0) return;

            IntPtr pBuf = Marshal.AllocHGlobal(data.Length);
            try
            {
                Marshal.Copy(data, 0, pBuf, data.Length);
                bool ok = DevSdkHelper.NET_SDK_VoiceComSendData(handle, pBuf, data.Length);
                if (!ok)
                {
                    uint err = DevSdkHelper.NET_SDK_GetLastError();
                    // Only log occasionally to avoid spam
                    if (System.Environment.TickCount % 200 < 5)
                        _logger.LogWarning($"[Talk] VoiceComSendData failed. SDK error={err}  handle={handle}  dataLen={data.Length}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[Talk] SendAudioData error: {ex.Message}");
            }
            finally
            {
                Marshal.FreeHGlobal(pBuf);
            }
        }

        public Action<string, byte[]>? OnAudioReceived { get; set; }

        /// <summary>
        /// Called by SDK when audio arrives FROM the camera.
        /// byAudioFlag indicates encoding: 0=G.711A, 1=G.711U, 2=G.726, 7=AAC, etc.
        /// </summary>
        private void OnTalkDataReceived(POINTERHANDLE lVoiceComHandle, IntPtr pRecvDataBuffer, int dwBufSize, byte byAudioFlag, IntPtr pUser)
        {
            if (dwBufSize <= 0 || pRecvDataBuffer == IntPtr.Zero) return;

            string? targetSid = null;
            foreach (var kvp in _talkHandles)
            {
                if (kvp.Value == lVoiceComHandle) { targetSid = kvp.Key; break; }
            }

            if (targetSid == null) return;

            // Log the audio format on first receipt so we can tune VoiceComSendData encoding
            if (!_detectedAudioFlags.ContainsKey(targetSid))
            {
                _detectedAudioFlags[targetSid] = byAudioFlag;
                _logger.LogInformation($"[Talk] Camera audio format detected: byAudioFlag={byAudioFlag} (0=G711A 1=G711U 2=G726 7=AAC) for session {targetSid}");
            }

            // Forward to any web listeners
            if (OnAudioReceived != null)
            {
                byte[] data = new byte[dwBufSize];
                Marshal.Copy(pRecvDataBuffer, data, 0, dwBufSize);
                OnAudioReceived.Invoke(targetSid, data);
            }
        }

        public async Task<(bool Success, string Message)> StopTalkAsync(string sessionId)
        {
            _audioCapture.StopCapture(sessionId);
            _detectedAudioFlags.TryRemove(sessionId, out _);

            if (_encoderHandles.TryRemove(sessionId, out var enc))
            {
                try { DevSdkHelper.NET_SDK_ReleaseAudioEncoder(enc); } catch { }
            }

            if (_talkHandles.TryRemove(sessionId, out var handle))
            {
                return await Task.Run(() =>
                {
                    bool success = DevSdkHelper.NET_SDK_StopVoiceCom(handle);
                    _logger.LogInformation($"[Talk] Stopped talk for session {sessionId}. SDK success={success}");
                    return (true, "Talk stopped");
                });
            }
            return (true, "Talk was not active");
        }

        public bool IsTalking(string sessionId) => _talkHandles.ContainsKey(sessionId);

        public void Dispose()
        {
            foreach (var sessionId in _talkHandles.Keys.ToList())
                StopTalkAsync(sessionId).Wait();
        }
    }
}
