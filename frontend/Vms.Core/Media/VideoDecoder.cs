using System;
using System.Runtime.InteropServices;
using FFmpeg.AutoGen;

namespace Vms.Core.Media
{
    public unsafe class VideoDecoder : IDisposable
    {
        private AVCodecContext* _codecContext;
        private AVFrame* _frame;
        private bool _disposed;

        public VideoDecoder(AVCodecID codecId, int width, int height)
        {
            AVCodec* codec = ffmpeg.avcodec_find_decoder(codecId);
            if (codec == null) throw new Exception("Codec not found");

            _codecContext = ffmpeg.avcodec_alloc_context3(codec);
            _codecContext->width = width;
            _codecContext->height = height;

            if (ffmpeg.avcodec_open2(_codecContext, codec, null) < 0)
                throw new Exception("Could not open codec");

            _frame = ffmpeg.av_frame_alloc();
        }

        public bool Decode(AVPacket* pkt, out AVFrame* resultFrame)
        {
            resultFrame = null;
            if (_disposed) return false;

            int ret = ffmpeg.avcodec_send_packet(_codecContext, pkt);
            if (ret < 0) return false;

            ret = ffmpeg.avcodec_receive_frame(_codecContext, _frame);
            if (ret == 0)
            {
                resultFrame = _frame;
                return true;
            }

            return false;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            if (_codecContext != null)
            {
                fixed (AVCodecContext** ptr = &_codecContext)
                    ffmpeg.avcodec_free_context(ptr);
            }

            if (_frame != null)
            {
                fixed (AVFrame** ptr = &_frame)
                    ffmpeg.av_frame_free(ptr);
            }
        }
    }
}
