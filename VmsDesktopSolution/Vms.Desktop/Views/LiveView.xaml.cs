using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using UserControl = System.Windows.Controls.UserControl;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using System.Windows.Input;
using Vms.Desktop.ViewModels;

namespace Vms.Desktop.Views
{
    public partial class LiveView : System.Windows.Controls.UserControl
    {
        public LiveView()
        {
            InitializeComponent();
        }

        private void ChannelNode_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is FrameworkElement element)
            {
                if (element.DataContext is ChannelNodeViewModel channel)
                {
                    if (channel.IsOnline)
                        DragDrop.DoDragDrop(element, channel, DragDropEffects.Link);
                }
                else if (element.DataContext is DeviceNodeViewModel devNode && (devNode.Type?.ToLower() == "camera" || devNode.Type?.ToLower() == "ipc" || devNode.Type?.ToLower() == "ptz") && devNode.ParentDevice != null)
                {
                    if (devNode.IsOnline)
                    {
                        var fakeChannel = new ChannelNodeViewModel 
                        {
                            Name = devNode.Name,
                            DeviceId = devNode.ParentDevice.Id,
                            ChannelIndex = 0,
                            Id = $"{devNode.ParentDevice.Id}_fake_0",
                            IsOnline = devNode.IsOnline,
                            ParentDevice = devNode.ParentDevice
                        };
                        DragDrop.DoDragDrop(element, fakeChannel, DragDropEffects.Link);
                    }
                }
            }
        }

        private void PtzBtn_Down(object sender, MouseButtonEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string cmd)
            {
                if (DataContext is LiveViewModel vm)
                {
                    System.Diagnostics.Debug.WriteLine($"[View] PtzBtn_Down: {cmd}");
                    vm.PtzCommand(cmd);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[View] ERROR: PtzBtn_Down failed. DataContext is {DataContext?.GetType().Name ?? "NULL"}");
                }
            }
        }

        private void PtzBtn_Up(object sender, MouseEventArgs e)
        {
            if (DataContext is LiveViewModel vm)
            {
                string cmd = (sender as Button)?.Tag as string ?? "STOP";
                System.Diagnostics.Debug.WriteLine($"[View] PtzBtn_Up (Stop): {cmd}");
                vm.PtzStop(); // Dedicated stop call to be extra safe
            }
        }


        private void DevicesTreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is LiveViewModel vm)
            {
                if (DevicesTreeView.SelectedItem is ChannelNodeViewModel ch)
                {
                    if (ch.IsOnline) vm.PlayChannelCommand.Execute(ch);
                }
                else if (DevicesTreeView.SelectedItem is DeviceNodeViewModel devNode)
                {
                    // USER REQUEST: Click on NVR device name twice should start all channels
                    vm.PlayDeviceChannelsCommand.Execute(devNode);
                }
            }
        }

        private void DevicesTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            // ⚡ PRE-WARM: When the user single-clicks a device or channel,
            // proactively trigger a background SDK login on the bridge.
            // By the time they double-click to play, login is already complete → near-instant stream start.
            string? deviceId = null;

            if (e.NewValue is ChannelNodeViewModel ch)
                deviceId = ch.ParentDevice?.Id ?? ch.DeviceId;
            else if (e.NewValue is DeviceNodeViewModel devNode)
                deviceId = devNode.Id;

            if (!string.IsNullOrEmpty(deviceId))
            {
                var api = Vms.Desktop.ServiceLocator.ApiService;
                if (api != null)
                {
                    _ = api.PreWarmDeviceAsync(deviceId); // fire-and-forget
                }
            }
        }


        private void TalkBtn_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
             try 
             {
                 string logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_talk_debug.log");
                 System.IO.File.AppendAllText(logPath, $"[{System.DateTime.Now:HH:mm:ss.fff}] [View] TalkBtn_PreviewMouseDown fired.\n");
                 
                 // Show a MessageBox to be 100% sure we see the click
                 // System.Windows.MessageBox.Show("Talk Button Clicked!"); 

                  if (DataContext is LiveViewModel vm)
                 {
                     System.IO.File.AppendAllText(logPath, $"[{System.DateTime.Now:HH:mm:ss.fff}] [View] DataContext OK. Calling ToggleMic.\n");
                     vm.ToggleMic();
                     e.Handled = true; // Prevent the event from bubbling or re-triggering
                 }
                 else
                 {
                     System.IO.File.AppendAllText(logPath, $"[{System.DateTime.Now:HH:mm:ss.fff}] [View] ERROR: DataContext is {DataContext?.GetType().Name ?? "NULL"}\n");
                 }
             } 
             catch (System.Exception ex)
             {
                 try { System.IO.File.AppendAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_talk_debug.log"), $"[{System.DateTime.Now:HH:mm:ss.fff}] [View] PreviewMouseDown Exception: {ex.Message}\n"); } catch {}
             }
        }

        private void GridMenuBtn_Close(object sender, RoutedEventArgs e)
        {
            if (GridMenuBtn != null)
            {
                GridMenuBtn.IsChecked = false;
            }
        }
    }
}
