using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using System.Windows.Media;

namespace Vms.Desktop.Views
{
    public class TimelineControl : System.Windows.Controls.Control
    {
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(TimelineControl), 
                new FrameworkPropertyMetadata(DateTime.Now, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTimeChanged));

        public DateTime CurrentTime
        {
            get => (DateTime)GetValue(CurrentTimeProperty);
            set => SetValue(CurrentTimeProperty, value);
        }

        public static readonly DependencyProperty RecordingsProperty =
            DependencyProperty.Register("Recordings", typeof(IEnumerable<RecordingSegment>), typeof(TimelineControl), 
                new PropertyMetadata(null, OnRecordingsChanged));

        public IEnumerable<RecordingSegment> Recordings
        {
            get => (IEnumerable<RecordingSegment>)GetValue(RecordingsProperty);
            set => SetValue(RecordingsProperty, value);
        }

        private double _hoursVisible = 2.0; // Show 2 hours by default
        private Point _lastMousePos;
        private bool _isDragging;

        static TimelineControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TimelineControl), new FrameworkPropertyMetadata(typeof(TimelineControl)));
        }

        public TimelineControl()
        {
            // Default background — will be overridden by theme at runtime
            this.Background = new SolidColorBrush(Color.FromRgb(22, 25, 37));
            this.ClipToBounds = true;

            // Listen for theme changes so we repaint when resources change
            this.Loaded += (s, e) => RefreshThemeColors();
        }

        private void RefreshThemeColors()
        {
            // Try to pick up the current theme's background brush from app resources
            if (System.Windows.Application.Current?.Resources["BgDarkBrush"] is SolidColorBrush bg)
                this.Background = bg;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            if (ActualWidth <= 0 || ActualHeight <= 0) return;

            try
            {
                var bgBrush = this.Background;

                // Detect theme: if background is light (luminance > 0.5) use dark ink, else light ink
                bool isLightTheme = false;
                if (bgBrush is SolidColorBrush solidBg)
                {
                    var c = solidBg.Color;
                    double luminance = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;
                    isLightTheme = luminance > 0.5;
                }

                // Also try to refresh background from resources each render
                if (System.Windows.Application.Current?.Resources["BgDarkBrush"] is SolidColorBrush themeBg
                    && !ReferenceEquals(this.Background, themeBg))
                {
                    bgBrush = themeBg;
                    this.Background = themeBg;
                    var c = themeBg.Color;
                    double luminance = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;
                    isLightTheme = luminance > 0.5;
                }

                var tickColor    = isLightTheme ? Color.FromRgb(180, 195, 215) : Color.FromRgb(45, 51, 69);
                var textColor    = isLightTheme ? Color.FromRgb(50,  65,  85)  : Color.FromRgb(160, 174, 192);
                var borderPen    = new Pen(new SolidColorBrush(tickColor), 1);
                var textBrush    = new SolidColorBrush(textColor);
                var regularBrush = new SolidColorBrush(Color.FromRgb(42,  91, 215));
                var motionBrush  = new SolidColorBrush(Color.FromRgb(246, 173, 85));
                var alarmBrush   = new SolidColorBrush(Color.FromRgb(229, 62,  62));

                dc.DrawRectangle(bgBrush, null, new Rect(0, 0, ActualWidth, ActualHeight));

                var currentTime = CurrentTime;
                if (currentTime < new DateTime(2000, 1, 1) || currentTime > new DateTime(2100, 1, 1))
                {
                    currentTime = DateTime.Today;
                }

                DateTime start;
                try
                {
                    start = currentTime.AddHours(-_hoursVisible / 2);
                }
                catch
                {
                    start = currentTime.Date;
                }

                double pixelsPerHour = ActualWidth / _hoursVisible;

                for (int i = 0; i <= (int)(_hoursVisible * 60) + 60; i += 5) // Slightly more ticks to avoid gaps
                {
                    DateTime tickTime;
                    try
                    {
                        tickTime = start.AddMinutes(-start.Minute % 5).AddMinutes(i);
                    }
                    catch
                    {
                        continue;
                    }

                    double x = (tickTime - start).TotalHours * pixelsPerHour;

                    if (x < -50 || x > ActualWidth + 50) continue;

                    double height = tickTime.Minute == 0 ? 20 : 10;
                    dc.DrawLine(borderPen, new Point(x, ActualHeight), new Point(x, ActualHeight - height));

                    if (tickTime.Minute == 0)
                    {
                        var formattedText = new FormattedText(
                            tickTime.ToString("HH:mm"),
                            System.Globalization.CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface("Segoe UI"),
                            10,
                            textBrush,
                            VisualTreeHelper.GetDpi(this).PixelsPerDip);

                        dc.DrawRectangle(bgBrush, null, new Rect(x - formattedText.Width / 2, ActualHeight - 35, formattedText.Width, formattedText.Height));
                        dc.DrawText(formattedText, new Point(x - formattedText.Width / 2, ActualHeight - 35));
                    }
                }

                // Draw Recordings
                if (Recordings != null)
                {
                    foreach (var seg in Recordings)
                    {
                        if (seg == null) continue;
                        double x1 = (seg.Start - start).TotalHours * pixelsPerHour;
                        double x2 = (seg.End - start).TotalHours * pixelsPerHour;
                        
                        if (x2 < 0 || x1 > ActualWidth) continue;

                        var brush = seg.Type switch {
                            "Motion" => motionBrush,
                            "Alarm" => alarmBrush,
                            _ => regularBrush
                        };
                        dc.DrawRectangle(brush, null, new Rect(Math.Max(0, x1), ActualHeight - 50, Math.Abs(Math.Min(ActualWidth, x2) - Math.Max(0, x1)), 15));
                    }
                }

                // Draw Center Scrubber (Current Time)
                var scrubberPen = new Pen(new SolidColorBrush(Color.FromRgb(229, 62, 62)), 2);
                dc.DrawLine(scrubberPen, new Point(ActualWidth / 2, 0), new Point(ActualWidth / 2, ActualHeight));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[TimelineControl] OnRender exception suppressed: {ex.Message}");
            }
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            _lastMousePos = e.GetPosition(this);
            _isDragging = true;
            this.CaptureMouse();
        }

        protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_isDragging)
            {
                var pos = e.GetPosition(this);
                double deltaX = pos.X - _lastMousePos.X;
                double pixelsPerHour = ActualWidth / _hoursVisible;
                double hoursDelta = deltaX / pixelsPerHour;

                try
                {
                    var newTime = CurrentTime.AddHours(-hoursDelta);
                    if (newTime >= new DateTime(2000, 1, 1) && newTime <= new DateTime(2100, 1, 1))
                    {
                        CurrentTime = newTime;
                    }
                }
                catch { }
                _lastMousePos = pos;
                InvalidateVisual();
            }
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);
            _isDragging = false;
            this.ReleaseMouseCapture();
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            double zoomFactor = e.Delta > 0 ? 0.8 : 1.2;
            _hoursVisible = Math.Clamp(_hoursVisible * zoomFactor, 0.1, 24.0);
            InvalidateVisual();
        }

        private static void OnTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((TimelineControl)d).InvalidateVisual();
        
        private static void OnRecordingsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) 
        {
            var tc = (TimelineControl)d;
            if (e.OldValue is INotifyCollectionChanged oldList)
                oldList.CollectionChanged -= tc.OnCollectionChanged;
            if (e.NewValue is INotifyCollectionChanged newList)
                newList.CollectionChanged += tc.OnCollectionChanged;
            
            tc.InvalidateVisual();
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            InvalidateVisual();
        }
    }

    public class RecordingSegment
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Type { get; set; } = "Regular"; // Regular, Motion, Alarm
    }
}
