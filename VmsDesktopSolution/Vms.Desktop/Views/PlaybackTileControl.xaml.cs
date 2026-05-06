// =============================================================================
// ⚠️  STABLE UI COMPONENT — DO NOT MODIFY WITHOUT RUNNING ZOOM/PAN TESTS
//    Native WinForms digital zoom + Clipping Engine
//    Last verified: Working — 2024-04-29
// =============================================================================
using System;
using System.Windows;
using System.Windows.Input;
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

        private double _currentScale = 1.0;
        private double _zoomFactor = 1.15;
        private bool _isWinFormsDragging = false;
        private System.Drawing.Point _dragStartScreenPos;
        private System.Drawing.Point _dragStartSurfaceLocation;

        public PlaybackTileControl()
        {
            InitializeComponent();
            
            _videoPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Black };
            _pb = new PictureBox { Dock = DockStyle.None, BackColor = Color.Black };
            
            _videoPanel.Controls.Add(_pb);
            VideoHost.Child = _videoPanel;
            
            _pb.MouseClick += (s, e) => {
                this.Dispatcher.Invoke(() => SelectTile());
            };
            _pb.MouseWheel += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseWheel(e.Delta, e.Location));
            _pb.MouseDown += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseDown(e));
            _pb.MouseMove += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseMove(e));
            _pb.MouseUp += (s, e) => this.Dispatcher.Invoke(() => HandleWinFormsMouseUp(e));

            // Keep _pb sized to match panel whenever the tile resizes
            _videoPanel.Resize += (s, e) =>
            {
                // Must run on WinForms thread (already on it from Resize), no Dispatcher needed
                UpdateSurfaceBoundsForScale();
            };

            // Ensure _pb is sized correctly on first layout
            this.Loaded += (s, e) =>
            {
                if (_videoPanel.Width > 0 && _videoPanel.Height > 0)
                {
                    _pb.Size = _videoPanel.Size;
                    _pb.Location = new System.Drawing.Point(0, 0);
                }
            };

            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is PlaybackTileViewModel vm)
            {
                // Reset zoom state for a fresh session
                _currentScale = 1.0;
                if (_videoPanel.Width > 0)
                {
                    _pb.Size = _videoPanel.Size;
                    _pb.Location = new System.Drawing.Point(0, 0);
                }
                vm.PlaybackHwnd = _pb.Handle;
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

            // Visual Digital Zoom via WinForms scaling
            double oldScale = _currentScale;
            if (delta > 0) _currentScale *= _zoomFactor;
            else _currentScale /= _zoomFactor;

            _currentScale = Math.Max(1.0, Math.Min(_currentScale, 10.0));

            if (_currentScale == 1.0)
            {
                _pb.Size = _videoPanel.Size;
                _pb.Location = new System.Drawing.Point(0, 0);
                return;
            }

            if (oldScale != _currentScale)
            {
                double panelX = _pb.Left + location.X;
                double panelY = _pb.Top + location.Y;

                double relX = (double)location.X / _pb.Width;
                double relY = (double)location.Y / _pb.Height;

                _pb.Width = (int)(_videoPanel.Width * _currentScale);
                _pb.Height = (int)(_videoPanel.Height * _currentScale);

                double newSurfX = _pb.Width * relX;
                double newSurfY = _pb.Height * relY;

                int newLeft = (int)(panelX - newSurfX);
                int newTop = (int)(panelY - newSurfY);

                SetSurfaceLocationConstrained(newLeft, newTop);
            }
        }

        private void SetSurfaceLocationConstrained(int left, int top)
        {
            if (_currentScale <= 1.0)
            {
                _pb.Location = new System.Drawing.Point(0, 0);
                return;
            }

            int minLeft = _videoPanel.Width - _pb.Width;
            int minTop = _videoPanel.Height - _pb.Height;

            left = Math.Min(0, Math.Max(minLeft, left));
            top = Math.Min(0, Math.Max(minTop, top));

            _pb.Location = new System.Drawing.Point(left, top);
        }

        private void UpdateSurfaceBoundsForScale()
        {
            // Guard: panel not yet laid out
            if (_videoPanel.Width <= 0 || _videoPanel.Height <= 0) return;

            if (_currentScale <= 1.0)
            {
                _pb.Size = _videoPanel.Size;
                _pb.Location = new System.Drawing.Point(0, 0);
                return;
            }

            _pb.Width = (int)(_videoPanel.Width * _currentScale);
            _pb.Height = (int)(_videoPanel.Height * _currentScale);

            int newLeft = (int)(_videoPanel.Width / 2.0 - _pb.Width / 2.0);
            int newTop = (int)(_videoPanel.Height / 2.0 - _pb.Height / 2.0);
            
            SetSurfaceLocationConstrained(newLeft, newTop);
        }

        private void HandleWinFormsMouseDown(System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) SelectTile();

            if (e.Button == MouseButtons.Middle || (e.Button == MouseButtons.Left && _currentScale > 1.0))
            {
                _isWinFormsDragging = true;
                _dragStartScreenPos = Control.MousePosition;
                _dragStartSurfaceLocation = _pb.Location;
                _pb.Cursor = System.Windows.Forms.Cursors.SizeAll;
            }
        }

        private void HandleWinFormsMouseMove(System.Windows.Forms.MouseEventArgs e)
        {
            if (_isWinFormsDragging && _currentScale > 1.0)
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
