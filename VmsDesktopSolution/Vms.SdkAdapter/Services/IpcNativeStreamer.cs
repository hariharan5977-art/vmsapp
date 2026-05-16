// =============================================================================
// ⚠️  STABLE PIPELINE — DO NOT MODIFY WITHOUT RUNNING FULL STREAMING TESTS
//    IPC Camera Streaming via OpenCV VideoCapture (RTSP/H264/H265)
//    Uses: opencv_videoio_ffmpeg490_64.dll (bundled — no FFmpeg DLLs needed)
//    Snapshot: VmsDesktopSolution\_StreamingCore\stable\IpcNativeStreamer.cs
//    Last verified: Working — RTSP probe with credential fallback
// =============================================================================
using System;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using NAudio.Wave;
using OpenCvSharp;
using Vms.Core.Models;
using Vms.Core.Services;

namespace Vms.SdkAdapter.Unified
{
    /// <summary>
    /// Streams video from an IPC camera via RTSP using OpenCV VideoCapture.
    /// OpenCV's videoio includes a bundled FFmpeg (opencv_videoio_ffmpeg490_64.dll)
    /// which handles RTSP/H.264/H.265 natively — no separate FFmpeg DLLs needed.
    /// </summary>
    public class NativeIpcStreamer : IDisposable
    {
        private readonly DeviceInfo _device;
        private readonly IDeviceService _deviceService;
        private readonly IntPtr _hwnd;
        private volatile bool _isRunning;
        private volatile bool _isMuted = true;
        private Thread? _thread;

        public bool IsMuted
        {
            get => _isMuted;
            set { _isMuted = value; Log($"[IsMuted] Changed to {value}"); }
        }

        private readonly int _channelIndex;

        // RTSP paths to probe for different camera brands, formatted dynamically
        private string[] GetRtspPaths(int channelOffset)
        {
            return new[]
            {
                $"/chID={channelOffset}&streamType=main&linkType=tcp", // TVT Main
                $"/ch{channelOffset:D2}/0",                              // TVT Alternate
                $"/cam/realmonitor?channel={channelOffset}&subtype=0", // Dahua
                $"/Streaming/Channels/{channelOffset}01",              // Hikvision
                "/profile1",                            // ONVIF Generic
                "/profile2",
                $"/h264/ch{channelOffset}/main/av_stream",
                $"/live/ch{(channelOffset-1):D2}_0",
                $"/11",
                ""
            };
        }

        public NativeIpcStreamer(DeviceInfo device, int channelIndex, IDeviceService deviceService, IntPtr hwnd)
        {
            _device = device;
            _channelIndex = channelIndex;
            _deviceService = deviceService;
            _hwnd = hwnd;
        }

        public void Start()
        {
            _isRunning = true;
            _thread = new Thread(StreamLoop) { IsBackground = true, Name = $"OpenCV_IPC_{_device.Name}" };
            _thread.Start();
        }

        private void Log(string msg)
        {
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ipc_debug.log");
                System.IO.File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}\n");
            }
            catch { }
        }

        private void StreamLoop()
        {
            VideoCapture? cap = null;
            try
            {
                Log($"[StreamLoop] Starting OpenCV probe for: {_device.Name} ({_device.IpAddress})");

                string[] users  = { _device.Username, "admin" };
                string[] passes = { _device.Password, "123456", "12345", "admin", "admin123", "" };

                string? successUrl = null;

                foreach (var user in users)
                {
                    if (!_isRunning) return;
                    if (string.IsNullOrWhiteSpace(user)) continue;

                    foreach (var pass in passes)
                    {
                        if (!_isRunning) return;

                        var rtspPaths = GetRtspPaths(_channelIndex + 1);
                        foreach (var path in rtspPaths)
                        {
                            if (!_isRunning) return;

                            string url = $"rtsp://{user}:{pass}@{_device.IpAddress}:554{path}";
                            Log($"[StreamLoop] Trying: rtsp://{user}:***@{_device.IpAddress}:554{path}");

                            try
                            {
                                var testCap = new VideoCapture();
                                // Set RTSP transport to TCP before opening
                                testCap.Set(VideoCaptureProperties.FourCC, VideoWriter.FourCC('H', '2', '6', '4'));
                                bool opened = testCap.Open(url, VideoCaptureAPIs.FFMPEG);

                                if (opened && testCap.IsOpened())
                                {
                                    // Try reading one frame to verify
                                    using var testFrame = new Mat();
                                    if (testCap.Read(testFrame) && !testFrame.Empty())
                                    {
                                        Log($"[StreamLoop] SUCCESS with: {path}");
                                        cap = testCap;
                                        successUrl = url;
                                        break;
                                    }
                                }
                                testCap.Dispose();
                            }
                            catch (Exception ex)
                            {
                                Log($"[StreamLoop] Path failed: {ex.Message}");
                            }
                        }
                        if (successUrl != null) break;
                    }
                    if (successUrl != null) break;
                }

                if (cap == null || successUrl == null)
                {
                    Log("[StreamLoop] All RTSP paths failed – camera unreachable or wrong credentials.");
                    return;
                }

                Log($"[StreamLoop] Decode loop started for {_device.Name}");
                int frameCount = 0;

                using var frame = new Mat();
                while (_isRunning)
                {
                    if (!cap.Read(frame) || frame.Empty())
                    {
                        Thread.Sleep(33); // ~30fps pacing on read failure
                        continue;
                    }

                    // Render the frame to the HWND via GDI
                    if (_hwnd != IntPtr.Zero)
                    {
                        RenderFrameToHwnd(frame);
                    }

                    frameCount++;
                    if (frameCount == 1 || frameCount % 300 == 0)
                        Log($"[StreamLoop] Rendered frame {frameCount}");
                }

                Log("[StreamLoop] Ended cleanly.");
            }
            catch (Exception ex)
            {
                Log($"[StreamLoop] EXCEPTION: {ex.Message}\n{ex.StackTrace}");
            }
            finally
            {
                try { cap?.Dispose(); } catch { }
            }
        }

        private void RenderFrameToHwnd(Mat frame)
        {
            try
            {
                int width  = frame.Width;
                int height = frame.Height;
                if (width <= 0 || height <= 0) return;

                // Convert BGR Mat to Bitmap and draw to HWND via GDI
                using var bmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(frame);
                if (bmp == null) return;

                GetWindowRect(_hwnd, out var rect);
                int w = rect.Right  - rect.Left;
                int h = rect.Bottom - rect.Top;
                if (w <= 0 || h <= 0) return;

#pragma warning disable CA1416
                using var g = System.Drawing.Graphics.FromHwnd(_hwnd);
                g.DrawImage(bmp, 0, 0, w, h);
#pragma warning restore CA1416
            }
            catch { /* Swallow render errors to keep loop alive */ }
        }

        public void Stop()
        {
            _isRunning = false;
            _thread?.Join(3000);
        }

        public void Dispose() => Stop();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }
    }
}
