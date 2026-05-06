using System;
using TvtVms.Core.Sdk;

namespace TvtVms.Video
{
    // ────────────────────────────────────────────────────────
    //  Codec
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    //  VideoFrame  —  output from decoder
    // ────────────────────────────────────────────────────────

    /// <summary>
    /// Decoded video frame. If IsHardwareFrame=true, TexturePtr holds a
    /// D3D11 Texture2D* (cast back via ComPtr/IntPtr). Otherwise SoftwareBuffer
    /// holds NV12 or BGRA data that must be uploaded to GPU.
    /// </summary>
    public sealed class VideoFrame : IDisposable
    {
        public IntPtr  TexturePtr      { get; init; }    // D3D11 Texture2D handle (GPU path)
        public byte[]? SoftwareBuffer  { get; init; }    // NV12/BGRA CPU fallback
        public int     Width           { get; init; }
        public int     Height          { get; init; }
        public long    TimestampMs     { get; init; }
        public bool    IsHardwareFrame { get; init; }
        public CodecType Codec         { get; init; }
        internal Action? _release = null;                        // Called on Dispose

        public void Dispose() => _release?.Invoke();
    }

    // ────────────────────────────────────────────────────────
    //  IVideoDecoder
    // ────────────────────────────────────────────────────────

    /// <summary>
    /// Stateful per-channel H264/H265 decoder.
    /// One instance per live tile or playback view.
    /// </summary>
    public interface IVideoDecoder : IDisposable
    {
        CodecType Codec              { get; }
        bool      IsHardwareAccel    { get; }

        /// <summary>Call once before DecodePacket. Width/height from SPS (can be 0 for auto).</summary>
        bool Initialize(int width, int height, CodecType codec);

        /// <summary>
        /// Submit one NAL packet. Returns a VideoFrame on success, null if decoder
        /// is buffering (PTS reorder) or packet is non-video.
        /// Caller MUST call frame.Dispose() after rendering.
        /// </summary>
        VideoFrame? DecodePacket(NalPacket packet);

        /// <summary>Flush decoder state (on seek or stream restart).</summary>
        void Flush();

        float AverageDecodeMs { get; }
        int   DecodedFrameCount { get; }
    }

    // ────────────────────────────────────────────────────────
    //  IVideoRenderer
    // ────────────────────────────────────────────────────────

    /// <summary>
    /// Presents VideoFrames into a native Win32 HWND backed by a D3D11 SwapChain.
    /// Use D3D11RendererWpf with HwndHost so WPF airspace is not an issue.
    /// </summary>
    public interface IVideoRenderer : IDisposable
    {
        /// <param name="windowHandle">Win32 HWND from HwndHost.BuildWindowCore.</param>
        bool Initialize(IntPtr windowHandle, int width, int height);

        void RenderFrame(VideoFrame frame);

        void Resize(int width, int height);

        float AverageRenderMs { get; }
    }
}
