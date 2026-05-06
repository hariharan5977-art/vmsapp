using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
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

        // Initialize the display engine
        [DllImport(DISPLAY_DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int DISPLAY_Init();

        // Set the rendering port (Window Handle)
        [DllImport(DISPLAY_DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int DISPLAY_SetDisplayPort(int port, IntPtr hWnd, int reserved);

        // Input decoded data to display
        // format: 0=YV12, 1=YUV420P, etc.
        [DllImport(DISPLAY_DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int DISPLAY_VideoOut(int port, IntPtr data, int len, int width, int height, int format);

        // Stop display on a port
        [DllImport(DISPLAY_DLL, CallingConvention = CallingConvention.Cdecl)]
        public static extern int DISPLAY_Stop(int port);

        #endregion
    }
}
