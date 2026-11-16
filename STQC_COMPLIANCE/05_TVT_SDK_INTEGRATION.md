# TVT SDK Integration Design & Security Review
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-TVT-CO-VMS-05  
**Version:** 1.0  
**Target Platform:** Windows 10 / Windows 11 (x64)  
**Native Engine Libraries:** `DVR_NET_SDK.dll`, `NetClientSDK.dll`, `libmp4v2.dll`  

---

### 1. TVT Native SDK Architecture

The CCTV hardware engine relies on the official TVT Windows x64 native SDK. The native libraries interface with hardware decoding units and proprietary TVT protocols.

| Native Library | Platform Architecture | Role | Memory Model |
|---|---|---|---|
| `DVR_NET_SDK.dll` | Windows x64 (Unmanaged C++) | Core device connection, streaming, PTZ, search | Native Heap (C++ `malloc`/`new`) |
| `NetClientSDK.dll` | Windows x64 (Unmanaged C++) | Network socket layer & session protocol handling | Native Heap / Asynchronous sockets |
| `libmp4v2.dll` | Windows x64 (Unmanaged C++) | MP4 container multiplexing and video export | File I/O streaming |

---

### 2. Managed-to-Native Interoperability (P/Invoke)

The integration between .NET 9.0 and the TVT C++ dynamic link libraries is brokered via `DevSdkHelper.cs` using platform invocation (`[DllImport]`).

#### 2.1 Critical P/Invoke Signatures
```csharp
[DllImport("DVR_NET_SDK.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern bool NET_SDK_Init();

[DllImport("DVR_NET_SDK.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern bool NET_SDK_Cleanup();

[DllImport("DVR_NET_SDK.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern int NET_SDK_Login(
    string sDVRIP, 
    ushort wDVRPort, 
    string sUserName, 
    string sPassword, 
    ref NET_SDK_DEVICEINFO lpDeviceInfo);

[DllImport("DVR_NET_SDK.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern bool NET_SDK_Logout(int lUserID);

[DllImport("DVR_NET_SDK.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern int NET_SDK_LivePlay(
    int lUserID, 
    ref NET_SDK_CLIENTINFO lpClientInfo, 
    fRealDataCallBack cbRealData, 
    IntPtr pUser);

[DllImport("DVR_NET_SDK.dll", CallingConvention = CallingConvention.Cdecl)]
public static extern bool NET_SDK_StopLivePlay(int lRealHandle);
```

#### 2.2 Calling Convention Safety
- **Standard Convention:** Every exported TVT SDK entry point utilizes `CallingConvention.Cdecl`. Ensuring explicit declaration of `CallingConvention.Cdecl` prevents stack imbalance errors that would otherwise corrupt the CPU stack pointer (`RSP`) on 64-bit systems.
- **String Marshaling:** Strings are passed as null-terminated ANSI/UTF-8 byte sequences conforming to C++ `const char*` requirements.

---

### 3. Thread Safety & The `SdkSerializerThread`

#### 3.1 Concurrency Constraints in Native SDKs
Proprietary CCTV SDKs are frequently not fully thread-safe. Multiple simultaneous calls to `NET_SDK_Login` or `NET_SDK_FindFile` across different .NET threadpool threads can trigger race conditions inside unmanaged socket structures.

#### 3.2 Thread Serialization Pattern
To eliminate race conditions and prevent native memory corruption:
- `Vms.SdkAdapter` implements `SdkSerializerThread`: a dedicated long-running background thread running a blocking task queue (`BlockingCollection<Action>`).
- Any non-streaming control operation (e.g., Device Login, Channel Query, PTZ command, Timeline Index Query) is marshaled through this serializer thread.
- Streaming callbacks (`fRealDataCallBack`) execute asynchronously on high-priority native worker threads created by `DVR_NET_SDK.dll` and communicate with WPF via lock-free ring buffers.

---

### 4. Memory Management & Delegate Pinning

#### 4.1 Garbage Collection Hazard: Premature Delegate Collection
In .NET / C# interop, passing a managed callback delegate to native C++ code without pinning it can result in a fatal `ExecutionEngineException` or `AccessViolationException` if the .NET Garbage Collector collects the delegate while the native SDK is still actively invoking it.

#### 4.2 Remediation & Protection
In `TvtBridge` and `TvtDeviceService`:
- Every streaming callback delegate (`fRealDataCallBack`, `fDisConnectCallBack`) is stored in a static or instance-level rooted reference dictionary (`ConcurrentDictionary<int, Delegate>`).
- The delegate is kept alive until `NET_SDK_StopLivePlay` has successfully returned and confirmation of socket closure is received.

```csharp
// Delegate retention pattern preventing GC collection
private readonly ConcurrentDictionary<int, fRealDataCallBack> _activeCallbacks = new();

public int StartStream(int userId, int channel, fRealDataCallBack callback)
{
    // 1. Root the delegate
    _activeCallbacks[channel] = callback;
    
    // 2. Invoke native SDK
    int handle = DevSdkHelper.NET_SDK_LivePlay(userId, ref clientInfo, callback, IntPtr.Zero);
    return handle;
}

public void StopStream(int handle, int channel)
{
    DevSdkHelper.NET_SDK_StopLivePlay(handle);
    // Remove rooted delegate only AFTER native teardown
    _activeCallbacks.TryRemove(channel, out _);
}
```

---

### 5. Native Error Trapping and Crash Prevention

1. **Structured Exception Handling (SEH):** The bridge process encapsulates native calls in managed `try-catch` blocks and registers `AppDomain.CurrentDomain.UnhandledException`.
2. **Return Code Auditing:** Every negative return handle (`lRealHandle < 0` or `lUserID < 0`) triggers `NET_SDK_GetLastError()` to decode specific failure reasons (Invalid Password, Device Unreachable, Max Connections Exceeded) without propagating unhandled errors.
3. **Vendor Dependency Demarcation:** The native DLL binaries (`DVR_NET_SDK.dll`) are third-party closed-source components provided by TVT. The application never alters vendor binaries. Any protocol-level bug inside `DVR_NET_SDK.dll` must be reported to the hardware vendor for updated signed DLL delivery.

