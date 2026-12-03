using System;
using TvtVms.Core.Sdk;

namespace TvtVms.Video
{
    /*
     * NalParser — AnnexB H.264 / H.265 NAL unit scanner
     * ───────────────────────────────────────────────────
     * TVT SDK delivers raw Annex-B stream data in its live/playback callback.
     * This parser detects:
     *   • I-frame (IDR NAL, or BLA/CRA for H.265)
     *   • SPS/PPS (needed to initialise the MF decoder)
     *   • Video vs audio frames
     *
     * Usage:
     *   var parser = new NalParser(CodecType.H264);
     *   var info   = parser.Inspect(buffer, length);
     *   // info.FrameType, info.HasSps, info.HasPps
     *
     * IMPORTANT: The SDK may OR may NOT prepend a proprietary frame header
     * (usually 40 bytes for TVT). If your packets don't start with 0x00000001
     * or 0x000001, strip the SDK header first (offset stored in frameInfo.headerLength).
     */

    public enum NalType : byte
    {
        // H.264
        H264_Unspecified = 0,
        H264_NonIDR      = 1,
        H264_IDR         = 5,
        H264_SEI         = 6,
        H264_SPS         = 7,
        H264_PPS         = 8,
        H264_AUD         = 9,

        // H.265 (HEVC)
        H265_TRAIL_R     = 1,
        H265_IDR_W_RADL  = 19,
        H265_IDR_N_LP    = 20,
        H265_CRA_NUT     = 21,
        H265_VPS         = 32,
        H265_SPS         = 33,
        H265_PPS         = 34,
    }

    public record NalInspection(
        NalFrameType FrameType,
        bool HasSps,
        bool HasPps,
        bool HasVps,          // H.265 only
        CodecType Codec,
        int FirstNalOffset    // byte offset of first NAL start code in buffer
    );

    public sealed class NalParser
    {
        private readonly CodecType _codec;

        public NalParser(CodecType codec) => _codec = codec;

        public NalInspection Inspect(byte[] data, int length)
        {
            int  offset     = 0;
            bool hasSps     = false;
            bool hasPps     = false;
            bool hasVps     = false;
            bool isIFrame   = false;
            bool isVideo    = false;
            int  firstNalOff = -1;

            while (offset < length - 4)
            {
                // Find next start code: 0x00000001 (4-byte) or 0x000001 (3-byte)
                int scLen = FindStartCode(data, offset, length, out int scPos);
                if (scLen == 0) break;

                int nalStart = scPos + scLen;
                if (firstNalOff < 0) firstNalOff = scPos;

                if (nalStart >= length) break;

                byte nalHeader = data[nalStart];

                if (_codec == CodecType.H264)
                {
                    var nt = (NalType)(nalHeader & 0x1F);
                    isVideo = true;
                    switch (nt)
                    {
                        case NalType.H264_IDR:  isIFrame = true; break;
                        case NalType.H264_SPS:  hasSps   = true; break;
                        case NalType.H264_PPS:  hasPps   = true; break;
                        case NalType.H264_NonIDR: break; // P/B frame
                    }
                }
                else // H.265
                {
                    var nt = (NalType)((nalHeader >> 1) & 0x3F);
                    isVideo = true;
                    switch (nt)
                    {
                        case NalType.H265_IDR_W_RADL:
                        case NalType.H265_IDR_N_LP:
                        case NalType.H265_CRA_NUT: isIFrame = true; break;
                        case NalType.H265_SPS:     hasSps   = true; break;
                        case NalType.H265_PPS:     hasPps   = true; break;
                        case NalType.H265_VPS:     hasVps   = true; break;
                    }
                }

                offset = nalStart + 1;
            }

            var frameType = !isVideo        ? NalFrameType.Unknown
                          : isIFrame        ? NalFrameType.IFrame
                          :                   NalFrameType.Video;

            return new NalInspection(frameType, hasSps, hasPps, hasVps, _codec,
                                     Math.Max(0, firstNalOff));
        }

        /// <summary>Augments a NalPacket with parsed frame-type info.</summary>
        public NalPacket Enrich(NalPacket pkt)
        {
            // If SDK already tagged IFrame, trust it
            if (pkt.FrameType == NalFrameType.IFrame) return pkt;

            var info = Inspect(pkt.Data, pkt.Length);
            if (info.FrameType == NalFrameType.Unknown) return pkt;

            return pkt with { FrameType = info.FrameType };
        }

        // ── Helpers ───────────────────────────────────────────────

        /// <returns>Start code length (3 or 4), or 0 if not found. Sets scPos to its offset.</returns>
        private static int FindStartCode(byte[] data, int from, int length, out int scPos)
        {
            for (int i = from; i < length - 3; i++)
            {
                if (data[i] == 0x00 && data[i + 1] == 0x00)
                {
                    if (data[i + 2] == 0x01) { scPos = i; return 3; }
                    if (i + 3 < length && data[i + 2] == 0x00 && data[i + 3] == 0x01)
                    {
                        scPos = i; return 4;
                    }
                }
            }
            scPos = -1; return 0;
        }

        // ── Static helpers for quick IFrame check ─────────────────

        public static bool IsIFrame_H264(byte[] data, int offset = 0)
        {
            // Quick scan: look for IDR NAL (type 5) anywhere in first KB
            int limit = Math.Min(offset + 1024, data.Length - 4);
            for (int i = offset; i < limit; i++)
            {
                if (data[i] == 0x00 && data[i+1] == 0x00 && data[i+2] == 0x01)
                {
                    var nt = data[i+3] & 0x1F;
                    if (nt == 5) return true;
                }
            }
            return false;
        }

        public static bool IsIFrame_H265(byte[] data, int offset = 0)
        {
            int limit = Math.Min(offset + 1024, data.Length - 4);
            for (int i = offset; i < limit; i++)
            {
                if (data[i] == 0x00 && data[i+1] == 0x00 && data[i+2] == 0x01)
                {
                    var nt = (data[i+3] >> 1) & 0x3F;
                    if (nt == 19 || nt == 20 || nt == 21) return true;
                }
            }
            return false;
        }
    }
}
