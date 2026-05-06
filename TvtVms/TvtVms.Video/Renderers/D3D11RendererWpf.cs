using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace TvtVms.Video.Renderers
{
    public sealed class D3D11RendererWpf : IVideoRenderer
    {
        private ID3D11Device? _device;
        private ID3D11DeviceContext? _ctx;
        private IDXGISwapChain1? _swapChain;
        private ID3D11RenderTargetView? _rtv;
        
        private IntPtr _hwnd;
        private int _width, _height;
        private readonly Stopwatch _sw = new();
        private float _sumMs; private int _count;

        public float AverageRenderMs => _count > 0 ? _sumMs / _count : 0;

        public bool Initialize(IntPtr windowHandle, int width, int height)
        {
            try
            {
                if (windowHandle == IntPtr.Zero) return false;
                _hwnd = windowHandle;
                _width = width;
                _height = height;

                // 1. Create Device
                var result = D3D11.D3D11CreateDevice(
                    null, 
                    DriverType.Hardware, 
                    DeviceCreationFlags.VideoSupport | DeviceCreationFlags.BgraSupport, 
                    new[] { FeatureLevel.Level_11_1, FeatureLevel.Level_11_0 }, 
                    out _device, 
                    out _ctx);

                if (result.Failure) return false;

                // 2. Create SwapChain
                using var dxgiDevice = _device!.QueryInterface<IDXGIDevice>();
                using var adapter = dxgiDevice.GetParent<IDXGIAdapter>();
                using var factory = adapter.GetParent<IDXGIFactory2>();

                var desc = new SwapChainDescription1
                {
                    Width = (uint)(width > 0 ? width : 640),
                    Height = (uint)(height > 0 ? height : 360),
                    Format = Format.B8G8R8A8_UNorm,
                    BufferCount = 2,
                    BufferUsage = Usage.RenderTargetOutput,
                    SwapEffect = SwapEffect.FlipDiscard,
                    SampleDescription = new SampleDescription(1, 0),
                    Scaling = Scaling.Stretch
                };

                _swapChain = factory.CreateSwapChainForHwnd(_device, _hwnd, desc);
                
                CreateRenderTarget();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"D3D11 Init Error: {ex.Message}");
                return false;
            }
        }

        private void CreateRenderTarget()
        {
            if (_swapChain == null || _device == null) return;
            
            _rtv?.Dispose();
            using var backBuffer = _swapChain.GetBuffer<ID3D11Texture2D>(0);
            _rtv = _device.CreateRenderTargetView(backBuffer);
        }

        public void RenderFrame(VideoFrame frame)
        {
            if (_ctx == null || _swapChain == null || _rtv == null) return;
            
            _sw.Restart();

            if (frame.IsHardwareFrame && frame.TexturePtr != IntPtr.Zero)
            {
                // In a true zero-copy path, we'd wrap the TexturePtr.
                // For now, let's assume we are presenting to our backbuffer.
                _ctx.OMSetRenderTargets(_rtv);
                _ctx.ClearRenderTargetView(_rtv, new Vortice.Mathematics.Color4(0, 0, 0, 1));
                
                // TODO: Actual texture copy or VideoProcessor blit from frame.TexturePtr
                // For the skeleton, we just Present to show the window is alive.
            }
            
            _swapChain.Present(0, 0);

            _sw.Stop();
            _sumMs += (float)_sw.Elapsed.TotalMilliseconds;
            _count++;
        }

        public void Resize(int width, int height)
        {
            if (_swapChain == null || (width == _width && height == _height) || width <= 0 || height <= 0) return;
            
            _width = width; _height = height;
            _rtv?.Dispose();
            _rtv = null;
            
            _swapChain.ResizeBuffers(0, (uint)width, (uint)height, Format.Unknown, SwapChainFlags.None);
            CreateRenderTarget();
        }

        public void Dispose()
        {
            _rtv?.Dispose();
            _swapChain?.Dispose();
            _ctx?.Dispose();
            _device?.Dispose();
        }
    }

    public sealed class D3D11Host : HwndHost
    {
        public static readonly DependencyProperty RendererProperty =
            DependencyProperty.Register(nameof(Renderer), typeof(IVideoRenderer), typeof(D3D11Host),
                new PropertyMetadata(null, (d, e) => ((D3D11Host)d).OnRendererChanged(e)));

        public IVideoRenderer? Renderer
        {
            get => (IVideoRenderer?)GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        public event EventHandler<IntPtr>? HwndCreated;

        private IntPtr _hwnd;
        public IntPtr RenderHwnd => _hwnd;

        private const string WndClass = "TvtVmsD3DHost";
        private static bool _classRegistered;
        private static readonly object _classLock = new();

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            EnsureWndClassRegistered();
            _hwnd = CreateWindowEx(
                0, WndClass, "",
                WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN | WS_CLIPSIBLINGS,
                0, 0, 640, 360,
                hwndParent.Handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            HwndCreated?.Invoke(this, _hwnd);
            Renderer?.Initialize(_hwnd, (int)Math.Max(ActualWidth, 1), (int)Math.Max(ActualHeight, 1));
            return new HandleRef(this, _hwnd);
        }

        protected override void DestroyWindowCore(HandleRef hwnd)
        {
            Renderer?.Dispose();
            DestroyWindow(hwnd.Handle);
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo info)
        {
            base.OnRenderSizeChanged(info);
            Renderer?.Resize((int)info.NewSize.Width, (int)info.NewSize.Height);
        }

        private void OnRendererChanged(DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is IVideoRenderer r && _hwnd != IntPtr.Zero)
                r.Initialize(_hwnd, (int)ActualWidth, (int)ActualHeight);
        }

        private static void EnsureWndClassRegistered()
        {
            lock (_classLock)
            {
                if (_classRegistered) return;
                var wc = new WNDCLASSEX
                {
                    cbSize = (uint)Marshal.SizeOf<WNDCLASSEX>(),
                    lpfnWndProc = DefWindowProc,
                    lpszClassName = WndClass,
                    hInstance = GetModuleHandle(null)
                };
                RegisterClassEx(ref wc);
                _classRegistered = true;
            }
        }

        private const int WS_CHILD = 0x40000000, WS_VISIBLE = 0x10000000,
                          WS_CLIPCHILDREN = 0x02000000, WS_CLIPSIBLINGS = 0x04000000;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct WNDCLASSEX
        {
            public uint cbSize, style;
            public Win32WndProc lpfnWndProc;
            public int cbClsExtra, cbWndExtra;
            public IntPtr hInstance, hIcon, hCursor, hbrBackground;
            public string lpszMenuName, lpszClassName;
            public IntPtr hIconSm;
        }

        public delegate IntPtr Win32WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] static extern IntPtr DefWindowProc(IntPtr hw, uint msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern ushort RegisterClassEx(ref WNDCLASSEX wc);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr CreateWindowEx(int ex, string cls, string win, int st, int x, int y, int w, int h, IntPtr p, IntPtr m, IntPtr i, IntPtr lp);
        [DllImport("user32.dll")] static extern bool DestroyWindow(IntPtr hwnd);
        [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string? name);
    }
}

