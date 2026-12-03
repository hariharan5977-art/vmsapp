using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Vms.Core.Models;
using Vms.SdkAdapter.Wrappers;

namespace Vms.Desktop.Wan
{
    /// <summary>
    /// Renders a WAN stream from a WebSocket to an HWND using local GPU graphics card.
    /// Handles both 5-byte and 9-byte packet headers dynamically.
    /// </summary>
    public class WanLiveStreamer : IDisposable
    {
        private string _wsUrl;
        private readonly IntPtr _hwnd;
        private readonly Action<string> _logger;
        private readonly Action<int>? _onDecoderCreateFailed;
        private ClientWebSocket? _ws;
        private CancellationTokenSource? _cts;
        private PendingVideoFrame? _pendingFrame;
        private readonly object _renderLock = new object();
        private bool _isRenderingActive;

        // Native client-side decoding & display engine state
        private int _decoderId = -1;
        private int _codecType = -1; // 0=H264, 1=H265
        private byte[]? _yuvBuffer;
        private int _displayPort = -1;
        private static int _globalPortCounter = 1000;
        private int _frameRxCount = 0;
        private bool _decoderFailureNotified;
        private int _lastKnownW = 0;   // cached frame width  — bridge may send 0 sporadically
        private int _lastKnownH = 0;   // cached frame height — avoids green screen from zero-size decode

        // Audio playback state
        private volatile bool _isMuted = true;
        private NAudio.Wave.WaveOutEvent? _audioPlayer;
        private NAudio.Wave.BufferedWaveProvider? _audioBuffer;

        private class PendingVideoFrame
        {
            public byte[] Data { get; }
            public int Width { get; }
            public int Height { get; }
            public bool IsH265 { get; }
            public bool IsJpeg { get; }

            public PendingVideoFrame(byte[] data, int width, int height, bool isH265)
            {
                Data = data;
                Width = width;
                Height = height;
                IsH265 = isH265;
                IsJpeg = false;
            }

            public PendingVideoFrame(byte[] jpegData)
            {
                Data = jpegData;
                Width = 0;
                Height = 0;
                IsH265 = false;
                IsJpeg = true;
            }
        }

        public WanLiveStreamer(string wsUrl, IntPtr hwnd, Action<string> logger, Action<int>? onDecoderCreateFailed = null)
        {
            _wsUrl = wsUrl;
            _hwnd = hwnd;
            _logger = logger;
            _onDecoderCreateFailed = onDecoderCreateFailed;
        }

        public async Task SwitchUrlAsync(string newWsUrl)
        {
            _logger($"[WanStream] Switching WS URL to {newWsUrl} (existing decoder and display port stay active)");
            
            // 1. Cancel and dispose the active WebSocket reader loop
            var oldCts = _cts;
            _cts = null;
            oldCts?.Cancel();

            var oldWs = _ws;
            _ws = null;
            if (oldWs != null)
            {
                try { await oldWs.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "Switching", CancellationToken.None); } catch {}
                try { oldWs.Dispose(); } catch {}
            }

            // 2. Reset frame count for logging purposes
            _frameRxCount = 0;

            // 3. Update the URL and restart the connect/stream loop
            _wsUrl = newWsUrl;
            _cts = new CancellationTokenSource();
            
            var token = _cts.Token;
            _ = Task.Run(() => ConnectAndStreamAsync(token));
        }

        public void Start()
        {
            try
            {
                // Ensure native video display engine is initialized locally
                try { NativePlayerSdk.VA_Dec_Init(); } catch { }
                NativePlayerSdk.DISPLAY_Init();
                _displayPort = Interlocked.Increment(ref _globalPortCounter) % 64;
                int setPortRes = NativePlayerSdk.DISPLAY_SetDisplayPort(_displayPort, _hwnd, 0);
                _logger($"[WanStream] Allocated DisplayPort: {_displayPort} bound to HWND: {_hwnd}. SetDisplayPort result: {setPortRes}");
            }
            catch (Exception ex)
            {
                _logger($"[WanStream] DISPLAY_SetDisplayPort failed: {ex.Message}");
            }

            _cts = new CancellationTokenSource();
            Task.Run(() => ConnectAndStreamAsync(_cts.Token));
        }

        private async Task ConnectAndStreamAsync(CancellationToken ct)
        {
            _ws = new ClientWebSocket();
            _ws.Options.SetRequestHeader("X-Internal-Relay", "1");

            try
            {
                _logger($"[WanStream] Connecting to {_wsUrl}...");
                await _ws.ConnectAsync(new Uri(_wsUrl), ct);
                _logger($"[WanStream] Connected to WAN Gateway!");

                byte[] chunk = new byte[64 * 1024]; // 64KB receive chunk
                using var msgStream = new System.IO.MemoryStream(512 * 1024);

                while (_ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
                {
                    msgStream.SetLength(0);
                    WebSocketReceiveResult result;
                    do
                    {
                        result = await _ws.ReceiveAsync(new ArraySegment<byte>(chunk), ct);
                        if (result.MessageType == WebSocketMessageType.Close) goto done;
                        if (result.Count > 0)
                            msgStream.Write(chunk, 0, result.Count);
                    }
                    while (!result.EndOfMessage && _ws.State == WebSocketState.Open);

                    long msgLen = msgStream.Length;
                    if (msgLen < 5) continue;

                    byte[] msgBytes = msgStream.GetBuffer();
                    byte type = msgBytes[0];
                    int dataLen = BitConverter.ToInt32(msgBytes, 1);

                    // Dynamic header length: 9 bytes for raw video types (1 or 4), 5 bytes for audio/mic/jpeg
                    int headerLen = (type == 1 || type == 4) ? 9 : 5;
                    if (msgLen < headerLen || dataLen <= 0 || dataLen > msgLen - headerLen)
                    {
                        _logger($"[WanStream] Invalid packet: type={type} declaredLen={dataLen} msgLen={msgLen}");
                        continue;
                    }

                    if (type == 1 || type == 4) // Raw Video (1 = H264, 4 = H265)
                    {
                        ushort wRaw = BitConverter.ToUInt16(msgBytes, 5);
                        ushort hRaw = BitConverter.ToUInt16(msgBytes, 7);

                        // Cache the last known valid dimensions. The TVT SDK callback sometimes
                        // returns 0x0 for fi.width/fi.height, which causes a zero-size YUV buffer
                        // and produces an all-green frame. Use the cached value as fallback.
                        if (wRaw > 0 && hRaw > 0) { _lastKnownW = wRaw; _lastKnownH = hRaw; }
                        int w = _lastKnownW > 0 ? _lastKnownW : 1920;
                        int h = _lastKnownH > 0 ? _lastKnownH : 1080;

                        byte[] frameData = new byte[dataLen];
                        Buffer.BlockCopy(msgBytes, headerLen, frameData, 0, dataLen);
                        int fc = Interlocked.Increment(ref _frameRxCount);

                        if (fc <= 10)
                            _logger($"[WanStream] Frame#{fc} rx type={type} len={dataLen} headerDim={wRaw}x{hRaw} useDim={w}x{h}");
                        QueueVideoFrame(frameData, w, h, isH265: (type == 4));
                    }
                    else if (type == 7)
                    {
                        byte[] jpegData = new byte[dataLen];
                        Buffer.BlockCopy(msgBytes, headerLen, jpegData, 0, dataLen);
                        int fc = Interlocked.Increment(ref _frameRxCount);
                        if (fc <= 10)
                            _logger($"[WanStream] Frame#{fc} rx type=7 len={dataLen} JPEG");
                        QueueJpegFrame(jpegData);
                    }
                    else if (type == 2)
                    {
                        byte[] audioData = new byte[dataLen];
                        Buffer.BlockCopy(msgBytes, headerLen, audioData, 0, dataLen);
                        _logger($"[WanStream] Audio packet rx: len={dataLen} (IsMuted={_isMuted})");
                        PlayAudioFrame(audioData);
                    }
                }

                done:;
            }
            catch (OperationCanceledException)
            {
                // Normal cancellation
            }
            catch (Exception ex)
            {
                _logger($"[WanStream] Error: {ex.Message}");
            }
            finally
            {
                _logger("[WanStream] Stream stopped.");
            }
        }

        private void QueueVideoFrame(byte[] data, int w, int h, bool isH265)
        {
            lock (_renderLock)
            {
                _pendingFrame = new PendingVideoFrame(data, w, h, isH265);
                if (!_isRenderingActive)
                {
                    _isRenderingActive = true;
                    Task.Run(RenderLoopAsync);
                }
            }
        }

        private void QueueJpegFrame(byte[] jpegData)
        {
            lock (_renderLock)
            {
                _pendingFrame = new PendingVideoFrame(jpegData);
                if (!_isRenderingActive)
                {
                    _isRenderingActive = true;
                    Task.Run(RenderLoopAsync);
                }
            }
        }

        public bool IsMuted
        {
            get => _isMuted;
            set
            {
                _isMuted = value;
                SyncAudioPlayerState();
            }
        }

        private void SyncAudioPlayerState()
        {
            try
            {
                if (_audioPlayer != null)
                {
                    if (_isMuted)
                    {
                        _audioPlayer.Pause();
                    }
                    else
                    {
                        _audioPlayer.Play();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger($"[WanStream] SyncAudioPlayerState failed: {ex.Message}");
            }
        }

         private void PlayAudioFrame(byte[] g711Data)
        {
            try
            {
                if (_isMuted) return;

                if (_audioBuffer == null)
                {
                    _logger($"[WanStream] Creating NAudio BufferedWaveProvider...");
                    var format = new NAudio.Wave.WaveFormat(8000, 16, 1);
                    _audioBuffer = new NAudio.Wave.BufferedWaveProvider(format)
                    {
                        DiscardOnBufferOverflow = true,
                        BufferLength = 32000
                    };
                }

                if (_audioPlayer == null)
                {
                    _logger($"[WanStream] Creating NAudio WaveOutEvent...");
                    _audioPlayer = new NAudio.Wave.WaveOutEvent();
                    _audioPlayer.Init(_audioBuffer);
                    _audioPlayer.Play();
                    _logger($"[WanStream] NAudio WaveOutEvent started successfully.");
                }

                int samplesCount = g711Data.Length;
                byte[] pcmBytes = new byte[samplesCount * 2];
                for (int i = 0; i < samplesCount; i++)
                {
                    short sample = NAudio.Codecs.ALawDecoder.ALawToLinearSample(g711Data[i]);
                    pcmBytes[i * 2] = (byte)(sample & 0xFF);
                    pcmBytes[i * 2 + 1] = (byte)((sample >> 8) & 0xFF);
                }

                _audioBuffer.AddSamples(pcmBytes, 0, pcmBytes.Length);
            }
            catch (Exception ex)
            {
                _logger($"[WanStream] PlayAudioFrame failed: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private async Task RenderLoopAsync()
        {
            try
            {
                while (true)
                {
                    PendingVideoFrame? frameToRender = null;
                    lock (_renderLock)
                    {
                        frameToRender = _pendingFrame;
                        _pendingFrame = null;
                        if (frameToRender == null)
                        {
                            _isRenderingActive = false;
                            break;
                        }
                    }

                    ProcessVideoFrame(frameToRender);
                    await Task.Yield();
                }
            }
            catch (Exception ex)
            {
                _logger($"[WanStream] Render loop exception: {ex.Message}");
                lock (_renderLock)
                {
                    _isRenderingActive = false;
                }
            }
        }

        private string? _snapshotRequestPath;

        public bool CaptureSnapshot(string filePath)
        {
            _snapshotRequestPath = filePath;
            return true;
        }

        private void ProcessVideoFrame(PendingVideoFrame frame)
        {
            if (_hwnd == IntPtr.Zero) return;

            try
            {
                if (frame.IsJpeg)
                {
                    RenderJpegFrame(frame.Data);
                    return;
                }

                int codecType = frame.IsH265 ? 1 : 0;
                if (EnsureDecoder(codecType))
                {
                    int w = frame.Width;
                    int h = frame.Height;

                    // Guard: never decode into a zero-size buffer — that causes an all-green frame.
                    // The bridge sometimes sends w=0,h=0 on the first few frames before the SDK
                    // callback populates fi.width/fi.height. Skip those frames entirely.
                    if (w <= 0 || h <= 0)
                    {
                        _logger($"[WanStream] Skipping frame with invalid dimensions {w}x{h} — waiting for first valid SPS frame.");
                        return;
                    }

                    int bufSize = w * h * 3 / 2;
                    if (_yuvBuffer == null || _yuvBuffer.Length < bufSize)
                        _yuvBuffer = new byte[bufSize];

                    int outLen = _yuvBuffer.Length;
                    unsafe
                    {
                        fixed (byte* pIn = frame.Data)
                        fixed (byte* pOut = _yuvBuffer)
                        {
                            int r = NativePlayerSdk.VA_Dec_DecodeVideo(_decoderId, (IntPtr)pIn, frame.Data.Length, (IntPtr)pOut, ref outLen);
                            _logger($"[WanStream] Frame decode result: r={r}, outLen={outLen} (inLen={frame.Data.Length}) YUV[0-5]: {_yuvBuffer?[0]},{_yuvBuffer?[1]},{_yuvBuffer?[2]},{_yuvBuffer?[3]},{_yuvBuffer?[4]},{_yuvBuffer?[5]}");
                            if (r != 0 && r != -103)
                            {
                                _logger($"[WanStream] Decode failed! r={r}, inLen={frame.Data.Length}");
                            }
                            else if (outLen == 0)
                            {
                                // normal for SPS/PPS or some frames
                                // _logger($"[WanStream] Decode success but outLen=0 (inLen={frame.Data.Length})");
                            }
                            else if ((r == 0 || r == -103) && outLen > 0)
                            {
                                // Capture snapshot on demand
                                if (!string.IsNullOrEmpty(_snapshotRequestPath))
                                {
                                    try
                                    {
                                        using var bmp = Yuv420pToBitmap(_yuvBuffer, w, h);
                                        bmp.Save(_snapshotRequestPath, ImageFormat.Jpeg);
                                        _logger($"[WanStream] Snapshot saved: {_snapshotRequestPath}");
                                    }
                                    catch (Exception snapEx)
                                    {
                                        _logger($"[WanStream] Snapshot capture error: {snapEx.Message}");
                                    }
                                    _snapshotRequestPath = null;
                                }

                                // D3D11 hardware-accelerated video rendering using systems graphics card
                                int displayRes = NativePlayerSdk.DISPLAY_VideoOut(_displayPort, (IntPtr)pOut, outLen, w, h, 1);
                                if (displayRes != 0)
                                {
                                    // Fallback to GDI rendering if hardware display port fails or is not bound
                                    try
                                    {
                                        using var bmp = Yuv420pToBitmap(_yuvBuffer, w, h);
                                        GetClientRect(_hwnd, out var rect);
                                        int width = Math.Max(1, rect.Right - rect.Left);
                                        int height = Math.Max(1, rect.Bottom - rect.Top);
                                        using var g = Graphics.FromHwnd(_hwnd);
                                        g.DrawImage(bmp, 0, 0, width, height);
                                    }
                                    catch (Exception renderEx)
                                    {
                                        _logger($"[WanStream] GDI fallback render failed: {renderEx.Message}");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger($"[WanStream] ProcessVideoFrame exception: {ex.Message}");
            }
        }

        private void RenderJpegFrame(byte[] jpegData)
        {
            try
            {
                using var ms = new System.IO.MemoryStream(jpegData, writable: false);
                using var image = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: false);
                GetClientRect(_hwnd, out var rect);
                int width = Math.Max(1, rect.Right - rect.Left);
                int height = Math.Max(1, rect.Bottom - rect.Top);

#pragma warning disable CA1416
                using var g = Graphics.FromHwnd(_hwnd);
                g.DrawImage(image, 0, 0, width, height);
#pragma warning restore CA1416

                if (!string.IsNullOrEmpty(_snapshotRequestPath))
                {
                    try
                    {
                        System.IO.File.WriteAllBytes(_snapshotRequestPath, jpegData);
                        _logger($"[WanStream] Snapshot saved: {_snapshotRequestPath}");
                    }
                    catch (Exception snapEx)
                    {
                        _logger($"[WanStream] Snapshot capture error: {snapEx.Message}");
                    }

                    _snapshotRequestPath = null;
                }
            }
            catch (Exception ex)
            {
                _logger($"[WanStream] JPEG render failed: {ex.Message}");
            }
        }


        private bool EnsureDecoder(int codecType)
        {
            if (_decoderId >= 0 && _codecType == codecType) return true;
            if (_decoderId >= 0)
            {
                try { NativePlayerSdk.VA_Dec_DestroyDecoder(_decoderId); } catch {}
            }
            _decoderId = -1;
            int id = -1;
            try { NativePlayerSdk.VA_Dec_Init(); } catch { }
            int r = NativePlayerSdk.VA_Dec_CreateDecoder(ref id, codecType);
            if ((r == 0 || r == -103) && id >= 0)
            {
                _decoderId = id;
                _codecType = codecType;
                _logger($"[WanStream] VA_Dec_CreateDecoder OK (r={r}): id={id} codec={(codecType == 0 ? "H264" : "H265")}");
                return true;
            }
            _logger($"[WanStream] VA_Dec_CreateDecoder FAILED: r={r} codec={codecType}");
            if (!_decoderFailureNotified)
            {
                _decoderFailureNotified = true;
                try { _onDecoderCreateFailed?.Invoke(codecType); } catch { }
            }
            return false;
        }

        private static Bitmap Yuv420pToBitmap(byte[] yuv, int width, int height)
        {
            var bmp = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            var bmpData = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                int ySize = width * height;
                int uvSize = ySize / 4;
                unsafe
                {
                    byte* pBmp = (byte*)bmpData.Scan0;
                    fixed (byte* pYuv = yuv)
                    {
                        for (int y = 0; y < height; y++)
                        {
                            int yRowOffset = y * width;
                            int uvRowOffset = (y / 2) * (width / 2);
                            byte* pRow = pBmp + y * bmpData.Stride;

                            for (int x = 0; x < width; x++)
                            {
                                int Y = pYuv[yRowOffset + x];
                                int U = pYuv[ySize + uvRowOffset + (x / 2)] - 128;
                                int V = pYuv[ySize + uvSize + uvRowOffset + (x / 2)] - 128;

                                int r = (int)(Y + 1.402 * V);
                                int g = (int)(Y - 0.344 * U - 0.714 * V);
                                int b = (int)(Y + 1.772 * U);

                                pRow[x * 3] = (byte)Math.Clamp(b, 0, 255);     // Blue
                                pRow[x * 3 + 1] = (byte)Math.Clamp(g, 0, 255); // Green
                                pRow[x * 3 + 2] = (byte)Math.Clamp(r, 0, 255); // Red
                            }
                        }
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(bmpData);
            }
            return bmp;
        }

        public void Stop()
        {
            _cts?.Cancel();
            _ws?.Dispose();

            if (_decoderId >= 0)
            {
                try { NativePlayerSdk.VA_Dec_DestroyDecoder(_decoderId); } catch {}
                _decoderId = -1;
            }
            if (_displayPort >= 0)
            {
                try { NativePlayerSdk.DISPLAY_Stop(_displayPort); } catch {}
                _displayPort = -1;
            }

            if (_audioPlayer != null)
            {
                try { _audioPlayer.Stop(); } catch {}
                try { _audioPlayer.Dispose(); } catch {}
                _audioPlayer = null;
            }
            _audioBuffer = null;
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public void Dispose() => Stop();
    }
}
