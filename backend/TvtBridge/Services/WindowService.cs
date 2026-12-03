using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;

namespace TvtBridge.Services
{
    public interface IWindowService
    {
        Task<IntPtr> CreateWindowAsync(string tileId, int x, int y, int w, int h, string parentHWnd = "");
        void UpdateLayout(IEnumerable<TileLayout> layouts);
        void DestroyWindow(string tileId);
        IntPtr GetHandle(string tileId);
    }

    public class TileLayout
    {
        public string TileId { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
        public int W { get; set; }
        public int H { get; set; }
        public bool Visible { get; set; } = true;
        public string ParentHWnd { get; set; } = "";
        public double Dpr { get; set; } = 1.0;
    }

    public class WindowService : IWindowService
    {
        private readonly ILogger<WindowService> _logger;
        private readonly ConcurrentDictionary<string, IntPtr> _tileWindows = new();
        private const string WindowClassName = "TvtHybridTile";
        
        private delegate IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        private static readonly WndProc _customWndProc = CustomWndProc;

        public WindowService(ILogger<WindowService> logger)
        {
            _logger = logger;
            RegisterWindowClass();
        }

        public async Task<IntPtr> CreateWindowAsync(string tileId, int x, int y, int w, int h, string parentHWnd = "")
        {
            if (_tileWindows.TryGetValue(tileId, out var existingHwnd))
            {
                IntPtr parentPtr = ParseHwnd(parentHWnd);
                bool hasParent = parentPtr != IntPtr.Zero && IsWindow(parentPtr);
                IntPtr hZ = hasParent ? IntPtr.Zero : new IntPtr(-1); // HWND_TOPMOST if popup
                SetWindowPos(existingHwnd, hZ, x, y, Math.Max(w,1), Math.Max(h,1), SWP_SHOWWINDOW | SWP_NOACTIVATE);
                return existingHwnd;
            }

            var tcs = new TaskCompletionSource<IntPtr>();
            var thread = new Thread(() =>
            {
                IntPtr parentPtr = ParseHwnd(parentHWnd);
                bool hasParent = parentPtr != IntPtr.Zero && IsWindow(parentPtr);
                if (!hasParent) parentPtr = IntPtr.Zero;

                uint style = WS_VISIBLE | WS_CLIPSIBLINGS;
                uint exStyle = WS_EX_NOACTIVATE;

                if (hasParent)
                {
                    style |= WS_CHILD;
                    // exStyle |= WS_EX_TRANSPARENT; // Let parent draw background if needed (optional)
                }
                else
                {
                    style |= WS_POPUP;
                    exStyle |= WS_EX_TOPMOST | WS_EX_TOOLWINDOW;
                }

                int cw = Math.Max(w, 1);
                int ch = Math.Max(h, 1);

                IntPtr hwnd = CreateWindowEx(
                    exStyle, WindowClassName, $"Tile_{tileId}",
                    style, x, y, cw, ch,
                    parentPtr, IntPtr.Zero, GetModuleHandle(null!), IntPtr.Zero);

                if (hwnd == IntPtr.Zero)
                {
                    tcs.SetException(new Exception($"Failed to create window: {Marshal.GetLastWin32Error()}"));
                    return;
                }

                _tileWindows[tileId] = hwnd;

                if (hasParent)
                {
                    // ── Robust Cross-Process Embedding ─────────────────────────
                    SetParent(hwnd, parentPtr);
                    
                    // Force update styles to ensure it behaves as child
                    uint currentStyle = (uint)GetWindowLong(hwnd, GWL_STYLE);
                    currentStyle &= ~WS_POPUP;
                    currentStyle |= WS_CHILD;
                    SetWindowLong(hwnd, GWL_STYLE, (int)currentStyle);
                    
                    // We also ensure CLIP children is set on PARENT to avoid flickering (optional but good)
                    // uint parentStyle = (uint)GetWindowLong(parentPtr, GWL_STYLE);
                    // if ((parentStyle & WS_CLIPCHILDREN) == 0) SetWindowLong(parentPtr, GWL_STYLE, (int)(parentStyle | WS_CLIPCHILDREN));

                    SetWindowPos(hwnd, IntPtr.Zero, x, y, cw, ch, SWP_SHOWWINDOW | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                }

                tcs.SetResult(hwnd);

                while (GetMessage(out var msg, hwnd, 0, 0))
                {
                    TranslateMessage(ref msg);
                    DispatchMessage(ref msg);
                }
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.IsBackground = true;
            thread.Start();

            return await tcs.Task;
        }

        public void UpdateLayout(IEnumerable<TileLayout> layouts)
        {
            foreach (var layout in layouts)
            {
                if (_tileWindows.TryGetValue(layout.TileId, out var hwnd))
                {
                    IntPtr parentPtr = ParseHwnd(layout.ParentHWnd);
                    bool hasParent = parentPtr != IntPtr.Zero && IsWindow(parentPtr);
                    
                    // For WS_CHILD, coordinates are relative to parent's client area.
                    // We don't use ClientToScreen for child windows.
                    int targetX = layout.X;
                    int targetY = layout.Y;

                    uint flags = SWP_NOACTIVATE | SWP_NOZORDER;
                    flags |= layout.Visible ? SWP_SHOWWINDOW : SWP_HIDEWINDOW;

                    SetWindowPos(hwnd, IntPtr.Zero, targetX, targetY,
                        Math.Max(layout.W, 1), Math.Max(layout.H, 1), flags);
                }
            }
        }

        private IntPtr ParseHwnd(string input)
        {
            if (string.IsNullOrEmpty(input)) return IntPtr.Zero;
            try 
            {
                string clean = input.Trim();
                if (clean.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                {
                    return new IntPtr(Convert.ToInt64(clean.Substring(2), 16));
                }
                
                // Try as decimal first (most common for some)
                if (long.TryParse(clean, out long d)) return new IntPtr(d);
                
                // Try as hex (common for Electron)
                if (long.TryParse(clean, System.Globalization.NumberStyles.HexNumber, null, out long h))
                    return new IntPtr(h);

                return IntPtr.Zero;
            }
            catch { return IntPtr.Zero; }
        }

        public void DestroyWindow(string tileId)
        {
            if (_tileWindows.TryRemove(tileId, out var hwnd))
            {
                PostMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            }
        }

        public IntPtr GetHandle(string tileId) => _tileWindows.GetValueOrDefault(tileId, IntPtr.Zero);

        #region Win32 P/Invoke

        private void RegisterWindowClass()
        {
            var wndClass = new WNDCLASSEX
            {
                cbSize = (uint)Marshal.SizeOf(typeof(WNDCLASSEX)),
                style = 0,
                lpfnWndProc = _customWndProc,
                cbClsExtra = 0,
                cbWndExtra = 0,
                hInstance = GetModuleHandle(null!),
                hIcon = IntPtr.Zero,
                hCursor = LoadCursor(IntPtr.Zero, (IntPtr)32512), // IDC_ARROW
                hbrBackground = GetStockObject(4), // BLACK_BRUSH (4)
                lpszMenuName = null!,
                lpszClassName = WindowClassName,
                hIconSm = IntPtr.Zero
            };

            if (RegisterClassEx(ref wndClass) == 0)
            {
                var error = Marshal.GetLastWin32Error();
                if (error != 1410) // 1410 = ERROR_CLASS_ALREADY_EXISTS
                    _logger.LogError($"Failed to register window class: {error}");
            }
        }

        private static IntPtr CustomWndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            if (msg == 0x0084) // WM_NCHITTEST
            {
                return new IntPtr(-1); // HTTRANSPARENT
            }
            return DefWindowProc(hWnd, msg, wParam, lParam);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WNDCLASSEX
        {
            public uint cbSize;
            public uint style;
            public WndProc lpfnWndProc;
            public int cbClsExtra;
            public int cbWndExtra;
            public IntPtr hInstance;
            public IntPtr hIcon;
            public IntPtr hCursor;
            public IntPtr hbrBackground;
            public string lpszMenuName;
            public string lpszClassName;
            public IntPtr hIconSm;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern ushort RegisterClassEx(ref WNDCLASSEX lpwcx);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr CreateWindowEx(uint dwExStyle, string lpClassName, string lpWindowName, uint dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern bool GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

        [DllImport("user32.dll")]
        private static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        private static extern IntPtr DispatchMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);

        [DllImport("gdi32.dll")]
        private static extern IntPtr GetStockObject(int fnObject);

        [DllImport("user32.dll")]
        private static extern IntPtr GetParent(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int X; public int Y; }

        private struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam; public uint time; public int ptX; public int ptY; }

        private const uint WS_EX_TOPMOST = 0x00000008;
        private const uint WS_EX_NOACTIVATE = 0x08000000;
        private const uint WS_EX_TOOLWINDOW = 0x00000080;
        private const uint WS_EX_LAYERED = 0x00080000;
        private const uint WS_EX_TRANSPARENT = 0x00000020;
        private const uint WS_POPUP = 0x80000000;
        private const uint WS_CHILD = 0x40000000;
        private const uint WS_VISIBLE = 0x10000000;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private const uint SWP_HIDEWINDOW = 0x0080;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_FRAMECHANGED = 0x0020;
        private const uint LWA_ALPHA = 0x00000002;
        private const uint WM_CLOSE = 0x0010;
        private const uint WS_CLIPSIBLINGS = 0x04000000;
        private const uint WS_CLIPCHILDREN = 0x02000000;
        private const int GWL_STYLE = -16;
        private const int GWL_EXSTYLE = -20;
        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        private static readonly IntPtr HWND_TOP = new IntPtr(0);

        #endregion
    }
}
