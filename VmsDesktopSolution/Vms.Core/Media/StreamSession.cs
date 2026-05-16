using System;
using System.Threading;
using System.Threading.Tasks;
using Vms.Core.Media;
using FFmpeg.AutoGen;

namespace Vms.Core.Media
{
    public class StreamSession : IDisposable
    {
        public string SessionKey { get; }
        public PacketQueue VideoQueue { get; }
        public VideoDecoder? Decoder { get; private set; }
        
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private bool _isRunning;

        public StreamSession(string deviceId, int channelId, int streamType)
        {
            SessionKey = $"{deviceId}-{channelId}-{streamType}";
            VideoQueue = new PacketQueue(200); // 200 packets buffer
        }

        public void Start()
        {
            if (_isRunning) return;
            _isRunning = true;

            // Media engine rule: Packet processing happens on background threads
            Task.Run(() => ProcessingLoop(_cts.Token));
        }

        private async Task ProcessingLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                bool hasPacket = false;
                unsafe
                {
                    AVPacket* pkt = VideoQueue.Dequeue();
                    if (pkt != null)
                    {
                        hasPacket = true;
                        // Processing logic here
                        ffmpeg.av_packet_unref(pkt);
                        ffmpeg.av_free(pkt);
                    }
                }

                if (!hasPacket)
                {
                    try { await Task.Delay(5, token); } catch { break; }
                }
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            VideoQueue.Dispose();
            Decoder?.Dispose();
        }
    }
}
