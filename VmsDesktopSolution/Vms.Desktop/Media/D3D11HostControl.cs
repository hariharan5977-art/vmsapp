using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;

namespace Vms.Desktop.Media
{
    public class D3D11HostControl : HwndHost
    {
        private ID3D11Device? _device;
        private IDXGISwapChain1? _swapChain;
        private ID3D11DeviceContext? _context;
        private ID3D11RenderTargetView? _rtv;

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            uint dwStyle = 0x40000000 | 0x10000000;
            int w = (int)Math.Max(1, ActualWidth);
            int h = (int)Math.Max(1, ActualHeight);

            IntPtr hwndHost = CreateWindowEx(0, "static", "", 
                dwStyle, 
                0, 0, w, h, 
                hwndParent.Handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            InitializeD3D(hwndHost);
            return new HandleRef(this, hwndHost);
        }

        private void InitializeD3D(IntPtr hwnd)
        {
            D3D11.D3D11CreateDevice(null!, DriverType.Hardware, DeviceCreationFlags.None, null, out _device, out _context);

            if (_device == null) return;

            var desc = new SwapChainDescription1()
            {
                Width = (uint)Math.Max(1, ActualWidth),
                Height = (uint)Math.Max(1, ActualHeight),
                Format = Format.R8G8B8A8_UNorm,
                BufferCount = 2,
                BufferUsage = Usage.RenderTargetOutput,
                SampleDescription = new SampleDescription(1, 0),
                Scaling = Scaling.Stretch,
                SwapEffect = SwapEffect.Discard
            };

            using (var dxgidev = _device.QueryInterface<IDXGIDevice>())
            using (var adapter = dxgidev.GetParent<IDXGIAdapter>())
            using (var factory = adapter.GetParent<IDXGIFactory2>())
            {
                _swapChain = factory.CreateSwapChainForHwnd(_device, hwnd, desc);
            }

            UpdateRTV();
        }

        private void UpdateRTV()
        {
            if (_swapChain == null || _device == null) return;
            _rtv?.Dispose();
            using var backBuffer = _swapChain.GetBuffer<ID3D11Texture2D>(0);
            _rtv = _device.CreateRenderTargetView(backBuffer);
        }

        public void Render()
        {
            if (_rtv == null || _context == null || _swapChain == null) return;
            _context.ClearRenderTargetView(_rtv, new Vortice.Mathematics.Color4(0, 0, 0));
            _swapChain.Present(1, 0); 
        }

        protected override void DestroyWindowCore(HandleRef hwnd)
        {
            _rtv?.Dispose();
            _swapChain?.Dispose();
            _device?.Dispose();
            _context?.Dispose();
            DestroyWindow(hwnd.Handle);
        }

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr CreateWindowEx(uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyWindow(IntPtr hWnd);
    }
}
