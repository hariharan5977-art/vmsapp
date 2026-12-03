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

            _videoPanel.Resize += (s, e) => this.Dispatcher.Invoke(() => UpdateSurfaceBoundsForScale());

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

        private void LiveTileControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is LiveTileViewModel oldVm)
                oldVm.PropertyChanged -= TileVm_PropertyChanged;
            
            if (e.NewValue is LiveTileViewModel newVm)
            {
                newVm.PropertyChanged += TileVm_PropertyChanged;
                // If it already has a channel (e.g. from layout load), start it
                if (newVm.ActiveChannel != null)
                {
                    StartStream(newVm.ActiveChannel);
                }
            }
        }

        private void TileVm_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(LiveTileViewModel.ActiveChannel))
            {
                if (DataContext is LiveTileViewModel tileVm)
                {
                    if (tileVm.ActiveChannel != null)
                    {
                        StartStream(tileVm.ActiveChannel);
                    }
                    else
                    {
                        StopExistingStream(tileVm);
                    }
                }
            }
        }

        private void StopExistingStream(LiveTileViewModel tileVm)
        {
            if (!string.IsNullOrEmpty(tileVm.SessionKey))
            {
                global::Vms.Desktop.ServiceLocator.LiveService.RequestStopLive(tileVm.SessionKey);
                tileVm.SessionKey = string.Empty;
            }
            LiveIndicator.Visibility = Visibility.Collapsed;
        }

        public void StartStream(ChannelNodeViewModel channel)
        {
            if (channel.ParentDevice == null) return;
            if (DataContext is not LiveTileViewModel tileVm) return;

            StopExistingStream(tileVm);

            tileVm.ActiveChannel = channel;
            tileVm.Title = channel.Name;
            tileVm.SessionKey = string.Empty;
            LiveIndicator.Visibility = Visibility.Collapsed;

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
                            LiveIndicator.Visibility = Visibility.Visible;
                            System.Diagnostics.Debug.WriteLine($"[LiveTile] Started! Key={sessionKey} HWND={hwnd}");

                            // SYNC STATUS: If the stream started, the device/channel is definitely ONLINE.
                            channel.IsOnline = true;
                            var liveVm = FindParentLiveViewModel();
                            if (liveVm != null && channel.ParentDevice != null)
                            {
                                liveVm.UpdatePlayingStates();
                                var deviceNode = liveVm.Devices.FirstOrDefault(d => d.Id == channel.ParentDevice.Id);
                                if (deviceNode != null)
                                {
                                    deviceNode.IsOnline = true;
                                    deviceNode.Name = deviceNode.Name.Replace(" [Offline]", "").Replace(" [Online]", "");
                                    channel.ParentDevice.Status = "online";
                                    
                                    Task.Run(async () => {
                                        try {
                                            var api = new Vms.Desktop.Services.ApiService();
                                            await api.UpdateDeviceStatusAsync(channel.ParentDevice.Id, "online");
                                        } catch { }
                                    });
                                }
                            }
                        }
                        else
                        {
                            LiveIndicator.Visibility = Visibility.Collapsed;
                            System.Diagnostics.Debug.WriteLine($"[LiveTile] ERROR: Stream failed for {channel.Name}");
                            
                            // USER REQUIREMENT: Show Online/Offline only as per video streaming status
                            channel.IsOnline = false;
                            var liveVm = FindParentLiveViewModel();
                            if (liveVm != null && channel.ParentDevice != null)
                            {
                                liveVm.UpdatePlayingStates();
                                var deviceNode = liveVm.Devices.FirstOrDefault(d => d.Id == channel.ParentDevice.Id);
                                if (deviceNode != null)
                                {
                                    deviceNode.IsOnline = false;
                                    string clean = deviceNode.Name.Replace(" [Offline]", "").Replace(" [Online]", "");
                                    deviceNode.Name = $"{clean} [Offline]";
                                    channel.ParentDevice.Status = "offline";
                                    
                                    Task.Run(async () => {
                                        try {
                                            var api = new Vms.Desktop.Services.ApiService();
                                            await api.UpdateDeviceStatusAsync(channel.ParentDevice.Id, "offline");
                                        } catch { }
                                    });
                                }
                            }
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

        private double _currentScale = 1.0;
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
                // Trigger optical PTZ zoom alongside the visual zoom
                if (delta > 0) liveVm.PtzCommand("ZOOM_IN");
                else liveVm.PtzCommand("ZOOM_OUT");
                
                Task.Delay(400).ContinueWith(_ => this.Dispatcher.Invoke(() => liveVm.PtzStop()));
            }

            // Visual Digital Zoom via WinForms scaling
            double oldScale = _currentScale;
            if (delta > 0) _currentScale *= _zoomFactor;
            else _currentScale /= _zoomFactor;

            _currentScale = Math.Max(1.0, Math.Min(_currentScale, 10.0));

            if (_currentScale == 1.0)
            {
                _vlcSurface.Size = _videoPanel.Size;
                _vlcSurface.Location = new System.Drawing.Point(0, 0);
                return;
            }

            if (oldScale != _currentScale)
            {
                // The mouse location is relative to _vlcSurface.
                double panelX = _vlcSurface.Left + location.X;
                double panelY = _vlcSurface.Top + location.Y;

                double relX = (double)location.X / _vlcSurface.Width;
                double relY = (double)location.Y / _vlcSurface.Height;

                _vlcSurface.Width = (int)(_videoPanel.Width * _currentScale);
                _vlcSurface.Height = (int)(_videoPanel.Height * _currentScale);

                double newSurfX = _vlcSurface.Width * relX;
                double newSurfY = _vlcSurface.Height * relY;

                int newLeft = (int)(panelX - newSurfX);
                int newTop = (int)(panelY - newSurfY);

                SetSurfaceLocationConstrained(newLeft, newTop);
            }
        }

        private void SetSurfaceLocationConstrained(int left, int top)
        {
            if (_currentScale <= 1.0)
            {
                _vlcSurface.Location = new System.Drawing.Point(0, 0);
                return;
            }

            int minLeft = _videoPanel.Width - _vlcSurface.Width;
            int minTop = _videoPanel.Height - _vlcSurface.Height;

            left = Math.Min(0, Math.Max(minLeft, left));
            top = Math.Min(0, Math.Max(minTop, top));

            _vlcSurface.Location = new System.Drawing.Point(left, top);
        }

        private void UpdateSurfaceBoundsForScale()
        {
            if (_currentScale <= 1.0)
            {
                _vlcSurface.Size = _videoPanel.Size;
                _vlcSurface.Location = new System.Drawing.Point(0, 0);
                return;
            }

            // Keep the center of the surface at the center of the panel
            double centerX = _vlcSurface.Left + _vlcSurface.Width / 2.0;
            double centerY = _vlcSurface.Top + _vlcSurface.Height / 2.0;

            double relCenterX = centerX / _videoPanel.Width;
            double relCenterY = centerY / _videoPanel.Height;

            _vlcSurface.Width = (int)(_videoPanel.Width * _currentScale);
            _vlcSurface.Height = (int)(_videoPanel.Height * _currentScale);

            int newLeft = (int)(_videoPanel.Width / 2.0 - _vlcSurface.Width / 2.0);
            int newTop = (int)(_videoPanel.Height / 2.0 - _vlcSurface.Height / 2.0);
            
            SetSurfaceLocationConstrained(newLeft, newTop);
        }

        private void HandleWinFormsMouseDown(System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left) SelectTile();

            if (e.Button == System.Windows.Forms.MouseButtons.Middle || (e.Button == System.Windows.Forms.MouseButtons.Left && _currentScale > 1.0))
            {
                _isWinFormsDragging = true;
                _dragStartScreenPos = System.Windows.Forms.Control.MousePosition;
                _dragStartSurfaceLocation = _vlcSurface.Location;
                _vlcSurface.Cursor = System.Windows.Forms.Cursors.SizeAll;
            }
        }

        private void HandleWinFormsMouseMove(System.Windows.Forms.MouseEventArgs e)
        {
            if (_isWinFormsDragging && _currentScale > 1.0)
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
