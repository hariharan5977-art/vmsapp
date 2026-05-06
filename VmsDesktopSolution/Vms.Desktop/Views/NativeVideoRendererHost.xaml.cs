using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Drawing;

namespace Vms.Desktop.Views
{
    public partial class NativeVideoRendererHost : System.Windows.Controls.UserControl
    {
        private readonly System.Windows.Forms.Panel _videoPanel = new();
        private readonly System.Windows.Forms.PictureBox _surface = new();

        public NativeVideoRendererHost()
        {
            InitializeComponent();
            
            _videoPanel.Dock = DockStyle.Fill;
            _videoPanel.BackColor = System.Drawing.Color.Black;
            _surface.Dock = DockStyle.Fill;
            _surface.BackColor = System.Drawing.Color.Black;
            _videoPanel.Controls.Add(_surface);
            
            Host.Child = _videoPanel;
        }

        public IntPtr GetHwnd()
        {
            if (!_surface.IsHandleCreated) _surface.CreateControl();
            return _surface.Handle;
        }

        public void SetStatus(string text, bool visible = true)
        {
            Dispatcher.Invoke(() =>
            {
                OverlayText.Text = text;
                Overlay.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            });
        }

        public void Clear()
        {
            SetStatus("", false);
        }
    }
}
