using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Vms.Desktop.ViewModels
{
    public partial class DeviceNodeViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private bool _isOnline = true;

        [ObservableProperty]
        private string _id = string.Empty;

        [ObservableProperty]
        private string _ip = string.Empty;

        [ObservableProperty]
        private string _type = "camera";

        [ObservableProperty]
        private bool _isExpanded = true;
        
        [ObservableProperty]
        private double _storagePercentage = 0;
        
        [ObservableProperty]
        private string _storageText = string.Empty;
        
        [ObservableProperty]
        private bool _hasStorageData = false;

        [ObservableProperty]
        private bool _isLivePlaying = false;

        [ObservableProperty]
        private bool _isPlaybackPlaying = false;

        public bool IsMultiChannel => Channels.Count > 1 || (Type != null && Type.ToLower().Contains("nvr"));

        public string IpAddress => !string.IsNullOrEmpty(Ip) ? Ip : (ParentDevice?.IpAddress ?? string.Empty);
        public string CloudId => ParentDevice?.CloudId ?? string.Empty;

        public Vms.Core.Models.DeviceInfo? ParentDevice { get; set; }

        public ObservableCollection<ChannelNodeViewModel> Channels { get; } = new();

        partial void OnIsOnlineChanged(bool value)
        {
            foreach (var ch in Channels)
            {
                ch.IsOnline = value;
            }
        }
    }

    public partial class ChannelNodeViewModel : ObservableObject
    {
        public Vms.Core.Models.DeviceInfo? ParentDevice { get; set; }

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _deviceId = string.Empty;

        [ObservableProperty]
        private int _channelIndex = 0;

        [ObservableProperty]
        private bool _isStreaming = false;

        [ObservableProperty]
        private bool _isOnline = true;

        [ObservableProperty]
        private bool _isLivePlaying = false;

        [ObservableProperty]
        private bool _isPlaybackPlaying = false;

        [ObservableProperty]
        private string _id = string.Empty;
    }
}
