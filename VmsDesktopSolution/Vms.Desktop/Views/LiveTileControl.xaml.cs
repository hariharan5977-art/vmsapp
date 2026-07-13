// =============================================================================
// ⚠️  STABLE UI COMPONENT — DO NOT MODIFY WITHOUT RUNNING ZOOM/PAN TESTS
//    Native WinForms digital zoom + Clipping Engine
//    Last verified: Working — 2024-04-29
// =============================================================================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DragEventArgs = System.Windows.DragEventArgs;
using System.Windows.Media;
using Vms.Desktop.ViewModels;
using Vms.Core.Models;

namespace Vms.Desktop.Views
{
    public partial class LiveTileControl : System.Windows.Controls.UserControl
    {
        private string _sessionKey = string.Empty;
        private System.Windows.Forms.Panel _videoPanel = new();
        private System.Windows.Forms.PictureBox _vlcSurface = new();

        public LiveTileControl()
        {
            InitializeComponent();
            _videoPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            _videoPanel.BackColor = System.Drawing.Color.Black;
            
            _vlcSurface.Dock = System.Windows.Forms.DockStyle.None;
            _vlcSurface.BackColor = System.Drawing.Color.Black;
            _videoPanel.Controls.Add(_vlcSurface);

            VideoHost.Child = _videoPanel;
            _vlcSurface.MouseClick += (s, e) => {
                this.Dispatcher.Invoke(() => SelectTile());
            };
            _vlcSurface.MouseWheel += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseWheel(e.Delta, e.Location));
            _vlcSurface.MouseDown += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseDown(e));
            _vlcSurface.MouseMove += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseMove(e));
            _vlcSurface.MouseUp += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseUp(e));

            // Ensure the WinForms control captures mouse wheel events by explicitly taking focus when hovered.
            // This fixes the fullscreen bug where the WPF window intercepts the scroll wheel.
            this.MouseEnter += (s, e) => _vlcSurface.Focus();

            _videoPanel.Resize += (s, e) => this.Dispatcher.BeginInvoke(new Action(() => UpdateSurfaceBoundsForScale()), System.Windows.Threading.DispatcherPriority.Render);

            // Enable Double Buffering via Reflection to eliminate tearing during WinFormsHost resizes
            typeof(System.Windows.Forms.Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(_videoPanel, true, null);
            typeof(System.Windows.Forms.PictureBox).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(_vlcSurface, true, null);

            DataContextChanged += LiveTileControl_DataContextChanged;
            
            // Force the WinForms handle to be created immediately on the UI thread
            // so that _vlcSurface.Handle is valid before any SDK calls
            this.Loaded += (s, e) => {
                if (!_vlcSurface.IsHandleCreated)
                {
                    _vlcSurface.Size = new System.Drawing.Size((int)this.ActualWidth > 0 ? (int)this.ActualWidth : 1280, 
                                                               (int)this.ActualHeight > 0 ? (int)this.ActualHeight : 720);
                    _vlcSurface.CreateControl();
                }
            };
        }

        private void ApplyVmZoomToSurface(LiveTileViewModel vm)
        {
            if (_videoPanel.Width <= 0 || _videoPanel.Height <= 0) return;
            if (vm.ZoomScale <= 1.0)
            {
                _vlcSurface.Dock = System.Windows.Forms.DockStyle.Fill;
                return;
            }
            _vlcSurface.Dock = System.Windows.Forms.DockStyle.None;
            _vlcSurface.Width  = (int)(_videoPanel.Width  * vm.ZoomScale);
            _vlcSurface.Height = (int)(_videoPanel.Height * vm.ZoomScale);
            _vlcSurface.Location = new System.Drawing.Point(
                Math.Min(0, Math.Max(_videoPanel.Width  - _vlcSurface.Width,  vm.ZoomOffsetX)),
                Math.Min(0, Math.Max(_videoPanel.Height - _vlcSurface.Height, vm.ZoomOffsetY)));
        }

        private void LiveTileControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is LiveTileViewModel oldVm)
                oldVm.PropertyChanged -= TileVm_PropertyChanged;
            
            if (e.NewValue is LiveTileViewModel newVm)
            {
                newVm.PropertyChanged += TileVm_PropertyChanged;

                // Restore this tile's own zoom from its ViewModel
                this.Dispatcher.BeginInvoke(new Action(() => ApplyVmZoomToSurface(newVm)),
                    System.Windows.Threading.DispatcherPriority.Loaded);

                if (newVm.ActiveChannel != null)
                    StartStream(newVm.ActiveChannel);
            }
        }

        private void TileVm_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(LiveTileViewModel.ZoomScale))
            {
                if (DataContext is LiveTileViewModel tileVm)
                {
                    this.Dispatcher.BeginInvoke(new Action(() => ApplyVmZoomToSurface(tileVm)),
                        System.Windows.Threading.DispatcherPriority.Render);
                }
            }
            else if (e.PropertyName == nameof(LiveTileViewModel.ActiveChannel))
            {
                if (DataContext is LiveTileViewModel tileVm)
                {
                    // Reset this tile's own zoom when the channel changes
                    tileVm.ResetZoom();
                    // Re-apply (resets surface to fill)
                    this.Dispatcher.BeginInvoke(new Action(() => ApplyVmZoomToSurface(tileVm)),
                        System.Windows.Threading.DispatcherPriority.Loaded);

                    if (tileVm.ActiveChannel != null)
                        StartStream(tileVm.ActiveChannel);
                    else
                        StopExistingStream(tileVm);
                }
            }
        }

        private void StopExistingStream(LiveTileViewModel tileVm)
        {
            if (!string.IsNullOrEmpty(tileVm.SessionKey))
            {
                global::Vms.Desktop.ServiceLocator.LiveService.RequestStopLive(tileVm.SessionKey);
                tileVm.SessionKey = string.Empty;

                // Sync indicator state: stream stopped, so clear live-playing flags
                var liveVm = FindParentLiveViewModel();
                liveVm?.UpdatePlayingStates();
            }
        }

        public void StartStream(ChannelNodeViewModel channel)
        {
            if (channel.ParentDevice == null) return;
            if (DataContext is not LiveTileViewModel tileVm) return;

            StopExistingStream(tileVm);

            tileVm.ActiveChannel = channel;
            tileVm.Title = channel.Name;
            tileVm.SessionKey = string.Empty;

            // Force handle creation with real dimensions — MUST happen on UI thread
            if (!_vlcSurface.IsHandleCreated)
            {
                int w = (int)this.ActualWidth > 0 ? (int)this.ActualWidth : 1280;
                int h = (int)this.ActualHeight > 0 ? (int)this.ActualHeight : 720;
                _vlcSurface.Size = new System.Drawing.Size(w, h);
                _vlcSurface.CreateControl();
            }

            // Capture HWND on UI thread before going async
            IntPtr hwnd = _vlcSurface.Handle;
            System.Diagnostics.Debug.WriteLine($"[LiveTile] HWND={hwnd} for {channel.Name}");
            
            if (hwnd == IntPtr.Zero)
            {
                System.Diagnostics.Debug.WriteLine($"[LiveTile] ERROR: HWND is Zero! Aborting stream for {channel.Name}");
                return;
            }

            StreamType primaryType = tileVm.CurrentStreamType;
            StreamType secondaryType = (primaryType == StreamType.Main) ? StreamType.Sub : StreamType.Main;

            // Run blocking SDK login + stream start on a background thread so we never freeze the UI.
            // SDK login can take up to 12 seconds; blocking the UI thread also starves the WinForms
            // message pump inside WindowsFormsHost, which prevents the SDK from rendering to the HWND.
            _ = Task.Run(() =>
            {
                string sessionKey = string.Empty;
                try
                {
                    System.Diagnostics.Debug.WriteLine($"[LiveTile][BG] Starting live stream for {channel.Name} (primary={primaryType})...");
                    sessionKey = ServiceLocator.LiveService.StartLive(channel.ParentDevice, channel.ChannelIndex, primaryType, hwnd);
                    
                    if (string.IsNullOrEmpty(sessionKey))
                    {
                        System.Diagnostics.Debug.WriteLine($"[LiveTile][BG] Primary ({primaryType}) failed, trying {secondaryType}...");
                        sessionKey = ServiceLocator.LiveService.StartLive(channel.ParentDevice, channel.ChannelIndex, secondaryType, hwnd);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[LiveTile][BG] Exception starting stream for {channel.Name}: {ex.Message}\n{ex.StackTrace}");
                    try {
                        System.IO.File.AppendAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_debug.log"), 
                            $"[{DateTime.Now:HH:mm:ss.fff}] [LiveTile][BG] Exception starting stream for {channel.Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}");
                    } catch { }
                }

                // Marshal result back to UI thread
                this.Dispatcher.Invoke(() =>
                {
                    // Guard: only update if the tile still shows the same channel (user may have changed it)
                    if (DataContext is LiveTileViewModel vm && vm.ActiveChannel == channel)
                    {
                        vm.SessionKey = sessionKey;
                        if (!string.IsNullOrEmpty(sessionKey))
                        {
                            ServiceLocator.LiveService.SetAudio(sessionKey, !vm.IsMuted, 100);
                            System.Diagnostics.Debug.WriteLine($"[LiveTile] Started! Key={sessionKey} HWND={hwnd}");

                            // SYNC STATUS: If the stream started, the device/channel is definitely ONLINE.
                            channel.IsOnline = true;
                            var liveVm = FindParentLiveViewModel();
                            if (liveVm != null)
                            {
                                liveVm.UpdatePlayingStates();
                                if (channel.ParentDevice != null)
                                {
                                    var deviceNode = liveVm.Devices.FirstOrDefault(d => d.Id == channel.ParentDevice.Id);
                                    if (deviceNode != null)
                                    {
                                        deviceNode.IsOnline = true;
                                        deviceNode.Name = deviceNode.Name.Replace(" [Offline]", "").Replace(" [Online]", "");
                                        channel.ParentDevice.Status = "online";
                                        
                                        Task.Run(async () => {
                                            try {
                                                var api = ServiceLocator.ApiService ?? new Vms.Desktop.Services.ApiService();
                                                await api.UpdateDeviceStatusAsync(channel.ParentDevice.Id, "online");
                                            } catch { }
                                        });
                                    }
                                }
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"[LiveTile] ERROR: Stream failed for {channel.Name}");
                            
                            // We no longer mark the device/channel as Offline here just because a stream failed.
                            // The real-time connectivity is managed by SuperVmsMainViewModel's probing logic.
                            // This prevents "false offline" reports when a camera is reachable but a stream limit is hit.
                        }
                    }
                    else
                    {
                        // Tile changed while we were logging in — stop the stale stream
                        if (!string.IsNullOrEmpty(sessionKey))
                        {
                            System.Diagnostics.Debug.WriteLine($"[LiveTile] Channel changed during login, stopping stale stream {sessionKey}");
                            ServiceLocator.LiveService.RequestStopLive(sessionKey);
                        }
                    }
                });
            });
        }

        private void MainGrid_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(ChannelNodeViewModel)) is ChannelNodeViewModel channel)
            {
                StartStream(channel);
            }
        }

        private void MainGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SelectTile();
        }

        private void SelectTile()
        {
            if (DataContext is LiveTileViewModel tileVm)
            {
                var liveVm = FindParentLiveViewModel();
                if (liveVm != null)
                {
                    liveVm.SelectedTile = tileVm;
                    System.Diagnostics.Debug.WriteLine($"[LiveTile] Selected: {tileVm.Title}");
                }
            }
        }

        private LiveViewModel? FindParentLiveViewModel()
        {
            DependencyObject parent = VisualTreeHelper.GetParent(this);
            while (parent != null && !(parent is ItemsControl))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return (parent as ItemsControl)?.DataContext as LiveViewModel;
        }

        private double _zoomFactor = 1.15;
        private bool _isWinFormsDragging = false;
        private System.Drawing.Point _dragStartScreenPos;
        private System.Drawing.Point _dragStartSurfaceLocation;

        private void HandleWinFormsMouseWheel(int delta, System.Drawing.Point location)
        {
            if (DataContext is not LiveTileViewModel tileVm || !tileVm.IsStreaming) return;

            SelectTile();

            var liveVm = FindParentLiveViewModel();
            if (liveVm != null && tileVm.IsSelected)
            {
                if (delta > 0) liveVm.PtzCommand("ZOOM_IN");
                else liveVm.PtzCommand("ZOOM_OUT");
                Task.Delay(400).ContinueWith(_ => this.Dispatcher.Invoke(() => liveVm.PtzStop()));
            }

            // --- Digital zoom: read/write zoom state from the ViewModel ---
            double oldScale = tileVm.ZoomScale;
            double newScale = oldScale;
            if (delta > 0) newScale *= _zoomFactor;
            else           newScale /= _zoomFactor;
            newScale = Math.Max(1.0, Math.Min(newScale, 10.0));

            // Assign exactly once to avoid triggering PropertyChanged multiple times
            tileVm.ZoomScale = newScale;

            if (tileVm.ZoomScale == 1.0)
            {
                tileVm.ZoomOffsetX = 0;
                tileVm.ZoomOffsetY = 0;
                _vlcSurface.Dock = System.Windows.Forms.DockStyle.Fill;
                return;
            }

            if (oldScale != tileVm.ZoomScale)
            {
                // location is relative to _vlcSurface
                double panelX = _vlcSurface.Left + location.X;
                double panelY = _vlcSurface.Top  + location.Y;

                double relX = (double)location.X / _vlcSurface.Width;
                double relY = (double)location.Y / _vlcSurface.Height;

                _vlcSurface.Dock = System.Windows.Forms.DockStyle.None;
                _vlcSurface.Width  = (int)(_videoPanel.Width  * tileVm.ZoomScale);
                _vlcSurface.Height = (int)(_videoPanel.Height * tileVm.ZoomScale);

                int newLeft = (int)(panelX - _vlcSurface.Width  * relX);
                int newTop  = (int)(panelY - _vlcSurface.Height * relY);

                // Constrain and save back to VM
                newLeft = Math.Min(0, Math.Max(_videoPanel.Width  - _vlcSurface.Width,  newLeft));
                newTop  = Math.Min(0, Math.Max(_videoPanel.Height - _vlcSurface.Height, newTop));
                tileVm.ZoomOffsetX = newLeft;
                tileVm.ZoomOffsetY = newTop;

                _vlcSurface.Location = new System.Drawing.Point(newLeft, newTop);
            }
        }

        private void SetSurfaceLocationConstrained(int left, int top)
        {
            if (DataContext is not LiveTileViewModel tileVm || tileVm.ZoomScale <= 1.0)
            {
                _vlcSurface.Location = new System.Drawing.Point(0, 0);
                return;
            }

            left = Math.Min(0, Math.Max(_videoPanel.Width  - _vlcSurface.Width,  left));
            top  = Math.Min(0, Math.Max(_videoPanel.Height - _vlcSurface.Height, top));

            tileVm.ZoomOffsetX = left;
            tileVm.ZoomOffsetY = top;
            _vlcSurface.Location = new System.Drawing.Point(left, top);
        }

        private void UpdateSurfaceBoundsForScale()
        {
            if (DataContext is not LiveTileViewModel tileVm) return;
            ApplyVmZoomToSurface(tileVm);
        }

        private void HandleWinFormsMouseDown(System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left) SelectTile();

            var zoomScale = (DataContext is LiveTileViewModel vm) ? vm.ZoomScale : 1.0;
            if (e.Button == System.Windows.Forms.MouseButtons.Middle || (e.Button == System.Windows.Forms.MouseButtons.Left && zoomScale > 1.0))
            {
                _isWinFormsDragging = true;
                _dragStartScreenPos = System.Windows.Forms.Control.MousePosition;
                _dragStartSurfaceLocation = _vlcSurface.Location;
                _vlcSurface.Cursor = System.Windows.Forms.Cursors.SizeAll;
            }
        }

        private void HandleWinFormsMouseMove(System.Windows.Forms.MouseEventArgs e)
        {
            var zoomScale = (DataContext is LiveTileViewModel tvmMove) ? tvmMove.ZoomScale : 1.0;
            if (_isWinFormsDragging && zoomScale > 1.0)
            {
                System.Drawing.Point currentScreenPos = System.Windows.Forms.Control.MousePosition;
                int deltaX = currentScreenPos.X - _dragStartScreenPos.X;
                int deltaY = currentScreenPos.Y - _dragStartScreenPos.Y;

                int newLeft = _dragStartSurfaceLocation.X + deltaX;
                int newTop = _dragStartSurfaceLocation.Y + deltaY;

                SetSurfaceLocationConstrained(newLeft, newTop);
            }
        }

        private void HandleWinFormsMouseUp(System.Windows.Forms.MouseEventArgs e)
        {
            if (_isWinFormsDragging)
            {
                _isWinFormsDragging = false;
                _vlcSurface.Cursor = System.Windows.Forms.Cursors.Default;
            }
        }
    }
}
