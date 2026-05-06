#r "DevSdkByCS.dll"
using System;
using DevSdkByCS;
using System.Runtime.InteropServices;
using System.Threading;

bool init = DevSdkHelper.NET_SDK_Init();
Console.WriteLine($"Init: {init}");

DevSdkHelper.NET_SDK_SetConnectTime(30000, 5);
DevSdkHelper.NET_SDK_SetNat2Addr("p2p.tvt.com", 0);

var devInfo = new NET_SDK_DEVICEINFO();
Console.WriteLine("Trying NAT 2.0 with empty IP...");
int handle = DevSdkHelper.NET_SDK_LoginEx("", 6036, "admin", "123456", ref devInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20, "N172A0A6570F");
Console.WriteLine($"Handle: {handle}. Error: {DevSdkHelper.NET_SDK_GetLastError()}");

if (handle <= 0) {
    Console.WriteLine("Trying NAT 1.0 with empty IP...");
    handle = DevSdkHelper.NET_SDK_LoginEx("", 6036, "admin", "123456", ref devInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT, "N172A0A6570F");
    Console.WriteLine($"Handle: {handle}. Error: {DevSdkHelper.NET_SDK_GetLastError()}");
}

if (handle <= 0) {
    Console.WriteLine("Trying NAT 2.0 with SN as IP...");
    handle = DevSdkHelper.NET_SDK_LoginEx("N172A0A6570F", 6036, "admin", "123456", ref devInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20, "N172A0A6570F");
    Console.WriteLine($"Handle: {handle}. Error: {DevSdkHelper.NET_SDK_GetLastError()}");
}

if (handle <= 0) {
    Console.WriteLine("Trying NAT 2.0 with empty IP and OF...");
    handle = DevSdkHelper.NET_SDK_LoginEx("", 6036, "admin", "123456", ref devInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20, "N172A0A657OF");
    Console.WriteLine($"Handle: {handle}. Error: {DevSdkHelper.NET_SDK_GetLastError()}");
}

if (handle <= 0) {
    Console.WriteLine("Trying NAT 1.0 with empty IP and OF...");
    handle = DevSdkHelper.NET_SDK_LoginEx("", 6036, "admin", "123456", ref devInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT, "N172A0A657OF");
    Console.WriteLine($"Handle: {handle}. Error: {DevSdkHelper.NET_SDK_GetLastError()}");
}

if (handle > 0) {
    Console.WriteLine($"SUCCESS! Device: {System.Text.Encoding.Default.GetString(devInfo.deviceName)}");
    DevSdkHelper.NET_SDK_Logout(handle);
}
DevSdkHelper.NET_SDK_Cleanup();
