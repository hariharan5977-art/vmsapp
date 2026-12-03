using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace TvtBridge.Forms
{
    public class VideoForm : Form
    {
        public PictureBox? VideoSurface { get; private set; }
        public string SessionId { get; private set; }
        public int ChannelId { get; private set; }
        public int StreamType { get; private set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long SdkHandle { get; set; } = 0;

        public event Action<VideoForm>? OnCloseRequest;

        public VideoForm(string sessionId, int channelId, int streamType)
        {
            SessionId = sessionId;
            ChannelId = channelId;
            StreamType = streamType;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = $"Channel {ChannelId} - {(StreamType == 0 ? "Main" : "Sub")}";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.WindowsDefaultLocation;
            this.BackColor = Color.Black;

            VideoSurface = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Black,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
            
            this.Controls.Add(VideoSurface);
            this.FormClosing += VideoForm_FormClosing;
        }

        private void VideoForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            OnCloseRequest?.Invoke(this);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
