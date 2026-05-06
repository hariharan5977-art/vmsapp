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

        public FfmpegEncoder(bool isH265, Action<byte[]> onJpegFrame, ILogger logger, int targetWidth = 1280, int targetHeight = 720)
        {
            _onJpegFrame = onJpegFrame;
            _logger = logger;
            try
            {
                // Let FFmpeg autodetermine framerate, but force output to mjpeg
                // For raw annexb, specifying exact format -f hevc / -f h264 helps FFmpeg lock on instantly
                string formatStr = isH265 ? "hevc" : "h264";

                var psi = new ProcessStartInfo("ffmpeg")
                {
                    // PERFORMANCE: Minimal probesize and analyzeduration to eliminate start-up/buffer delay
                    // Using -q:v 11 for a balance of speed and quality. -tune zerolatency for streaming.
                    Arguments = $"-hide_banner -loglevel warning -probesize 1024 -analyzeduration 0 -flags low_delay -flags2 fast -fflags nobuffer+discardcorrupt+flush_packets -err_detect ignore_err -f {formatStr} -i pipe:0 -an -c:v mjpeg -q:v 11 -preset ultrafast -tune zerolatency -threads 1 -f mjpeg pipe:1",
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
                _logger.LogInformation($"[FfmpegEncoder] Started FFmpeg encoding (codec: {formatStr}) PID={_process.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[FfmpegEncoder] Error spawning FFmpeg: {ex.Message}");
            }
        }

        public void WriteFrame(byte[] payload)
        {
            if (_isDisposed || _process == null || _process.HasExited) return;

            try
            {
                var stream = _process.StandardInput.BaseStream;
                stream.Write(payload, 0, payload.Length);
                stream.Flush();
            }
            catch (Exception) { /* Ignored if broken pipe */ }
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
