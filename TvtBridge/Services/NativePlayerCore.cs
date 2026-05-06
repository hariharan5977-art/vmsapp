using System;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using TvtVms.Video;
using TvtVms.Core.Sdk;
using TvtBridge.Sdk;

namespace TvtBridge.Services
{
    public interface INativePlayerCore : IDisposable
    {
        void Start(IntPtr windowHandle, int width, int height);
        void Stop();
        void InputVideoData(byte[] data, int length, int width, int height, bool isIFrame = false);
        void InputAudioData(byte[] data, int length);
        void SetPlaybackMode(bool isPlayback);
        void Flush();
    }
    public class NativePlayerCore : INativePlayerCore
    {
        private readonly ILogger<NativePlayerCore> _logger;
        private IntPtr _hwnd;
        private int _decoderId = -1;
        private int _displayPort = -1;
        private bool _isStarted;
        private CodecType _currentCodec = CodecType.Unknown;
        private int _width, _height;
        private byte[]? _yuvBuffer;
        private static int _portCounter = 0;

        public NativePlayerCore(ILogger<NativePlayerCore> logger)
        {
            _logger = logger;
            _displayPort = System.Threading.Interlocked.Increment(ref _portCounter);
        }

        public void Start(IntPtr windowHandle, int width, int height)
        {
            _hwnd = windowHandle;
            _width = width;
            _height = height;
            _isStarted = true;
            
            // Note: Actual decoder creation happens on first data packet when we know the codec
            _logger.LogInformation($"[NativePlayer] Pipeline initialized for port {_displayPort}, HWND {_hwnd}");
        }

        private void EnsureDecoder(CodecType codec)
        {
            if (_decoderId != -1 && _currentCodec == codec) return;

            if (_decoderId != -1) NativePlayerSDK.VA_Dec_DestroyDecoder(_decoderId);

            int type = (codec == CodecType.H265) ? 1 : 0;
            int result = NativePlayerSDK.VA_Dec_CreateDecoder(ref _decoderId, type);
            
            if (result == 0)
            {
                _currentCodec = codec;
                _logger.LogInformation($"[NativePlayer] Created {codec} decoder (ID: {_decoderId})");
                
                // Bind decoder output to display port
                NativeMethods.DISPLAY_SetDisplayPort(_displayPort, _hwnd, 0);
            }
            else
            {
                _logger.LogError($"[NativePlayer] Failed to create decoder: {result}");
            }
        }

        public void Stop()
        {
            _isStarted = false;
            Dispose();
        }

        public void SetPlaybackMode(bool isPlayback) { }

        public void InputVideoData(byte[] data, int length, int width, int height, bool isIFrame = false)
        {
            if (!_isStarted) return;

            // 1. Detect Codec from NAL
            var codec = _currentCodec;
            if (isIFrame) {
                if (NalParser.IsIFrame_H265(data, 0)) codec = CodecType.H265;
                else if (NalParser.IsIFrame_H264(data, 0)) codec = CodecType.H264;
            }
            if (codec == CodecType.Unknown) codec = CodecType.H264;

            EnsureDecoder(codec);
            if (_decoderId == -1) return;

            // 2. Decode and Render
            unsafe
            {
                fixed (byte* pInput = data)
                {
                    int bufferSizeNeeded = width * height * 3 / 2;
                    if (_yuvBuffer == null || _yuvBuffer.Length < bufferSizeNeeded)
                    {
                        _yuvBuffer = new byte[bufferSizeNeeded];
                        _logger.LogInformation($"[NativePlayer] Allocated YUV buffer: {width}x{height}");
                    }

                    fixed (byte* pOutput = _yuvBuffer)
                    {
                        int outputLen = _yuvBuffer.Length;
                        int ret = NativePlayerSDK.VA_Dec_DecodeVideo(_decoderId, (IntPtr)pInput, length, (IntPtr)pOutput, ref outputLen);
                        
                        if (ret == 0 && outputLen > 0)
                        {
                            // 3. Render to Display Port
                            NativePlayerSDK.DISPLAY_VideoOut(_displayPort, (IntPtr)pOutput, outputLen, width, height, 0); // 0 = YUV420P
                        }
                    }
                }
            }
        }

        public void InputAudioData(byte[] data, int length) { }

        public void Flush() { }

        public void Dispose()
        {
            if (_decoderId != -1)
            {
                NativePlayerSDK.VA_Dec_DestroyDecoder(_decoderId);
                _decoderId = -1;
            }
            NativeMethods.DISPLAY_Stop(_displayPort);
        }
    }

    // Helper to expose the native methods if they were missing from the wrapper
    internal static class NativeMethods
    {
        [DllImport("VideoDisplaySDK.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int DISPLAY_SetDisplayPort(int port, IntPtr hWnd, int reserved);
        
        [DllImport("VideoDisplaySDK.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int DISPLAY_Stop(int port);
    }
}
