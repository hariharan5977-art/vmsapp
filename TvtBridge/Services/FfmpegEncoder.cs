using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace TvtBridge.Services
{
    public class FfmpegEncoder : IDisposable
    {
        private Process? _process;
        private readonly Action<byte[]> _onJpegFrame;
        private readonly ILogger _logger;
        private bool _isDisposed;
        public bool HasExited => _process == null || _process.HasExited || _isDisposed;

        private readonly System.Collections.Concurrent.ConcurrentQueue<byte[]> _frameQueue = new();
        private readonly System.Threading.CancellationTokenSource _cts = new();
        private bool _dropUntilKeyframe = false;
        // Signal when a frame is enqueued so WriteInputLoop wakes immediately instead of polling
        private readonly System.Threading.SemaphoreSlim _frameReady = new(0, int.MaxValue);

        // Cached parameter sets (VPS/SPS/PPS for H.265, SPS/PPS for H.264) — prepended to every IDR
        private byte[]? _parameterSets;
        private bool _parameterSetsInjected = false;

        public FfmpegEncoder(bool isH265, Action<byte[]> onJpegFrame, ILogger logger, int targetWidth = 640, int targetHeight = 360, int fps = 10)
        {
            _onJpegFrame = onJpegFrame;
            _logger = logger;
            try
            {
                // Align target dimensions to even numbers (required by FFmpeg's scale filter)
                int w = targetWidth;
                int h = targetHeight;
                if (w % 2 != 0) w--;
                if (h % 2 != 0) h--;

                // Let FFmpeg autodetermine framerate, but force output to mjpeg
                // For raw annexb, specifying exact format -f hevc / -f h264 helps FFmpeg lock on instantly
                string formatStr = isH265 ? "hevc" : "h264";

                // Resolve ffmpeg path: check next to the binary first (for server deployments),
                // then fall back to system PATH.
                string ffmpegExe = "ffmpeg";
                string localFfmpeg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
                if (File.Exists(localFfmpeg))
                {
                    ffmpegExe = localFfmpeg;
                }

                // H.265/HEVC streams from TVT P2P devices arrive without leading VPS/SPS/PPS in the
                // first packets. Use a larger probesize + max_error_rate=1 so FFmpeg keeps reading
                // until it finds a complete IDR keyframe rather than exiting immediately on decode errors.
                // H.264 is more forgiving and can use a minimal probesize.
                string ffmpegArgs;
                if (isH265)
                {
                    // HEVC: generous probesize, ignore errors, wait for full IDR before starting output
                    ffmpegArgs = $"-hide_banner -loglevel warning " +
                        $"-probesize 500000 -analyzeduration 500000 " +
                        $"-flags low_delay -fflags nobuffer+discardcorrupt+flush_packets " +
                        $"-err_detect ignore_err -max_error_rate 1.0 " +
                        $"-f {formatStr} -i pipe:0 " +
                        $"-an -vf \"fps={fps},scale={w}:{h}\" " +
                        $"-c:v mjpeg -q:v 16 -threads 1 -f mjpeg pipe:1";
                }
                else
                {
                    // H.264: minimal probesize for low latency
                    ffmpegArgs = $"-hide_banner -loglevel warning " +
                        $"-probesize 1024 -analyzeduration 0 " +
                        $"-flags low_delay -flags2 fast " +
                        $"-fflags nobuffer+discardcorrupt+flush_packets -err_detect ignore_err " +
                        $"-f {formatStr} -i pipe:0 " +
                        $"-an -vf \"fps={fps},scale={w}:{h}\" " +
                        $"-c:v mjpeg -q:v 16 -threads 1 -f mjpeg pipe:1";
                }

                var psi = new ProcessStartInfo(ffmpegExe)
                {
                    Arguments = ffmpegArgs,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };


                _process = Process.Start(psi);

                if (_process == null) throw new Exception("Failed to start ffmpeg process.");

                _process.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data) && !_isDisposed)
                    {
                        Console.WriteLine($"[FFmpeg_ERR] {e.Data}");
                    }
                };
                _process.BeginErrorReadLine();

                Task.Run(ReadOutputLoop);
                Task.Run(WriteInputLoop);
                _logger.LogInformation($"[FfmpegEncoder] Started FFmpeg encoding (codec: {formatStr}) PID={_process.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[FfmpegEncoder] Error spawning FFmpeg: {ex.Message}");
            }
        }

        /// <summary>
        /// Inject VPS/SPS/PPS parameter set NALUs that will be prepended to the
        /// first IDR keyframe written to FFmpeg. For H.265 streams from TVT P2P
        /// devices the parameter sets arrive in a separate "format" frame (type=5)
        /// before the first video frame, but FFmpeg's hevc demuxer may not receive
        /// them in the same read unless we prepend them to the IDR.
        /// </summary>
        public void SetParameterSets(byte[] paramNalus)
        {
            _parameterSets = paramNalus;
            _parameterSetsInjected = false;
        }

        public void WriteFrame(byte[] payload)
        {
            if (_isDisposed || _process == null || _process.HasExited) return;

            // Simple heuristic to detect if payload is an IDR keyframe
            bool isKeyframe = false;
            if (payload.Length > 4)
            {
                int scLen = (payload.Length > 2 && payload[2] == 1) ? 3 : 4;
                if (payload.Length > scLen)
                {
                    byte b1 = payload[scLen];
                    int naluHevc = (b1 >> 1) & 0x3F;
                    int naluAvc = b1 & 0x1F;
                    isKeyframe = (naluHevc >= 16 && naluHevc <= 23) || naluHevc >= 32 || naluAvc == 5 || naluAvc == 7 || naluAvc == 8;
                }
            }

            if (_dropUntilKeyframe)
            {
                if (!isKeyframe) return; // Keep dropping
                _dropUntilKeyframe = false; // Recovered at keyframe
            }

            // Keep queue small (30 frames ≈ 3s) so we stay real-time.
            // If FFmpeg is too slow to drain, drop until the next keyframe.
            if (_frameQueue.Count > 30)
            {
                _logger.LogWarning($"[FfmpegEncoder] Queue full, FFmpeg lagging. Dropping frames until next keyframe.");
                _dropUntilKeyframe = true;
                _frameQueue.Clear();
                return;
            }

            // Prepend cached parameter sets (VPS/SPS/PPS) to the first IDR keyframe.
            // This ensures FFmpeg has the codec context before decoding the first frame.
            byte[] finalPayload = payload;
            if (isKeyframe && _parameterSets != null && !_parameterSetsInjected)
            {
                _parameterSetsInjected = true;
                finalPayload = new byte[_parameterSets.Length + payload.Length];
                Buffer.BlockCopy(_parameterSets, 0, finalPayload, 0, _parameterSets.Length);
                Buffer.BlockCopy(payload, 0, finalPayload, _parameterSets.Length, payload.Length);
                _logger.LogInformation($"[FfmpegEncoder] Prepended {_parameterSets.Length}B parameter sets to first IDR keyframe ({payload.Length}B)");
            }

            _frameQueue.Enqueue(finalPayload);
            _frameReady.Release(); // Wake WriteInputLoop immediately
        }

        private async Task WriteInputLoop()
        {
            try
            {
                var stream = _process!.StandardInput.BaseStream;
                while (!_cts.Token.IsCancellationRequested && !_isDisposed && !_process.HasExited)
                {
                    // Wait (without CPU spin) until a frame is signalled or cancelled
                    await _frameReady.WaitAsync(_cts.Token).ConfigureAwait(false);

                    // Drain all available frames in a tight loop to keep FFmpeg fed
                    while (_frameQueue.TryDequeue(out byte[]? payload))
                    {
                        await stream.WriteAsync(payload, 0, payload.Length, _cts.Token).ConfigureAwait(false);
                    }
                    await stream.FlushAsync(_cts.Token).ConfigureAwait(false);
                }
            }
            catch (Exception) { /* Ignored */ }
        }

        public void WriteInput(byte[] payload) => WriteFrame(payload); // Alias for consistency

        private async Task ReadOutputLoop()
        {
            if (_process == null) return;
            var stream = _process.StandardOutput.BaseStream;
            byte[] buf = new byte[0];
            byte[] chunk = new byte[81920]; // 80kb buffer

            try
            {
                while (!_isDisposed && !_process.HasExited)
                {
                    int r = await stream.ReadAsync(chunk, 0, chunk.Length);
                    if (r <= 0) break;

                    int oldLen = buf.Length;
                    Array.Resize(ref buf, oldLen + r);
                    Buffer.BlockCopy(chunk, 0, buf, oldLen, r);

                    // Scan for JPEG SOI / EOI markers (FF D8 ... FF D9)
                    while (true)
                    {
                        int soi = -1;
                        for (int i = 0; i < buf.Length - 1; i++) { if (buf[i] == 0xFF && buf[i + 1] == 0xD8) { soi = i; break; } }
                        if (soi < 0) { buf = new byte[0]; break; }
                        
                        if (soi > 0)
                        {
                            // Discard garbage before SOI
                            byte[] nb = new byte[buf.Length - soi];
                            Buffer.BlockCopy(buf, soi, nb, 0, nb.Length);
                            buf = nb;
                            soi = 0;
                        }

                        int eoi = -1;
                        for (int i = 2; i < buf.Length - 1; i++) { if (buf[i] == 0xFF && buf[i + 1] == 0xD9) { eoi = i + 1; break; } }
                        if (eoi < 0) break; // Need more data

                        // We found a complete frame!
                        byte[] frame = new byte[eoi + 1];
                        Buffer.BlockCopy(buf, 0, frame, 0, frame.Length);
                        
                        // _logger.LogInformation($"[FfmpegEncoder] Frame out: {frame.Length} bytes");
                        _onJpegFrame?.Invoke(frame);

                        // Keep remainder
                        int rem = buf.Length - (eoi + 1);
                        if (rem > 0)
                        {
                            byte[] temp = new byte[rem];
                            Buffer.BlockCopy(buf, eoi + 1, temp, 0, rem);
                            buf = temp;
                        }
                        else
                        {
                            buf = new byte[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!_isDisposed) _logger.LogError($"[FfmpegEncoder] Read loop error: {ex.Message}");
            }
            
            int exitCode = -1;
            try { exitCode = _process.ExitCode; } catch { }
            _logger.LogInformation($"[FfmpegEncoder] Read loop ended. ExitCode={exitCode}");
            Console.WriteLine($"[FFmpeg_EXIT] ExitCode={exitCode}");
            Dispose();
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            try
            {
                _cts.Cancel();
                if (_process != null && !_process.HasExited)
                {
                    _process.Kill(true);
                    _process.Dispose();
                }
            }
            catch { }
        }
    }
}
