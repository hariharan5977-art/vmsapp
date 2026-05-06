using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Vms.Desktop.Models
{
    public enum StartupStepState
    {
        Pending,
        Running,
        Success,
        Failed,
        Warning,
        Skipped
    }

    public partial class StartupStepModel : ObservableObject
    {
        [ObservableProperty] private string _name = string.Empty;
        [ObservableProperty] private string _detail = string.Empty;
        [ObservableProperty] private StartupStepState _state = StartupStepState.Pending;
        [ObservableProperty] private bool _isCritical = true;

        public StartupStepModel(string name, string detail, bool isCritical = true)
        {
            Name = name;
            Detail = detail;
            IsCritical = isCritical;
        }
    }
}
