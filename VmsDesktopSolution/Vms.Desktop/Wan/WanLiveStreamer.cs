using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Vms.Core.Models;

namespace Vms.Desktop.Wan
{
    /// <summary>
    /// Renders a WAN stream from a WebSocket to an HWND using GDI.
    /// Handles the 5-byte packet header [Type(1) | Len(4) | Data].
    /// </summary>
    public class WanLiveStreamer : IDisposable
    {
        private readonly string _wsUrl;
        private readonly IntPtr _hwnd;
        private readonly Action<string> _logger;
        private ClientWebSocket? _ws;
        private CancellationTokenSource? _cts;

        public WanLiveStreamer(string wsUrl, IntPtr hwnd, Action<string> logger)
        {
            _wsUrl = wsUrl;
            _hwnd = hwnd;
            _logger = logger;
        }

        public void Start()
        {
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

                byte[] headerBuf = new byte[5];
                byte[] payloadBuf = new byte[1024 * 1024]; // 1MB for large JPEGs

                while (_ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
                {
                    // 1. Read 5-byte header
                    if (!await ReadExactAsync(_ws, headerBuf, 5, ct)) break;

                    byte type = headerBuf[0];
                    int len = BitConverter.ToInt32(headerBuf, 1);

                    if (len <= 0 || len > payloadBuf.Length)
                    {
                        _logger($"[WanStream] Invalid packet length: {len}");
                        continue;
                    }

                    // 2. Read 'len' bytes payload
                    if (!await ReadExactAsync(_ws, payloadBuf, len, ct)) break;

                    // 3. Process Payload
                    if (type == 1) // Video (JPEG)
                    {
                        RenderJpegToHwnd(payloadBuf, len);
                    }
                    else if (type == 2) // Audio (G.711) - TODO: Play via NAudio if needed
                    {
                        // Audio processing would go here
                    }
                }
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

        private async Task<bool> ReadExactAsync(ClientWebSocket ws, byte[] buffer, int count, CancellationToken ct)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer, totalRead, count - totalRead), ct);
                if (result.MessageType == WebSocketMessageType.Close) return false;
                totalRead += result.Count;
            }
            return true;
        }

        private void RenderJpegToHwnd(byte[] jpegData, int length)
        {
            if (_hwnd == IntPtr.Zero) return;

            try
            {
                using var ms = new System.IO.MemoryStream(jpegData, 0, length);
                using var bmp = new Bitmap(ms);

                GetWindowRect(_hwnd, out var rect);
                int w = rect.Right - rect.Left;
                int h = rect.Bottom - rect.Top;
                if (w <= 0 || h <= 0) return;

                if (!IsWindow(_hwnd)) return;
                using var g = Graphics.FromHwnd(_hwnd);
                // DrawImage scales automatically to fit the tile
                g.DrawImage(bmp, 0, 0, w, h);
            }
            catch { /* Ignore draw errors */ }
        }

        public void Stop()
        {
            _cts?.Cancel();
            _ws?.Dispose();
        }

        public void Dispose() => Stop();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }
    }
}
