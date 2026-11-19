using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Avalonia.Services;

namespace Vms.Desktop.Avalonia.ViewModels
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

    public partial class LiveViewModel : ViewModelBase
    {
        private readonly WanApiService _api;

        [ObservableProperty]
        private int _gridLayout = 4; // 1, 4 (2x2), 9 (3x3), 16 (4x4)

        [ObservableProperty]
        private ObservableCollection<LiveCameraTile> _tiles = new();

        [ObservableProperty]
        private ObservableCollection<string> _availableCameras = new();

        [ObservableProperty]
        private string? _selectedCamera;

        public LiveViewModel(WanApiService api)
        {
            _api = api;
            InitializeTiles(4);
            LoadCameras();
        }

        private void InitializeTiles(int count)
        {
            Tiles.Clear();
            for (int i = 0; i < count; i++)
            {
                Tiles.Add(new LiveCameraTile
                {
                    SlotIndex = i,
                    CameraName = $"Camera {i + 1}",
                    IsStreaming = false,
                    StreamInfo = "Standby"
                });
            }
        }

        private void LoadCameras()
        {
            AvailableCameras.Add("CAM-01: Entrance Gate");
            AvailableCameras.Add("CAM-02: Main Lobby");
            AvailableCameras.Add("CAM-03: Parking Lot A");
            AvailableCameras.Add("CAM-04: Perimeter North");
            AvailableCameras.Add("CAM-05: Server Room");
            AvailableCameras.Add("CAM-06: Warehouse 1");
        }

        [RelayCommand]
        public void SetLayout(int layoutSize)
        {
            GridLayout = layoutSize;
            InitializeTiles(layoutSize);
        }

        [RelayCommand]
        public void StartStreamingTile(LiveCameraTile? tile)
        {
            if (tile == null) return;
            tile.IsStreaming = !tile.IsStreaming;
            tile.StreamInfo = tile.IsStreaming ? "1080p | 25 FPS | H.264" : "Stopped";
        }
    }
}
