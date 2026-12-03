using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Vms.SdkAdapter.Wrappers
{
    public class NativePlayerSdk
    {
        private const string VA_DLL = "VADecoder.dll";
        private const string DISPLAY_DLL = "VideoDisplaySDK.dll";

        #region VADecoder.dll

        // Initialized the decoder engine
        [DllImport(VA_DLL, EntryPoint = "?VA_Dec_Init@@YAHXZ", CallingConvention = CallingConvention.Cdecl)]
        public static extern int VA_Dec_Init();

        // Cleanup the decoder engine
        [DllImport(VA_DLL, EntryPoint = "?VA_Dec_Cleanup@@YAHXZ", CallingConvention = CallingConvention.Cdecl)]
        public static extern int VA_Dec_Cleanup();

        // Create a decoder instance
        // type: 0 = H264, 1 = HEVC/H265
        [DllImport(VA_DLL, EntryPoint = "?VA_Dec_CreateDecoder@@YAHAEAHH@Z", CallingConvention = CallingConvention.Cdecl)]
        public static extern int VA_Dec_CreateDecoder(ref int decoderId, int type);

        // Decode a video frame
        [DllImport(VA_DLL, EntryPoint = "?VA_Dec_DecodeVideo@@YAHHPEAEH0AEAH@Z", CallingConvention = CallingConvention.Cdecl)]
        public static extern int VA_Dec_DecodeVideo(int decoderId, IntPtr inputData, int inputLen, IntPtr outputData, ref int outputLen);

        // Destroy a decoder instance
        [DllImport(VA_DLL, EntryPoint = "?VA_Dec_DestroyDecoder@@YAHH@Z", CallingConvention = CallingConvention.Cdecl)]
        public static extern int VA_Dec_DestroyDecoder(int decoderId);

        #endregion

        #region VideoDisplaySDK.dll (D3D11 Rendering)

        [StructLayout(LayoutKind.Sequential)]
        public struct DISPLAY_PORT
        {
            public ushort index;
            public ushort zOrder;
            public ushort xPos;
            public ushort yPos;
            public ushort cx;
            public ushort cy;
            public ushort channel;
            public ushort streamType;
            public uint deviceID;
            public uint liveHandle;
            public IntPtr drawCallBackFunc;
            public IntPtr cbParam;
        }

        [DllImport(DISPLAY_DLL, EntryPoint = "DISPLAY_Init", CallingConvention = CallingConvention.StdCall)]
        private static extern int DISPLAY_Init_Internal(IntPtr hWnd, int maxPortNum, int eRenderType);

        [DllImport(DISPLAY_DLL, EntryPoint = "DISPLAY_SetDisplayPort", CallingConvention = CallingConvention.StdCall)]
        private static extern int DISPLAY_SetDisplayPort_Internal(IntPtr hWnd, ref DISPLAY_PORT pDisplayPort, int portNum);

        [DllImport(DISPLAY_DLL, EntryPoint = "DISPLAY_VideoOut", CallingConvention = CallingConvention.StdCall)]
        private static extern int DISPLAY_VideoOut_Internal(IntPtr hWnd, uint deviceID, ushort channel, ushort streamType, IntPtr pData, int dataLen, long llTime);

        [DllImport(DISPLAY_DLL, EntryPoint = "DISPLAY_Stop", CallingConvention = CallingConvention.StdCall)]
        private static extern int DISPLAY_Stop_Internal(IntPtr hWnd);

        public static int DISPLAY_Init()
        {
            try
            {
                // MP_RENDER_D3D = 2
                return DISPLAY_Init_Internal(IntPtr.Zero, 128, 2);
            }
            catch { return -1; }
        }

        public static int DISPLAY_SetDisplayPort(int port, IntPtr hWnd, int reserved)
        {
            try
            {
                var dp = new DISPLAY_PORT
                {
                    index = (ushort)port,
                    zOrder = 0,
                    xPos = 0,
                    yPos = 0,
                    cx = 1920,
                    cy = 1080,
                    channel = (ushort)port,
                    streamType = 1, // STREAM_TYPE_LIVE
                    deviceID = (uint)port,
                    liveHandle = (uint)port
                };
                return DISPLAY_SetDisplayPort_Internal(hWnd, ref dp, 1);
            }
            catch { return -1; }
        }

        public static int DISPLAY_VideoOut(int port, IntPtr data, int len, int width, int height, int format)
        {
            try
            {
                return DISPLAY_VideoOut_Internal(IntPtr.Zero, (uint)port, (ushort)port, 1, data, len, 0);
            }
            catch { return -1; }
        }

        public static int DISPLAY_Stop(int port)
        {
            try
            {
                return DISPLAY_Stop_Internal(IntPtr.Zero);
            }
            catch { return -1; }
        }

        #endregion
    }
}
