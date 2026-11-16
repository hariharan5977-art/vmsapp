// =============================================================================
// ⚠️  STABLE PIPELINE — DO NOT MODIFY WITHOUT RUNNING FULL SDK LOGIN TESTS
//    TVT SDK Device Login (NET_SDK_Login_Ex), Alarm Callback, Channel Discovery
//    Multi-port probing + Cloud ID NAT traversal supported
//    Snapshot: VmsDesktopSolution\_StreamingCore\stable\TvtDeviceService.cs
//    Last verified: Working — NVR + IPC SDK login with fallback ports
// =============================================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using DevSdkByCS;
using Vms.Core.Models;
using Vms.Core.Services;
using Vms.SdkAdapter.Wrappers;

namespace Vms.SdkAdapter.Services
{
    public class TvtDeviceService : IDeviceService
    {
        private bool _isInitialized = false;
        private static readonly Dictionary<int, DeviceInfo> _activeDevices = new Dictionary<int, DeviceInfo>();
        private static NET_MESSAGE_CALLBACK _alarmCallback = null!;

        public event Action<AlarmInfo> AlarmReceived = delegate { };

        public bool InitSdk()
        {
            if (_isInitialized) return true;

            bool result = DevSdkHelper.NET_SDK_Init();
            if (result)
            {
                DevSdkHelper.NET_SDK_SetConnectTime(5000, 3);
                DevSdkHelper.NET_SDK_SetReconnect(5000, true);
                try { DevSdkHelper.NET_SDK_SetNat2Addr("d2020.autonat.com", 7968); } catch { }
                
                // Initialize hardware decoder and display engine
                try {
                    Wrappers.NativePlayerSdk.VA_Dec_Init();
                    Wrappers.NativePlayerSdk.DISPLAY_Init();
                } catch { }
                
                // Enable SDK Logging for debugging
                try {
                    string logDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SdkLogs");
                    if (!System.IO.Directory.Exists(logDir)) System.IO.Directory.CreateDirectory(logDir);
                    DevSdkHelper.NET_SDK_SetLogToFile(true, logDir, true, 3);
                } catch { }

                // Initialize global alarm callback
                _alarmCallback = GlobalAlarmHandler;
                DevSdkHelper.NET_SDK_SetDVRMessageCallBack(_alarmCallback, IntPtr.Zero);

                _isInitialized = true;
                return true;
            }

            return false;
        }

        private void GlobalAlarmHandler(int lCommand, int lUserID, IntPtr pBuf, uint dwBufLen, IntPtr pUser)
        {
            if (lCommand == (int)NET_SDK_DEVICE_MSG_TYPE.NET_SDK_ALARM)
            {
                // Parse Alarm info
                // Structure is often NET_SDK_ALARMINFO or NET_SDK_ALARMINFO_EX
                try 
                {
                    var alarmData = System.Runtime.InteropServices.Marshal.PtrToStructure<NET_SDK_ALARMINFO_EX>(pBuf);
                    
                    DeviceInfo? device = null;
                    lock(_activeDevices)
                    {
                        _activeDevices.TryGetValue(lUserID, out device!);
                    }

                    if (device != null)
                    {
                        var alarmType = (NET_SDK_N9000_ALARM_TYPE)alarmData.dwAlarmType;
                        
                        // We only care about Motion for now as per user request
                        if (alarmType == NET_SDK_N9000_ALARM_TYPE.NET_SDK_N9000_ALARM_TYPE_MOTION)
                        {
                            DateTime alarmTs = DateTime.Now;
                            try
                            {
                                string timeStr = System.Text.Encoding.Default.GetString(alarmData.alarmTime).TrimEnd('\0');
                                if (!string.IsNullOrWhiteSpace(timeStr))
                                {
                                    if (DateTime.TryParse(timeStr, out var parsed)) alarmTs = parsed;
                                    else if (DateTime.TryParseExact(timeStr, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var parsedExact)) alarmTs = parsedExact;
                                }
                            }
                            catch { }

                            // Fetch the actual mapped channel name if it already exists, instead of defaulting to generic string
                            string camName = $"{device.Name} CH{alarmData.dwChannel + 1}";
                            var chList = GetChannels(device);
                            var targetChan = chList.FirstOrDefault(c => c.ChannelIndex == alarmData.dwChannel);
                            if (targetChan != null && !string.IsNullOrWhiteSpace(targetChan.Name))
                            {
                                camName = targetChan.Name;
                            }

                            AlarmReceived?.Invoke(new AlarmInfo
                            {
                                DeviceId = device.Id,
                                DeviceName = device.Name,
                                Channel = (int)alarmData.dwChannel,
                                ChannelName = camName,
                                Message = "Motion Detected",
                                AlarmType = "Motion",
                                Timestamp = alarmTs
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[Alarm] Failed to parse: {ex.Message}");
                }
            }
        }

        public void CleanupSdk()
        {
            if (_isInitialized)
            {
                try { Wrappers.NativePlayerSdk.VA_Dec_Cleanup(); } catch { }
                DevSdkHelper.NET_SDK_Cleanup();
                _isInitialized = false;
            }
        }

        public int GetActiveSessionId(string ip)
        {
            if (string.IsNullOrEmpty(ip)) return -1;
            lock (_activeDevices)
            {
                foreach (var kvp in _activeDevices)
                {
                    if (kvp.Value.IpAddress == ip) return (int)kvp.Key;
                }
            }
            return -1;
        }

        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, object> _deviceLocks = new System.Collections.Concurrent.ConcurrentDictionary<string, object>();

        private static string DecryptPassword(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return "";
            try {
                var keyHex = "d2849bfe87bb764e8c0e813c164ddb1e8526d41958584df6aeb9cf75d7abb7f2";
                var key = Convert.FromHexString(keyHex);
                var fullBuf = Convert.FromBase64String(base64);
                if (fullBuf.Length < 28) return base64;
                var iv = fullBuf[..12];
                var tag = fullBuf[12..28];
                var cipherText = fullBuf[28..];
                var plainText = new byte[cipherText.Length];
                if (key.Length != 16 && key.Length != 24 && key.Length != 32) return base64;
                using var aes = new System.Security.Cryptography.AesGcm(key, 16);
                aes.Decrypt(iv, cipherText, tag, plainText);
                return System.Text.Encoding.UTF8.GetString(plainText);
            } catch (Exception ex) {
                Debug.WriteLine($"[Decrypt] FAILED! Ex: {ex.Message}");
                return base64;
            }
        }

        private static string GetLogPath(string fileName)
        {
            try
            {
                string logDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VmsPro", "Logs");
                System.IO.Directory.CreateDirectory(logDir);
                return System.IO.Path.Combine(logDir, fileName);
            }
            catch
            {
                return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            }
        }

        private bool OnLoginSuccess(DeviceInfo device, int handle, NET_SDK_DEVICEINFO devInfo, string logPath, ushort port)
        {
            device.SdkSessionId = handle;
            lock (_activeDevices)
            {
                _activeDevices[handle] = device;
            }
            device.ChannelCount = (int)(devInfo.localVideoInputNum + devInfo.netVideoInputNum);
            if (device.ChannelCount <= 0) device.ChannelCount = (int)devInfo.videoInputNum;
            if (device.ChannelCount <= 0) device.ChannelCount = 1;

            // AUTO-FETCH SERIAL NUMBER (Cloud ID)
            if (string.IsNullOrEmpty(device.CloudId) && devInfo.szSN != null)
            {
                try
                {
                    string sn = System.Text.Encoding.UTF8.GetString(devInfo.szSN).TrimEnd('\0').Trim();
                    if (!string.IsNullOrWhiteSpace(sn))
                    {
                        device.CloudId = sn;
                        try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] [Login] DISCOVERED CLOUD ID: {sn}\n"); } catch { }
                    }
                }
                catch { }
            }

            DevSdkHelper.NET_SDK_SetupAlarmChan(handle);
            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] [Login] SUCCESS. Handle: {handle}, Channels: {device.ChannelCount}, Port: {port}\n"); } catch {}
            
            // Enforce H.264 sub-streams on successful login
            EnforceSubStreamH264(handle, device.ChannelCount);

            return true;
        }

        public bool Login(DeviceInfo device)
        {
            if (device == null) return false;
            var deviceLock = _deviceLocks.GetOrAdd(device.Id, _ => new object());
            lock (deviceLock)
            {
                if (device.SdkSessionId > 0)
                {
                    // Already logged in by another thread
                    return true;
                }
                
                if (device.SdkSessionId == -100)
                {
                    // Already failed login previously, don't retry until reloaded
                    return false;
                }

                if (!_isInitialized) InitSdk();
                
                string logPath = GetLogPath("vms_login_debug.log");
                try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] [Login] START for {device.Name} at {device.IpAddress}\n"); } catch {}

                bool isNvr = device.Type?.ToLower() == "nvr" || device.Type?.ToLower() == "dvr" ||
                             device.Type?.ToLower().Contains("nvr") == true || device.Type?.ToLower().Contains("dvr") == true;
                bool isCamera = device.Type?.ToLower().Contains("camera") == true || device.Type?.ToLower().Contains("ipc") == true;

                // Log intention
                try { 
                    System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] [Login] Device Type: {device.Type}, IsNvr: {isNvr}, IsIpc: {isCamera}\n"); 
                } catch {}

                var devInfo = new NET_SDK_DEVICEINFO();
            
                List<ushort> portsToTry = new List<ushort> { (ushort)device.Port };
                if (!isNvr)
                {
                    // IP cameras — probe several ports since config data may be wrong (User specified: try 9008, fallback to 80)
                    if (!portsToTry.Contains(9008)) portsToTry.Add(9008);
                    if (!portsToTry.Contains(80))   portsToTry.Add(80);
                    if (!portsToTry.Contains(6036)) portsToTry.Add(6036);
                    if (!portsToTry.Contains(9000)) portsToTry.Add(9000);
                    if (!portsToTry.Contains(8000)) portsToTry.Add(8000);
                    if (!portsToTry.Contains(8080)) portsToTry.Add(8080);
                    if (!portsToTry.Contains(7001)) portsToTry.Add(7001);
                }
                else
                {
                    // NVR: only try configured port + 9000 as fallback
                    if (!portsToTry.Contains(6036)) portsToTry.Add(6036);
                    if (!portsToTry.Contains(9000)) portsToTry.Add(9000);
                }

                // 1. Try Direct TCP/IP Connections
                foreach (var port in portsToTry)
                {
                    if (port == 0) continue;
                    
                    // TCP pre-check: skip SDK call entirely if port not responding within 500ms
                    bool tcpReachable = false; 
                    bool hasValidIp = !string.IsNullOrEmpty(device.IpAddress) && !device.IpAddress.Contains("tvt.com") && !device.IpAddress.Contains("autonat");
                    
                    if (hasValidIp)
                    {
                        try
                        {
                            using var tcpClient = new System.Net.Sockets.TcpClient();
                            var connectTask = tcpClient.ConnectAsync(device.IpAddress, port);
                            tcpReachable = connectTask.Wait(500); // 500ms timeout to verify LAN reachability
                        }
                        catch (Exception ex) 
                        { 
                            tcpReachable = false; 
                            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] TCP:{port} check error: {ex.Message}\n"); } catch {}
                        }
                    }
                    
                    if (!tcpReachable)
                    {
                        try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] TCP:{port} NOT reachable — skipping direct TCP login.\n"); } catch {}
                        continue;
                    }
                    
                    try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] Trying direct TCP to {device.IpAddress}:{port}...\n"); } catch {}
                    
                    // Cleanup any stale handle if we're retrying or reloading
                    lock (_activeDevices)
                    {
                        var staleEntries = _activeDevices.Where(kvp => kvp.Value.Id == device.Id).ToList();
                        foreach (var entry in staleEntries)
                        {
                            DevSdkHelper.NET_SDK_Logout(entry.Key);
                            _activeDevices.Remove(entry.Key);
                            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] Cleaned up stale handle {entry.Key} for {device.Id} before retry.\n"); } catch {}
                        }
                    }

                    if (device.SdkSessionId > 0)
                    {
                        DevSdkHelper.NET_SDK_Logout(device.SdkSessionId);
                        device.SdkSessionId = -1;
                    }

                    int handle = -1;
                    try
                    {
                        var devInfoLocal = devInfo;
                        int handleResult = -1;
                        var sdkTask = System.Threading.Tasks.Task.Run(() =>
                        {
                            string decryptedPassword = DecryptPassword(device.Password);
                            handleResult = DevSdkHelper.NET_SDK_LoginEx(device.IpAddress, port, device.Username, decryptedPassword, ref devInfoLocal, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP, null!);
                        });
                        
                        bool completed = sdkTask.Wait(5000); // 5 second wait max for direct TCP login
                        if (!completed)
                        {
                            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] Direct TCP login HUNG on port {port}.\n"); } catch {}
                            continue;
                        }
                        handle = handleResult;
                        devInfo = devInfoLocal;
                    }
                    catch (Exception ex)
                    {
                        try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] Direct TCP login EXCEPTION on port {port}: {ex.Message}\n"); } catch {}
                        continue;
                    }

                    if (handle > 0)
                    {
                        return OnLoginSuccess(device, handle, devInfo, logPath, port);
                    }
                    else
                    {
                        uint err = DevSdkHelper.NET_SDK_GetLastError();
                        try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] FAILED on port {port}. Error: {err}\n"); } catch {}
                        
                        // Specific fallback for individual cameras if password error 8 happens
                        if (isCamera && err == 8)
                        {
                            device.SdkSessionId = -2; // Marker for "Reachable but No SDK Session"
                            string[] testPasswords = { "admin", "123456", "12345", "admin123", "" };
                            foreach(var tp in testPasswords)
                            {
                                if (tp == device.Password) continue;
                                try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] [Login] IP Auth fallback: trying {tp}...\n"); } catch {}
                                int altHandle = DevSdkHelper.NET_SDK_LoginEx(device.IpAddress, port, device.Username, tp, ref devInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP, null!);
                                if (altHandle > 0)
                                {
                                    device.Password = tp; // Fix it locally
                                    return OnLoginSuccess(device, altHandle, devInfo, logPath, port);
                                }
                            }
                        }
                    }
                }

                // 2. Try P2P Fallback if direct TCP logins failed or were skipped, and device has a CloudId (Serial Number)
                if (!string.IsNullOrEmpty(device.CloudId))
                {
                    string serial = device.CloudId.Trim().ToUpper();
                    int handle = -1;
                    
                    try
                    {
                        var devInfoLocal = devInfo;
                        int handleResult = -1;
                        var sdkTask = System.Threading.Tasks.Task.Run(() =>
                        {
                            string decryptedPassword = DecryptPassword(device.Password);
                            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] Trying NAT 2.0 P2P login for SN: {serial}...\n"); } catch {}
                            handleResult = DevSdkHelper.NET_SDK_LoginEx("d2020.autonat.com", 7968, device.Username, decryptedPassword, ref devInfoLocal, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20, serial);
                            
                            if (handleResult <= 0)
                            {
                                uint err20 = DevSdkHelper.NET_SDK_GetLastError();
                                try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] NAT 2.0 failed (Error: {err20}). Trying NAT 1.0 fallback...\n"); } catch {}
                                handleResult = DevSdkHelper.NET_SDK_LoginEx("d2.autonat.com", 20002, device.Username, decryptedPassword, ref devInfoLocal, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT, serial);
                            }
                        });
                        
                        bool completed = sdkTask.Wait(15000); // 15 second wait max for P2P connection handshake
                        if (completed)
                        {
                            handle = handleResult;
                            devInfo = devInfoLocal;
                        }
                        else
                        {
                            try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] P2P login HUNG (Timeout).\n"); } catch {}
                        }
                    }
                    catch (Exception ex)
                    {
                        try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Login] P2P login EXCEPTION: {ex.Message}\n"); } catch {}
                    }

                    if (handle > 0)
                    {
                        return OnLoginSuccess(device, handle, devInfo, logPath, 0);
                    }
                }

                if (isCamera)
                {
                    device.SdkSessionId = -3; // Universal fallback for cameras (ONVIF/RTSP)
                    try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] [Login] FINAL FALLBACK to RTSP/ONVIF for camera {device.Name}\n"); } catch {}
                    return true; 
                }
                return false;
            } // END lock (_loginLock)
        }

        public void Logout(DeviceInfo device)
        {
            if (device.SdkSessionId > 0)
            {
                int handle = device.SdkSessionId;
                device.SdkSessionId = -1;
                lock (_activeDevices)
                {
                    _activeDevices.Remove(handle);
                }
                System.Threading.Tasks.Task.Run(() =>
                {
                    try
                    {
                        DevSdkHelper.NET_SDK_Logout(handle);
                    }
                    catch { }
                });
            }
        }

        public List<ChannelInfo> GetChannels(DeviceInfo device)
        {
            var channels = new List<ChannelInfo>();
            if (device.SdkSessionId <= 0) return channels;

            try
            {
                int chCount = 0;
                int structSize = NET_SDK_CH_DEVICE_STATUS.GetSize();
                int maxChannels = 128;
                int buffSize = structSize * maxChannels;
                IntPtr buffer = System.Runtime.InteropServices.Marshal.AllocHGlobal(buffSize);
                try
                {
                    bool ok = DevSdkHelper.NET_SDK_GetDeviceCHStatus(device.SdkSessionId, buffer, buffSize, ref chCount);
                    Debug.WriteLine($"[GetChannels] Result: {ok}, Count: {chCount}");

                    if (ok && chCount > 0)
                    {
                        for (int i = 0; i < chCount; i++)
                        {
                            IntPtr entryPtr = IntPtr.Add(buffer, i * structSize);
                            var statusStruct = System.Runtime.InteropServices.Marshal.PtrToStructure<NET_SDK_CH_DEVICE_STATUS>(entryPtr);
                            
                            string finalName = $"Channel {statusStruct.channel + 1}";
                            if (GetChannelName(device.SdkSessionId, statusStruct.channel, out string cfgName))
                            {
                                finalName = cfgName;
                            }
                            else
                            {
                                string chanName = statusStruct.GetName();
                                if (!string.IsNullOrEmpty(chanName)) finalName = chanName;
                            }

                            // NVR FILTER: Only include channels that are actually configured.
                            // We hide generic "Channel X" slots unless they are explicitly configured IP cameras.
                            // Since we don't have a reliable IPC map in the local probe yet, 
                            // we'll rely on the combination of Online status AND non-generic names for NVRs.
                            
                            bool isOnline = statusStruct.status == 1;
                            bool isGenericName = finalName.StartsWith("Channel", StringComparison.OrdinalIgnoreCase) || 
                                                 finalName.StartsWith("CH", StringComparison.OrdinalIgnoreCase);

                            bool isNvr = device.Type?.ToLower().Contains("nvr") == true || device.Type?.ToLower().Contains("dvr") == true || device.ChannelCount > 1;

                            if (isNvr && isGenericName && !isOnline)
                            {
                                continue; 
                            }
                            
                            // For NVRs, we also want to hide the "default 32 channels" that are often reported as online 
                            // but are actually empty slots. 
                            if (isNvr && isGenericName && statusStruct.channel >= 8)
                            {
                                // If it's a generic name and channel index is high, it's likely an empty slot 
                                // even if the NVR firmware reports it as "active".
                                continue; 
                            }

                            channels.Add(new ChannelInfo
                            {
                                Id = $"{device.Id}_CH{statusStruct.channel}",
                                DeviceId = device.Id,
                                ChannelIndex = statusStruct.channel,
                                Name = finalName,
                                IsOnline = isOnline
                            });
                        }
                        return channels;
                    }
                }
                finally
                {
                    System.Runtime.InteropServices.Marshal.FreeHGlobal(buffer);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[GetChannels] Error: {ex.Message}");
            }

            // Fallback: If SDK probe fails, we only show a minimal set (e.g. 1st channel) 
            // instead of generating a full 32-slot "default channel list".
            if (device.ChannelCount > 0)
            {
                channels.Add(new ChannelInfo
                {
                    Id = $"{device.Id}_CH0",
                    DeviceId = device.Id,
                    ChannelIndex = 0,
                    Name = "Loading camera..."
                });
            }
            return channels;
        }

        public async System.Threading.Tasks.Task<StorageInfo> GetStorageInfoAsync(DeviceInfo device)
        {
            if (device == null) return new StorageInfo { Status = "Offline" };
            
            // If session is lost, we can't get live storage
            if (device.SdkSessionId <= 0)
            {
                Debug.WriteLine($"[Storage] Cannot fetch storage for {device.Name}: No active SDK session.");
                return new StorageInfo { Status = "Offline", TotalCapacityBytes = 0 };
            }

            return await System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    Debug.WriteLine($"[Storage] Fetching live telemetry for {device.Name} (SID: {device.SdkSessionId})...");
                    
                    // Use handle-based FindDisk approach
                    long diskHandle = DevSdkHelper.NET_SDK_FindDisk((int)device.SdkSessionId);
                    
                    if (diskHandle > 0)
                    {
                        long totalBytes = 0;
                        long freeBytes = 0;
                        int count = 0;
                                try
                        {
                            var diskInfo = new NET_SDK_DISK_INFO();
                            int structSize = System.Runtime.InteropServices.Marshal.SizeOf(diskInfo);
                            IntPtr ptr = System.Runtime.InteropServices.Marshal.AllocHGlobal(structSize);

                            bool hasError = false;
                            bool hasUnformatted = false;

                            // Initial fill to avoid garbage if first call fails
                            System.Runtime.InteropServices.Marshal.StructureToPtr(diskInfo, ptr, false);

                            while (DevSdkHelper.NET_SDK_GetNextDiskInfo(diskHandle, ptr))
                            {
                                diskInfo = System.Runtime.InteropServices.Marshal.PtrToStructure<NET_SDK_DISK_INFO>(ptr);
                                
                                // Validation: Ignore bogus small disks or uninitialized structures
                                if (diskInfo.diskTotalSpace > 0)
                                {
                                    count++;
                                    // SDK returns space in MB
                                    totalBytes += (long)diskInfo.diskTotalSpace * 1024 * 1024;
                                    freeBytes += (long)diskInfo.diskFreeSpace * 1024 * 1024;
                                    
                                    // Status check: 0=Normal, 1=No Format, 2=Formatting, 3=Exception
                                    if (diskInfo.diskStatus == 3) hasError = true;
                                    if (diskInfo.diskStatus == 1) hasUnformatted = true;

                                    Debug.WriteLine($"[Storage] Disk {diskInfo.diskIndex}: {diskInfo.diskTotalSpace} MB (Status Code: {diskInfo.diskStatus})");
                                }
                            }
                            
                            System.Runtime.InteropServices.Marshal.FreeHGlobal(ptr);

                            if (count > 0)
                            {
                                string finalStatus = "Normal";
                                if (hasError) finalStatus = "Disk Error";
                                else if (hasUnformatted) finalStatus = "Needs Format";

                                Debug.WriteLine($"[Storage] Success: {count} disks found. Aggregate Status: {finalStatus}. Total: {totalBytes / (1024.0*1024*1024):F1} GB");
                                return new StorageInfo
                                {
                                    TotalCapacityBytes = totalBytes,
                                    FreeSpaceBytes = freeBytes,
                                    DiskCount = count,
                                    Status = finalStatus
                                };
                            }
                            else
                            {
                                Debug.WriteLine($"[Storage] FindDisk returned handle but no valid disks found for {device.Name}.");
                            }
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"[Storage] Iteration Error: {ex.Message}");
                        }
                        finally
                        {
                            DevSdkHelper.NET_SDK_FindDiskClose(diskHandle);
                        }
                    }
                    else
                    {
                        uint err = DevSdkHelper.NET_SDK_GetLastError();
                        Debug.WriteLine($"[Storage] FindDisk FAILED for {device.Name}. SDK Error: {err}");
                        
                        // Error 1: Password/Auth issue? Session might be dead.
                        if (err == 1 || err == 7) // Common SDK session error codes
                        {
                            return new StorageInfo { Status = "SessionExpired", TotalCapacityBytes = 0 };
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[Storage] Global Storage Exception: {ex.Message}");
                }
                
                return new StorageInfo { Status = "Unknown", TotalCapacityBytes = 0 };
            });
        }

        private bool GetChannelName(int userId, int channelIndex, out string name)
        {
            name = "";
            try
            {
                // Config Type 0x0301 = DD_CONFIG_ITEM_CHNN_CONFIG
                int size = System.Runtime.InteropServices.Marshal.SizeOf(typeof(DD_CHANNEL_CONFIG));
                IntPtr pBuf = System.Runtime.InteropServices.Marshal.AllocHGlobal(size);
                int returned = 0;

                bool ok = DevSdkHelper.NET_SDK_GetDVRConfig(userId, 0x0301, channelIndex, pBuf, size, ref returned, false);
                if (ok)
                {
                    var cfg = System.Runtime.InteropServices.Marshal.PtrToStructure<DD_CHANNEL_CONFIG>(pBuf);
                    name = System.Text.Encoding.Default.GetString(cfg.name).TrimEnd('\0');
                    System.Runtime.InteropServices.Marshal.FreeHGlobal(pBuf);
                    return !string.IsNullOrWhiteSpace(name);
                }
                System.Runtime.InteropServices.Marshal.FreeHGlobal(pBuf);
            }
            catch { }
            return false;
        }

        private void EnforceSubStreamH264(int userId, int channelCount)
        {
            if (channelCount <= 0) return;
            string logPath = GetLogPath("vms_login_debug.log");
            try
            {
                // Try DD_CONFIG_ITEM_ENCODE_NETWORK_EX (0x0407)
                int itemSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(DD_ENCODE_CONFIG_EX));
                int totalSize = itemSize * channelCount;
                IntPtr pBuf = System.Runtime.InteropServices.Marshal.AllocHGlobal(totalSize);
                try
                {
                    int returned = 0;
                    // Command 0x0407 = DD_CONFIG_ITEM_ENCODE_NETWORK_EX
                    bool getOk = DevSdkHelper.NET_SDK_GetDVRConfig(userId, 0x0407, -1, pBuf, totalSize, ref returned, false);
                    if (getOk)
                    {
                        bool modified = false;
                        for (int i = 0; i < channelCount; i++)
                        {
                            IntPtr ptr = IntPtr.Add(pBuf, i * itemSize);
                            var cfg = System.Runtime.InteropServices.Marshal.PtrToStructure<DD_ENCODE_CONFIG_EX>(ptr);
                            if (cfg.encodeFormat != 0) // If H.265 (1) or other format, force to H.264 (0)
                            {
                                cfg.encodeFormat = 0; 
                                System.Runtime.InteropServices.Marshal.StructureToPtr(cfg, ptr, false);
                                modified = true;
                            }
                        }

                        if (modified)
                        {
                            bool setOk = DevSdkHelper.NET_SDK_SetDVRConfig(userId, 0x0407, -1, pBuf, totalSize);
                            System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Config] EnforceSubStreamH264 via NETWORK_EX: modified={modified}, setOk={setOk}\n");
                        }
                        else
                        {
                            System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Config] EnforceSubStreamH264 via NETWORK_EX: already H.264, no change needed.\n");
                        }
                        return;
                    }
                }
                catch (Exception ex)
                {
                    System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Config] EnforceSubStreamH264 via NETWORK_EX exception: {ex.Message}\n");
                }
                finally
                {
                    System.Runtime.InteropServices.Marshal.FreeHGlobal(pBuf);
                }

                // Fallback: Try NET_SDK_GetDVRConfig_SubStreamEncodeInfo_Ex
                try
                {
                    int fbItemSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(DD_ENCODE_CONFIG_EX));
                    int fbTotalSize = fbItemSize * channelCount;
                    IntPtr fbBuf = System.Runtime.InteropServices.Marshal.AllocHGlobal(fbTotalSize);
                    int returned = 0;
                    bool getOk = DevSdkHelper.NET_SDK_GetDVRConfig_SubStreamEncodeInfo_Ex(userId, -1, fbBuf, (uint)fbTotalSize, ref returned, false);
                    if (getOk)
                    {
                        bool modified = false;
                        for (int i = 0; i < channelCount; i++)
                        {
                            IntPtr ptr = IntPtr.Add(fbBuf, i * fbItemSize);
                            var cfg = System.Runtime.InteropServices.Marshal.PtrToStructure<DD_ENCODE_CONFIG_EX>(ptr);
                            if (cfg.encodeFormat != 0)
                            {
                                cfg.encodeFormat = 0;
                                System.Runtime.InteropServices.Marshal.StructureToPtr(cfg, ptr, false);
                                modified = true;
                            }
                        }

                        if (modified)
                        {
                            bool setOk = DevSdkHelper.NET_SDK_SetDVRConfig_SubStreamEncodeInfo(userId, -1, fbBuf, (uint)fbTotalSize);
                            System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Config] EnforceSubStreamH264 via SubStreamEncodeInfo_Ex: modified={modified}, setOk={setOk}\n");
                        }
                        else
                        {
                            System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Config] EnforceSubStreamH264 via SubStreamEncodeInfo_Ex: already H.264, no change needed.\n");
                        }
                        System.Runtime.InteropServices.Marshal.FreeHGlobal(fbBuf);
                        return;
                    }
                    System.Runtime.InteropServices.Marshal.FreeHGlobal(fbBuf);
                }
                catch (Exception ex)
                {
                    System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Config] EnforceSubStreamH264 fallback exception: {ex.Message}\n");
                }
            }
            catch (Exception ex)
            {
                try { System.IO.File.AppendAllText(logPath, $"[{DateTime.Now:HH.mm.ss}] [Config] EnforceSubStreamH264 general error: {ex.Message}\n"); } catch {}
            }
        }
    }
}
