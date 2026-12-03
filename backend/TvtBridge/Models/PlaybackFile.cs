namespace TvtBridge.Models
{
    public class PlaybackFile
    {
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public long Size { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int FileIndex { get; set; }
        public int DiskIndex { get; set; }
    }
}
