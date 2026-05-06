
using System;
using System.Text;
using System.Runtime.InteropServices;
using DevSdkByCS;

namespace TestLogin
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Initializing SDK...");
            if (!DevSdkHelper.NET_SDK_Init())
            {
                Console.WriteLine("SDK Init Failed");
                return;
            }

            string ip = "192.168.1.150";
            ushort port = 9008;
            string user = "admin";
            string pass = "123456"; // Trying common default if unknown

            var info = new NET_SDK_DEVICEINFO();
            Console.WriteLine($"Attempting login to {ip}:{port}...");
            int handle = DevSdkHelper.NET_SDK_Login(ip, port, user, pass, ref info);

            if (handle > 0)
            {
                Console.WriteLine($"SUCCESS! Handle: {handle}");
                Console.WriteLine($"Device Name: {Encoding.Default.GetString(info.deviceName).TrimEnd('\0')}");
                DevSdkHelper.NET_SDK_Logout(handle);
            }
            else
            {
                uint err = DevSdkHelper.NET_SDK_GetLastError();
                Console.WriteLine($"FAILED! Error: {err}");
            }

            DevSdkHelper.NET_SDK_Cleanup();
        }
    }
}
