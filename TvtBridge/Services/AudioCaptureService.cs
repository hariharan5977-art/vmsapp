using System;
using System.Collections.Concurrent;
using System.Linq;
using Microsoft.Extensions.Logging;
using NAudio.Wave;
using TvtBridge.Helpers;

namespace TvtBridge.Services
{
    public interface IAudioCaptureService
    {
        void StartCapture(string sessionId, Action<byte[]> onFrameCaptured);
        void StopCapture(string sessionId);
        string GetSelectedMicName();
    }

    public class AudioCaptureService : IAudioCaptureService, IDisposable
    {
        private readonly ILogger<AudioCaptureService> _logger;
        private readonly ConcurrentDictionary<string, WaveInEvent> _capturers = new();
        private readonly ConcurrentDictionary<string, Action<byte[]>> _callbacks = new();

        public string EncodingType { get; set; } = "G711A"; // G711A or G711U

        public AudioCaptureService(ILogger<AudioCaptureService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Selects the best available microphone device.
        /// Priority: USB/Bluetooth headset or external audio device > built-in mic.
        /// Falls back to device 0 (OS default) if nothing matches.
        /// </summary>
        private (int DeviceIndex, string DeviceName) SelectBestMicDevice()
        {
            int deviceCount = WaveInEvent.DeviceCount;
            _logger.LogInformation($"[AudioCapture] Found {deviceCount} audio input device(s):");

            int selectedIndex = 0;
            string selectedName = "Default";

            if (deviceCount == 0)
            {
                _logger.LogWarning("[AudioCapture] No audio input devices found! Microphone capture will not work.");
                return (-1, "None");
            }

            // Priority keywords for external/headset/USB mics (higher = better)
            string[] preferredKeywords = {
                "headset", "usb", "bluetooth", "webcam", "external",
                "array", "conference", "logitech", "jabra", "sennheiser",
                "bose", "plantronics"
            };
            string[] avoidKeywords = {
                "stereo mix", "virtual", "what u hear", "wave out",
                "loopback", "speakers"
            };

            int bestScore = -1;

            for (int i = 0; i < deviceCount; i++)
            {
                var caps = WaveInEvent.GetCapabilities(i);
                string name = caps.ProductName;
                string lowerName = name.ToLowerInvariant();

                _logger.LogInformation($"[AudioCapture]   Device {i}: {name}");

                // Skip loopback / output devices being captured
                if (avoidKeywords.Any(k => lowerName.Contains(k)))
                {
                    _logger.LogInformation($"[AudioCapture]     -> Skipped (avoid keyword match)");
                    continue;
                }

                // Score the device
                int score = 1; // baseline: any valid mic device
                foreach (var keyword in preferredKeywords)
                {
                    if (lowerName.Contains(keyword))
                    {
                        score += 10;
                        _logger.LogInformation($"[AudioCapture]     -> Preferred keyword '{keyword}' matched (+10)");
                    }
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    selectedIndex = i;
                    selectedName = name;
                }
            }

            _logger.LogInformation($"[AudioCapture] Selected mic: [{selectedIndex}] {selectedName} (score={bestScore})");
            return (selectedIndex, selectedName);
        }

        private string _lastSelectedMicName = "None";

        public string GetSelectedMicName() => _lastSelectedMicName;

        public void StartCapture(string sessionId, Action<byte[]> onFrameCaptured)
        {
            if (_capturers.ContainsKey(sessionId))
            {
                _logger.LogWarning($"[AudioCapture] Session {sessionId} already has an active capture.");
                return;
            }

            try
            {
                // Auto-detect best microphone
                var (deviceIndex, deviceName) = SelectBestMicDevice();
                _lastSelectedMicName = deviceName;

                if (deviceIndex < 0)
                {
                    _logger.LogError("[AudioCapture] No valid audio input device found. Aborting capture.");
                    return;
                }

                var waveIn = new WaveInEvent
                {
                    DeviceNumber = deviceIndex,
                    // TVT SDK expects: 8000 Hz, 16-bit, Mono (G.711 compatible)
                    WaveFormat = new WaveFormat(8000, 16, 1),
                    BufferMilliseconds = 20
                };

                _callbacks[sessionId] = onFrameCaptured;

                waveIn.DataAvailable += (s, e) =>
                {
                    if (e.BytesRecorded <= 0) return;
                    if (_callbacks.TryGetValue(sessionId, out var callback))
                    {
                        byte[] boostedPcm = new byte[e.BytesRecorded];
                        for (int i = 0; i < e.BytesRecorded; i += 2)
                        {
                            short sample = BitConverter.ToInt16(e.Buffer, i);
                            int boosted = (int)(sample * 6.0f); // 6x gain (+15.5 dB amplification)
                            if (boosted > 32767) boosted = 32767;
                            else if (boosted < -32768) boosted = -32768;
                            
                            byte[] sampleBytes = BitConverter.GetBytes((short)boosted);
                            boostedPcm[i] = sampleBytes[0];
                            boostedPcm[i + 1] = sampleBytes[1];
                        }
                        callback(boostedPcm);
                    }
                };

                waveIn.RecordingStopped += (s, e) =>
                {
                    _logger.LogInformation($"[AudioCapture] Recording stopped for session {sessionId}");
                    if (e.Exception != null)
                    {
                        _logger.LogError(e.Exception, $"[AudioCapture] Error in recording for session {sessionId}");
                    }
                };

                _capturers[sessionId] = waveIn;
                waveIn.StartRecording();

                _logger.LogInformation($"[AudioCapture] Started capture for session {sessionId} using '{deviceName}' (8000Hz, 16bit, Mono, G.711)");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[AudioCapture] Failed to start capture for session {sessionId}");
                throw;
            }
        }

        public void StopCapture(string sessionId)
        {
            if (_capturers.TryRemove(sessionId, out var waveIn))
            {
                try
                {
                    waveIn.StopRecording();
                    waveIn.Dispose();
                }
                catch { }
                _callbacks.TryRemove(sessionId, out _);
                _logger.LogInformation($"[AudioCapture] Stopped capture for session {sessionId}");
            }
        }

        public void Dispose()
        {
            foreach (var sessionId in _capturers.Keys.ToList())
            {
                StopCapture(sessionId);
            }
        }
    }
}
