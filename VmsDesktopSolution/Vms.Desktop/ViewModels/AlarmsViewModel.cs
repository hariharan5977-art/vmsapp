using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Vms.Desktop.ViewModels
{
    public partial class AlarmEventViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _id = Guid.NewGuid().ToString();

        [ObservableProperty]
        private DateTime _timestamp = DateTime.Now;

        [ObservableProperty]
        private string _deviceName = string.Empty;

        [ObservableProperty]
        private string _channelName = string.Empty;

        [ObservableProperty]
        private string _alarmType = "Motion"; // Motion, Line Crossing, Intrusion, Face

        [ObservableProperty]
        private string _severity = "Medium"; // Low, Medium, High, Critical

        [ObservableProperty]
        private string _status = "Unread"; // Unread, Ack, Resolved
    }

    public partial class AlarmsViewModel : ObservableObject
    {
        public ObservableCollection<AlarmEventViewModel> AlarmLogs { get; } = new();

        public AlarmsViewModel()
        {
        }

        public void AddAlarm(Vms.Core.Models.AlarmInfo alarm)
        {
            System.Windows.Application.Current.Dispatcher.BeginInvoke(() => {
                AlarmLogs.Insert(0, new AlarmEventViewModel { 
                    DeviceName = alarm.DeviceName, 
                    ChannelName = string.IsNullOrEmpty(alarm.ChannelName) ? $"Channel {alarm.Channel + 1}" : alarm.ChannelName, 
                    AlarmType = alarm.AlarmType, 
                    Severity = "High",
                    Timestamp = alarm.Timestamp,
                    Status = "Unread"
                });

                // Keep only last 100 logs
                while (AlarmLogs.Count > 100)
                    AlarmLogs.RemoveAt(AlarmLogs.Count - 1);
            });
        }

        [RelayCommand]
        public void ClearAlarms()
        {
            AlarmLogs.Clear();
        }
    }
}
