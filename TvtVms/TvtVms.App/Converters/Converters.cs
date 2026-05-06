using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using TvtVms.Core.Sdk;

namespace TvtVms.App.Converters
{
    // ── BooleanToVisibilityConverter ─────────────────────────────────

    [ValueConversion(typeof(bool), typeof(Visibility))]
    public sealed class BoolToVisConverter : IValueConverter
    {
        public static readonly BoolToVisConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => v is Visibility.Visible;
    }

    // Inverse
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public sealed class InverseBoolToVisConverter : IValueConverter
    {
        public static readonly InverseBoolToVisConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is false ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => v is Visibility.Collapsed;
    }

    // ── IntToVisibilityConverter (shows when Count > 0) ──────────────

    [ValueConversion(typeof(int), typeof(Visibility))]
    public sealed class IntToVisConverter : IValueConverter
    {
        public static readonly IntToVisConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is int i && i > 0 ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── BoolToOpacity ─────────────────────────────────────────────────

    [ValueConversion(typeof(bool), typeof(double))]
    public sealed class BoolToOpacityConverter : IValueConverter
    {
        public double TrueValue  { get; set; } = 1.0;
        public double FalseValue { get; set; } = 0.0;
        public static readonly BoolToOpacityConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? TrueValue : FalseValue;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── TalkOpacity (bright when talking) ────────────────────────────

    [ValueConversion(typeof(bool), typeof(double))]
    public sealed class TalkOpacityConverter : IValueConverter
    {
        public static readonly TalkOpacityConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? 1.0 : 0.55;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── Play/Pause icon ───────────────────────────────────────────────

    [ValueConversion(typeof(bool), typeof(string))]
    public sealed class PlayPauseIconConverter : IValueConverter
    {
        public static readonly PlayPauseIconConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? "⏸" : "▶";
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── Audio icon ────────────────────────────────────────────────────

    [ValueConversion(typeof(bool), typeof(string))]
    public sealed class AudioIconConverter : IValueConverter
    {
        public static readonly AudioIconConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? "🔊" : "🔇";
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── RecordingSegment type → Brush ────────────────────────────────

    [ValueConversion(typeof(string), typeof(Brush))]
    public sealed class SegmentTypeToBrushConverter : IValueConverter
    {
        public static readonly SegmentTypeToBrushConverter Instance = new();

        private static readonly SolidColorBrush Continuous = new(Color.FromRgb(0x2A, 0x6A, 0x4A));
        private static readonly SolidColorBrush Motion     = new(Color.FromRgb(0x7A, 0x4A, 0x10));
        private static readonly SolidColorBrush Alarm      = new(Color.FromRgb(0x7A, 0x18, 0x18));
        private static readonly SolidColorBrush Manual     = new(Color.FromRgb(0x18, 0x45, 0x7A));
        private static readonly SolidColorBrush Other      = new(Color.FromRgb(0x33, 0x33, 0x55));

        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is string s ? s.ToLowerInvariant() switch
            {
                "continuous" or "regular" => Continuous,
                "motion"                  => Motion,
                "alarm"                   => Alarm,
                "manual"                  => Manual,
                _                         => Other
            } : Other;

        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── Timeline position (0–1) → Canvas X ─────────────────────────
    //    (used in code-behind, but also exposed as converter for binding)

    [ValueConversion(typeof(double), typeof(double))]
    public sealed class TimelinePositionToXConverter : IMultiValueConverter
    {
        public static readonly TimelinePositionToXConverter Instance = new();

        /// <summary>Values[0] = position 0–1, Values[1] = canvas ActualWidth</summary>
        public object Convert(object[] values, Type t, object p, CultureInfo c)
        {
            if (values.Length == 2 &&
                values[0] is double pos && values[1] is double width)
                return pos * width;
            return 0.0;
        }
        public object[] ConvertBack(object v, Type[] t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── DateTime TimeOfDay → Canvas X ────────────────────────────────

    [ValueConversion(typeof(DateTime), typeof(double))]
    public sealed class TimeToCanvasXConverter : IMultiValueConverter
    {
        public static readonly TimeToCanvasXConverter Instance = new();

        public object Convert(object[] values, Type t, object p, CultureInfo c)
        {
            if (values.Length == 2 &&
                values[0] is DateTime time && values[1] is double width)
                return (time.TimeOfDay.TotalSeconds / 86400.0) * width;
            return 0.0;
        }
        public object[] ConvertBack(object v, Type[] t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── SessionState → status string ─────────────────────────────────

    [ValueConversion(typeof(SessionState), typeof(string))]
    public sealed class SessionStateToStringConverter : IValueConverter
    {
        public static readonly SessionStateToStringConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c) =>
            v is SessionState s ? s switch
            {
                SessionState.Connected    => "🟢 Online",
                SessionState.Connecting   => "🟡 Connecting…",
                SessionState.Reconnecting => "🟠 Reconnecting…",
                SessionState.Error        => "🔴 Error",
                _                         => "⚪ Offline"
            } : "⚪ Unknown";
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── InverseIntToVisibilityConverter (shows when Count == 0) ──────────

    [ValueConversion(typeof(int), typeof(Visibility))]
    public sealed class InverseIntToVisConverter : IValueConverter
    {
        public static readonly InverseIntToVisConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is int i && i == 0 ? Visibility.Visible : Visibility.Collapsed;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }

    // ── StatusBrushConverter (Active/Searching → Green/Amber) ───────────

    [ValueConversion(typeof(bool), typeof(Brush))]
    public sealed class StatusBrushConverter : IValueConverter
    {
        public static readonly StatusBrushConverter Instance = new();
        public object Convert(object v, Type t, object p, CultureInfo c)
            => v is true ? Brushes.Gold : Brushes.SeaGreen;
        public object ConvertBack(object v, Type t, object p, CultureInfo c)
            => throw new NotSupportedException();
    }
}
