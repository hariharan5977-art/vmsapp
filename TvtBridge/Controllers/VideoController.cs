using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideoController : ControllerBase
    {
        private readonly ILogger<VideoController> _logger;

        public VideoController(ILogger<VideoController> logger)
        {
            _logger = logger;
        }

        [HttpGet("proxy")]
        public async Task ProxyMjpeg([FromQuery] string rtspUrl)
        {
            if (string.IsNullOrEmpty(rtspUrl))
            {
                Response.StatusCode = 400;
                return;
            }

            _logger.LogInformation($"[VideoProxy] Starting MJPEG proxy: {rtspUrl}");
            Response.ContentType = "multipart/x-mixed-replace; boundary=ffmpeg";

            var processStartInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $"-rtsp_transport tcp -i \"{rtspUrl}\" -f mpjpeg -q:v 3 -r 15 -",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(processStartInfo);
            if (process == null) { Response.StatusCode = 500; return; }
            _ = Task.Run(async () => { try { using var reader = process.StandardError; while (await reader.ReadLineAsync() != null); } catch { } });

            await process.StandardOutput.BaseStream.CopyToAsync(Response.Body, HttpContext.RequestAborted);
        }

        [HttpGet("stream")]
        public async Task ProxyFmp4([FromQuery] string rtspUrl)
        {
            if (string.IsNullOrEmpty(rtspUrl))
            {
                Response.StatusCode = 400;
                return;
            }

            _logger.LogInformation($"[VideoProxy] Starting fMP4 stream (with audio): {rtspUrl}");

            // Fragmented MP4 is best for Low Latency Live streaming with Audio in HTML5 video tags
            Response.ContentType = "video/mp4";
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");

            var processStartInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                // copy v:copy is fastest. -tune zerolatency + -fflags nobuffer is critical for low latency
                Arguments = $"-rtsp_transport tcp -fflags nobuffer -probesize 32 -analyzeduration 0 -i \"{rtspUrl}\" -c:v copy -c:a aac -ar 44100 -ac 2 -f mp4 -movflags frag_keyframe+empty_moov+default_base_moof+faststart -tune zerolatency -",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(processStartInfo);
            if (process == null) { Response.StatusCode = 500; return; }
            _ = Task.Run(async () => { try { using var reader = process.StandardError; string? l; while ((l = await reader.ReadLineAsync()) != null) _logger.LogDebug($"[FFMPEG-fMP4] {l}"); } catch { } });

            await process.StandardOutput.BaseStream.CopyToAsync(Response.Body, HttpContext.RequestAborted);
        }
    }
}
