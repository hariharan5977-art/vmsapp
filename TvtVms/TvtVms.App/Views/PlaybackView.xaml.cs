using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TvtVms.App.ViewModels;
using TvtVms.Core.Sdk;

namespace TvtVms.App.Views
{
    public partial class PlaybackView : UserControl
    {
        private bool _isDragging;

        public PlaybackView() => InitializeComponent();

        // ── HWND for D3D11 ───────────────────────────────────────

        private void PbRenderHost_HwndCreated(object sender, IntPtr hwnd)
        {
            if (DataContext is PlaybackViewModel vm)
                vm.AttachRenderHandle(hwnd);
        }

        // ── Timeline interaction ─────────────────────────────────

        private void Timeline_Down(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            TimelineCanvas.CaptureMouse();
            SeekFromMouse(e.GetPosition(TimelineCanvas).X);
        }

        private void Timeline_MouseMove(object sender, MouseEventArgs e)
        {
            var x = e.GetPosition(TimelineCanvas).X;

            // Show hover tooltip
            var pos = Math.Clamp(x / TimelineCanvas.ActualWidth, 0, 1);
            var time = DateTime.Today + TimeSpan.FromSeconds(pos * 86400);
            HoverTimeText.Text = time.ToString("HH:mm:ss");
            Canvas.SetLeft(HoverTimeTooltip, x + 4);
            HoverTimeTooltip.Visibility = Visibility.Visible;

            if (_isDragging && e.LeftButton == MouseButtonState.Pressed)
                SeekFromMouse(x);
        }

        private void Timeline_Up(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            TimelineCanvas.ReleaseMouseCapture();
            HoverTimeTooltip.Visibility = Visibility.Collapsed;
        }

        private void SeekFromMouse(double x)
        {
            if (DataContext is not PlaybackViewModel vm) return;
            var pos = Math.Clamp(x / TimelineCanvas.ActualWidth, 0.0, 1.0);
            vm.SeekCommand.Execute(pos);

            // Move playhead immediately for smooth UX
            Canvas.SetLeft(Playhead, x);
        }

        // ── Update playhead when CurrentTime changes ─────────────

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property.Name == nameof(DataContext) && DataContext is PlaybackViewModel vm)
            {
                vm.PropertyChanged += (_, pe) =>
                {
                    if (pe.PropertyName == nameof(PlaybackViewModel.TimelinePos))
                    {
                        var x = vm.TimelinePos * TimelineCanvas.ActualWidth;
                        Canvas.SetLeft(Playhead, x);
                    }
                };
            }
        }

        // ── Draw hour ticks (called on SizeChanged) ──────────────

        private void TimelineCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            HourTicks.Items.Clear();
            for (int h = 0; h <= 24; h++)
            {
                var x = h / 24.0 * e.NewSize.Width;
                var line = new System.Windows.Shapes.Line
                {
                    X1 = x, Y1 = 0, X2 = x, Y2 = e.NewSize.Height,
                    Stroke = System.Windows.Media.Brushes.White,
                    StrokeThickness = h % 6 == 0 ? 1.0 : 0.3,
                    Opacity = h % 6 == 0 ? 0.25 : 0.1
                };
                HourTicks.Items.Add(line);

                if (h < 24)
                {
                    var label = new TextBlock
                    {
                        Text = $"{h:D2}:00",
                        Foreground = System.Windows.Media.Brushes.Gray,
                        FontSize = 9
                    };
                    Canvas.SetLeft(label, x + 2);
                    Canvas.SetTop(label, 2);
                    HourTicks.Items.Add(label);
                }
            }

            // Re-position segment bars
            PositionSegments(e.NewSize.Width);
        }

        private void PositionSegments(double totalWidth)
        {
            if (DataContext is not PlaybackViewModel vm || SegmentBars.ItemContainerGenerator == null) return;

            foreach (var seg in vm.Segments)
            {
                var container = SegmentBars.ItemContainerGenerator
                    .ContainerFromItem(seg) as FrameworkElement;
                if (container == null) continue;

                var startX = seg.Start.TimeOfDay.TotalSeconds / 86400.0 * totalWidth;
                var endX   = seg.End.TimeOfDay.TotalSeconds   / 86400.0 * totalWidth;
                Canvas.SetLeft(container, startX);
                container.Width = Math.Max(2, endX - startX);
                Canvas.SetTop(container, 34);
            }
        }
    }
}
