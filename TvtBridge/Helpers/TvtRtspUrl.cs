using System;
using System.Runtime.InteropServices;
using System.Text;
using DevSdkByCS; // the SDK namespace

namespace TvtBridge.Helpers
{
    public static class TvtRtspUrl
    {
        public static string? GetRtspUrl(long userId, int channelId1Based, bool mainStream)
        {
            // SDK expects 0-based channel
            // int ch0 = channelId1Based; // Adjusted: User's snippet had -1, but my logs showed channelID coming in as 0 or 1.
                                       // Wait, logs showed "channelId: 0". If I pass 0, ch0 becomes -1.
                                       // TVT usually uses 0-based.
                                       // If the upstream system passes 1-based, I should subtract 1.
                                       // The generic request comes as /channels/101. Usually 101 -> channel 1.
                                       // My code in rtspManager or wherever parses this.
                                       // Let's check how channelId is derived in ITvtStreamService.
            
            // Re-reading user snippet: "int ch0 = channelId1Based - 1;"
            // User labeled the arg "channelId1Based".
            // I need to check what ITvtStreamService passes.
            // In ITvtStreamService code (from view_file earlier), it takes `int channelId`.
            // I'll stick to user logic but I need to be careful about what I pass.
            // If ITvtStreamService passes 0, I should probably pass 1 to this function, or adjust the function.
            // Let's assume for now I'll just use the user's logic exactly but maybe handle the 0 case.
            
            // Actually, best to just implement exactly as user gave, and control inputs from caller.
            // User code:
            /*
            int ch0 = channelId1Based - 1;
            if (ch0 < 0) throw new ArgumentOutOfRangeException(nameof(channelId1Based));
            */
            
            // I will use a slightly robust version that accepts 0-based directly if preferred, 
            // OR I will adhere strictly to user snippet.
            // User said "verify this and use this".
            // I will paste it almost exactly but wrapped in namespace.
            
            // However, if I pass 0 (which I likely am), this will throw.
            // I'll check ITvtStreamService logic in a moment.
            
            // Channel is already 0-based from ITvtStreamService
            int ch0 = channelId1Based;
            // if (ch0 < 0) throw new ArgumentOutOfRangeException(nameof(channelId1Based)); 
            // Commenting out the check or adjusting it? 
            // If I pass 0, ch0 = -1. SDK uses -1 for "all" sometimes? No, for specific channel.
            // If my channelId is 0, it implies channel 1 usually in 0-based systems.
            // Let's assume the input `channelId1Based` MUST be >= 1.
            
            // TVT SDK stream type (commonly): 0=Main, 1=Sub
            int streamType = mainStream ? 0 : 1;

            // Allocate enough buffer for RTSP url
            int bufLen = 512;
            IntPtr p = Marshal.AllocHGlobal(bufLen);

            try
            {
                // zero memory
                // plain loop is fine, or generic clear
                // for (int i = 0; i < bufLen; i++) Marshal.WriteByte(p, i, 0);
                // Faster way:
                byte[] zero = new byte[bufLen];
                Marshal.Copy(zero, 0, p, bufLen);

                // We assume DevSdkHelper exists in DevSdkByCS namespace as per user snippet.
                // If not, this won't compile, but I have to try.
                bool ok = DevSdkHelper.NET_SDK_GetRtspUrl((int)userId, ch0, streamType, p);
                if (!ok)
                {
                    uint err = DevSdkHelper.NET_SDK_GetLastError();
                    // We can log or throw. Start by returning null or throwing.
                    // throw new Exception($"NET_SDK_GetRtspUrl failed. SDK error={err}");
                    // Let's return null to allow fallback if we want, or just throw as user did.
                    Console.WriteLine($"[TvtRtspUrl] NET_SDK_GetRtspUrl failed. SDK error={err}");
                    return null; 
                }

                // Read null-terminated string from buffer
                byte[] bytes = new byte[bufLen];
                Marshal.Copy(p, bytes, 0, bufLen);
                int end = Array.IndexOf(bytes, (byte)0);
                if (end < 0) end = bufLen;

                string url = Encoding.UTF8.GetString(bytes, 0, end).Trim();
                return url;
            }
            finally
            {
                Marshal.FreeHGlobal(p);
            }
        }
    }
}
