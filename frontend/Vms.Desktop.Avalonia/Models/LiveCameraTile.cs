using CommunityToolkit.Mvvm.ComponentModel;

namespace Vms.Desktop.Avalonia.Models
{
    public class LiveCameraTile : ObservableObject
    {
        public int SlotIndex { get; set; }

        private string _cameraName = "No Signal";
        public string CameraName
        {
            get => _cameraName;
            set => SetProperty(ref _cameraName, value);
        }

        private bool _isStreaming = false;
        public bool IsStreaming
        {
            get => _isStreaming;
            set => SetProperty(ref _isStreaming, value);
        }

        private string _streamInfo = "Offline";
        public string StreamInfo
        {
            get => _streamInfo;
            set => SetProperty(ref _streamInfo, value);
        }
    }
}
