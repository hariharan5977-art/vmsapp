using System;
using System.Collections.Concurrent;
using FFmpeg.AutoGen;

namespace Vms.Core.Media
{
    public unsafe class PacketQueue : IDisposable
    {
        // Use IntPtr to store AVPacket* in ConcurrentQueue to avoid CS0306
        private readonly ConcurrentQueue<IntPtr> _queue = new ConcurrentQueue<IntPtr>();
        private readonly int _maxSize;
        private bool _disposed;

        public PacketQueue(int maxSize = 100)
        {
            _maxSize = maxSize;
        }

        public void Enqueue(AVPacket* pkt)
        {
            if (_disposed) return;

            // Bounded ring buffer logic
            if (_queue.Count >= _maxSize)
            {
                if (_queue.TryDequeue(out var oldPtr))
                {
                    AVPacket* oldPkt = (AVPacket*)oldPtr;
                    ffmpeg.av_packet_unref(oldPkt);
                    ffmpeg.av_free(oldPkt);
                }
            }

            AVPacket* newPkt = ffmpeg.av_packet_alloc();
            ffmpeg.av_packet_ref(newPkt, pkt);
            _queue.Enqueue((IntPtr)newPkt);
        }

        public AVPacket* Dequeue()
        {
            if (_queue.TryDequeue(out var ptr))
                return (AVPacket*)ptr;
            return null;
        }

        public int Count => _queue.Count;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            while (_queue.TryDequeue(out var ptr))
            {
                AVPacket* pkt = (AVPacket*)ptr;
                ffmpeg.av_packet_unref(pkt);
                ffmpeg.av_free(pkt);
            }
        }
    }
}
