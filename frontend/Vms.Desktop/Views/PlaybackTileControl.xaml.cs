// =============================================================================
// ⚠️  STABLE UI COMPONENT — DO NOT MODIFY WITHOUT RUNNING ZOOM/PAN TESTS
//    Native WinForms digital zoom + Clipping Engine
//    Last verified: Working — 2024-04-29
// =============================================================================
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Forms;
using System.Drawing;
using Vms.Desktop.ViewModels;
using UserControl = System.Windows.Controls.UserControl;

namespace Vms.Desktop.Views
{
    public partial class PlaybackTileControl : UserControl
    {
        private Panel _videoPanel;
        private PictureBox _pb;

        private double _zoomFactor = 1.15;
        private bool _isWinFormsDragging = false;
        private System.Drawing.Point _dragStartScreenPos;
        private System.Drawing.Point _dragStartSurfaceLocation;

        public PlaybackTileControl()
        {
            InitializeComponent();
            
            _videoPanel = new Panel { Dock = DockStyle.Fill, BackColor = System.Drawing.Color.Black };
            _pb = new PictureBox { Dock = DockStyle.None, BackColor = System.Drawing.Color.Black };
            
            _videoPanel.Controls.Add(_pb);
            VideoHost.Child = _videoPanel;
            
            _pb.MouseClick += (s, e) => {
                this.Dispatcher.Invoke(() => SelectTile());
            };
            _pb.MouseWheel += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseWheel(e.Delta, e.Location));
            _pb.MouseDown += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseDown(e));
            _pb.MouseMove += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseMove(e));
            _pb.MouseUp += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseUp(e));

            // Ensure the WinForms control captures mouse wheel events by explicitly taking focus when hovered.
            // This fixes the fullscreen bug where the WPF window intercepts the scroll wheel.
            this.MouseEnter += (s, e) => _pb.Focus();

            // Keep _pb sized to match panel whenever the tile resizes
            _videoPanel.Resize += (s, e) =>
            {
                UpdateSurfaceBoundsForScale();
            };

            // Enable Double Buffering via Reflection to eliminate tearing
            typeof(System.Windows.Forms.Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(_videoPanel, true, null);
            typeof(System.Windows.Forms.PictureBox).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(_pb, true, null);

            // Ensure _pb is sized correctly on first layout and has a stable handle
            this.Loaded += (s, e) =>
            {
                if (_videoPanel.Width > 0 && _videoPanel.Height > 0)
                {
                    _pb.Size = _videoPanel.Size;
                    _pb.Location = new System.Drawing.Point(0, 0);
                }

                if (DataContext is PlaybackTileViewModel vm)
                {
                    vm.PlaybackHwnd = _pb.Handle;
                }
            };

            this.Unloaded += (s, e) =>
            {
                if (DataContext is PlaybackTileViewModel vm)
                {
                    vm.PlaybackHwnd = IntPtr.Zero;
                }
            };

            DataContextChanged += OnDataContextChanged;
        }

        private void ApplyVmZoomToSurface(PlaybackTileViewModel vm)
        {
            if (_videoPanel.Width <= 0 || _videoPanel.Height <= 0) return;
            if (vm.ZoomScale <= 1.0)
            {
                _pb.Dock = DockStyle.Fill;
                return;
            }
            _pb.Dock = DockStyle.None;
            _pb.Width  = (int)(_videoPanel.Width  * vm.ZoomScale);
            _pb.Height = (int)(_videoPanel.Height * vm.ZoomScale);
            _pb.Location = new System.Drawing.Point(
                Math.Min(0, Math.Max(_videoPanel.Width  - _pb.Width,  vm.ZoomOffsetX)),
                Math.Min(0, Math.Max(_videoPanel.Height - _pb.Height, vm.ZoomOffsetY)));
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is PlaybackTileViewModel oldVm)
                oldVm.PropertyChanged -= TileVm_PropertyChanged;

            if (e.NewValue is PlaybackTileViewModel vm)
            {
                vm.PropertyChanged += TileVm_PropertyChanged;
                
                if (this.IsLoaded)
                {
                    vm.PlaybackHwnd = _pb.Handle;
                }
                else
                {
                    vm.PlaybackHwnd = IntPtr.Zero;
                }

                // Restore this tile's own zoom from its ViewModel
                this.Dispatcher.BeginInvoke(new Action(() => ApplyVmZoomToSurface(vm)),
                    System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }

        private void TileVm_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PlaybackTileViewModel.ZoomScale))
            {
                if (DataContext is PlaybackTileViewModel tileVm)
                {
                    this.Dispatcher.BeginInvoke(new Action(() => ApplyVmZoomToSurface(tileVm)),
                        System.Windows.Threading.DispatcherPriority.Render);
                }
            }
            else if (e.PropertyName == nameof(PlaybackTileViewModel.ActiveChannel))
            {
                if (DataContext is PlaybackTileViewModel tileVm)
                {
                    tileVm.ResetZoom();

                    if (this.IsLoaded)
                    {
                        tileVm.PlaybackHwnd = _pb.Handle;
                    }
                    else
                    {
                        tileVm.PlaybackHwnd = IntPtr.Zero;
                    }

                    this.Dispatcher.BeginInvoke(new Action(() => ApplyVmZoomToSurface(tileVm)),
                        System.Windows.Threading.DispatcherPriority.Loaded);
                }
            }
        }

        private void SelectTile()
        {
            if (DataContext is PlaybackTileViewModel vm)
            {
                var mainVm = System.Windows.Application.Current.MainWindow.DataContext as SuperVmsMainViewModel;
                if (mainVm?.PlaybackViewModel != null)
                {
                    mainVm.PlaybackViewModel.SelectedTile = vm;
                }
            }
        }

        private void MainGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SelectTile();
        }

        private void HandleWinFormsMouseWheel(int delta, System.Drawing.Point location)
        {
            if (DataContext is not PlaybackTileViewModel tileVm || !tileVm.IsStreaming) return;

            SelectTile();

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
                _pb.Dock = DockStyle.Fill;
                return;
            }

            if (oldScale != tileVm.ZoomScale)
            {
                double panelX = _pb.Left + location.X;
                double panelY = _pb.Top  + location.Y;

                double relX = (double)location.X / _pb.Width;
                double relY = (double)location.Y / _pb.Height;

                _pb.Dock = DockStyle.None;
                _pb.Width  = (int)(_videoPanel.Width  * tileVm.ZoomScale);
                _pb.Height = (int)(_videoPanel.Height * tileVm.ZoomScale);

                int newLeft = (int)(panelX - _pb.Width  * relX);
                int newTop  = (int)(panelY - _pb.Height * relY);

                // Constrain and save back to VM
                newLeft = Math.Min(0, Math.Max(_videoPanel.Width  - _pb.Width,  newLeft));
                newTop  = Math.Min(0, Math.Max(_videoPanel.Height - _pb.Height, newTop));
                tileVm.ZoomOffsetX = newLeft;
                tileVm.ZoomOffsetY = newTop;

                _pb.Location = new System.Drawing.Point(newLeft, newTop);
            }
        }

        private void SetSurfaceLocationConstrained(int left, int top)
        {
            if (DataContext is not PlaybackTileViewModel tileVm || tileVm.ZoomScale <= 1.0)
            {
                _pb.Location = new System.Drawing.Point(0, 0);
                return;
            }

            left = Math.Min(0, Math.Max(_videoPanel.Width  - _pb.Width,  left));
            top  = Math.Min(0, Math.Max(_videoPanel.Height - _pb.Height, top));

            tileVm.ZoomOffsetX = left;
            tileVm.ZoomOffsetY = top;
            _pb.Location = new System.Drawing.Point(left, top);
        }

        private void UpdateSurfaceBoundsForScale()
        {
            if (DataContext is not PlaybackTileViewModel tileVm) return;
            ApplyVmZoomToSurface(tileVm);
        }

        private void HandleWinFormsMouseDown(System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) SelectTile();

            var zoomScale = (DataContext is PlaybackTileViewModel vm) ? vm.ZoomScale : 1.0;
            if (e.Button == MouseButtons.Middle || (e.Button == MouseButtons.Left && zoomScale > 1.0))
            {
                _isWinFormsDragging = true;
                _dragStartScreenPos = Control.MousePosition;
                _dragStartSurfaceLocation = _pb.Location;
                _pb.Cursor = System.Windows.Forms.Cursors.SizeAll;
            }
        }

        private void HandleWinFormsMouseMove(System.Windows.Forms.MouseEventArgs e)
        {
            var zoomScale = (DataContext is PlaybackTileViewModel tvmMove) ? tvmMove.ZoomScale : 1.0;
            if (_isWinFormsDragging && zoomScale > 1.0)
            {
                System.Drawing.Point currentScreenPos = Control.MousePosition;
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
                _pb.Cursor = System.Windows.Forms.Cursors.Default;
            }
        }
    }
}
