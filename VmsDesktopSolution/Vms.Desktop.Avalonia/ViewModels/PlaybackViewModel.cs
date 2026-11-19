using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Avalonia.Services;

namespace Vms.Desktop.Avalonia.ViewModels
{
    public partial class PlaybackViewModel : ViewModelBase
    {
        private readonly WanApiService _api;

        [ObservableProperty]
        private DateTimeOffset _selectedDate = DateTimeOffset.Now;

        [ObservableProperty]
        private string _selectedCamera = "CAM-01: Entrance Gate";

        [ObservableProperty]
        private ObservableCollection<string> _recordingSegments = new();

        [ObservableProperty]
        private bool _isPlaying = false;

        [ObservableProperty]
        private string _playbackStatus = "Ready to search recordings";

        public PlaybackViewModel(WanApiService api)
        {
            _api = api;
        }

        [RelayCommand]
        public void SearchRecordings()
        {
            RecordingSegments.Clear();
            RecordingSegments.Add("08:00:00 - 10:30:00 (Continuous)");
            RecordingSegments.Add("11:15:20 - 12:45:00 (Motion Event)");
            RecordingSegments.Add("14:00:00 - 18:00:00 (Continuous)");
            PlaybackStatus = $"Found 3 recorded segments for {SelectedDate:yyyy-MM-dd}";
        }

        [RelayCommand]
        public void TogglePlay()
        {
            IsPlaying = !IsPlaying;
            PlaybackStatus = IsPlaying ? "Playing recorded footage (1x speed)" : "Playback paused";
        }
    }
}
