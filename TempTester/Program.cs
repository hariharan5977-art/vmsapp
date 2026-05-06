using System;
using System.Runtime.InteropServices;
using DevSdkByCS;

namespace TempTester
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine($"Size of NET_SDK_CLIENTINFO: {Marshal.SizeOf<NET_SDK_CLIENTINFO>()}");
        }
    }
}
