# COLOR ON PC VMS — SOURCE CODE & ARCHITECTURAL SECURITY AUDIT REPORT
**Target Platform:** Windows 10 / Windows 11 (x64)  
**Evaluation Standard:** STQC Software Quality Certification Scheme (SQCS) / ISO/IEC 25010 / CERT-In Desktop Guidelines  
**Auditor:** Senior STQC Compliance & Windows Application Security Team  
**Date:** November 3, 2026  
**Status:** COMPLETE AUDIT WITH EVIDENCE  

---

## 1. Executive Summary

This comprehensive source code and architectural security audit evaluates the **COLOR ON Video Management System (VMS)**, a native Windows x64 desktop surveillance application. The system integrates the TVT Windows Network SDK (`DVR_NET_SDK.dll`, `NetSdk.dll`, `TvPlayerSDK.dll`), FFmpeg (`FFmpeg.AutoGen 8.0.0`), Direct3D 11 (`Vortice.Direct3D11`), and NAudio (2.2.1) on top of Microsoft .NET 9.0 and WPF.

The audit identified key architectural strengths as well as critical security, cryptographic, credential-handling, and interoperability risks that must be resolved prior to formal STQC laboratory evaluation in India.

---

## 2. Solution Structure & Architecture Analysis

### 2.1 Workspace Inventory
The repository is structured across five major functional units:
1. **`VmsDesktopSolution/Vms.Desktop`**: WPF client application (`net9.0-windows`, PlatformTarget `x64`, WPF + Windows Forms interop via `WindowsFormsHost`).
2. **`VmsDesktopSolution/Vms.Core`**: Core domain logic, media decoding contracts, packet queues, and interface definitions (`net9.0`, `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`).
3. **`VmsDesktopSolution/Vms.SdkAdapter`**: Proprietary TVT SDK wrapper, ONVIF discovery, RTSP streaming, PTZ fast-path dispatcher, and native playback services (`net9.0`, x64).
4. **`TvtBridge` (`VmsBridge.exe`)**: Self-hosted ASP.NET Core microservice running on `http://localhost:5001`, managing local MongoDB/JSON persistence, device inventory, user credentials, and background alarms.
5. **`VmsWanGateway`**: ASP.NET Core (.NET 8.0) cloud relay service for remote streaming via WebSockets and SignalR.
6. **`VMS.Installer`**: WiX Toolset v4 installer packaging `Vms.Desktop.exe`, `VmsBridge.exe`, and vendor DLLs into an MSI package.

### 2.2 Execution Path & Service Boundaries
- **Local Surveillance Flow:** The user launches `Vms.Desktop.exe`. `App.OnStartup()` invokes `ApiService.EnsureBridgeRunning()`, launching `VmsBridge.exe` as a child process. The WPF frontend communicates via HTTP REST and SignalR with `localhost:5001` for device metadata, while video streaming handles are managed directly in-process via `Vms.SdkAdapter` binding directly to native TVT C++ DLLs.
- **Remote Surveillance Flow:** When connecting to a remote gateway (`SetRemoteMode`), API calls route via JWT Bearer authentication to an AWS ALB endpoint (`http://vms-alb-106034903.ap-south-1.elb.amazonaws.com/wan/`).

---

## 3. Detailed 25-Point Source Code Audit

| # | Inspection Area | Observed Implementation | Security & Compliance Findings | Severity |
|---|---|---|---|---|
| **1** | **Solution Structure** | Clean modularity separating `Desktop`, `Core`, and `SdkAdapter`. | `VmsWanGateway` targets .NET 8.0 while Desktop and Bridge target .NET 9.0; unified runtime target recommended. | Low |
| **2** | **C# Source Code** | Modern C# 13 features used with CommunityToolkit.Mvvm. | In `WanLiveStreamer.cs` (lines 420, 438) and `SuperVmsMainViewModel.cs` (lines 220, 223), nullability warnings (CS8604, CS8601) exist. | Low |
| **3** | **WPF XAML Files** | Custom styles, themes, and templates in `Resources/`. | Video tiles use `WindowsFormsHost` wrapping WinForms `Panel` + `PictureBox` to acquire HWNDs for TVT player. Airspace limitations prevent WPF controls from overlaying video without popouts. | Medium |
| **4** | **.NET Runtime & Dependencies** | Target `net9.0-windows`, `x64` architecture. | Dependency on self-contained .NET 9.0 requires verification of patched runtime version (9.0.22+). | Low |
| **5** | **TVT SDK Integration** | Direct P/Invoke to `DVR_NET_SDK.dll`. Initialized in `TvtDeviceService.InitSdk()`. | **STQC RED FLAG:** `DevSdkHelper.NET_SDK_SetNat2Addr("d2020.autonat.com", 7968)` is hardcoded. Default routing to Shenzhen-based TVT P2P relay violates Indian government public procurement criteria. | **CRITICAL** |
| **6** | **Native DLL Loading** | P/Invoke uses unqualified library names (`DVR_NET_SDK.dll`). | No `SetDefaultDllDirectories` or signature verification on vendor DLLs. Risk of DLL Preloading / Hijacking if installed in non-protected path. | **HIGH** |
| **7** | **P/Invoke Declarations** | 6,280+ lines in `DevSdkHelper.cs`. | Pinned delegates (`GCHandle.Alloc`) properly prevent GC collection for `TALK_DATA_CALLBACK`. | Good |
| **8** | **Streaming Callbacks** | `LIVE_DATA_CALLBACK` and `TALK_DATA_CALLBACK` registered. | Exception handling inside native callback handlers (`GlobalAlarmHandler`) uses `try-catch` blocks to prevent CLR unhandled exceptions. | Good |
| **9** | **Video Decoding** | `VideoDecoder.cs` wraps FFmpeg AutoGen (`avcodec_send_packet`, `avcodec_receive_frame`). | Unsafe pointer usage properly cleans contexts in `Dispose()` (`avcodec_free_context`, `av_frame_free`). | Good |
| **10** | **DirectX Rendering** | Direct3D 11 swapchain via `Vortice.Direct3D11` in `D3D11HostControl.cs`. | GPU device reset handling implemented; fallback to WinForms HWND blitting active. | Good |
| **11** | **Audio Capture & Playback** | NAudio 2.2.1 used for WASAPI capture, G.711 A-law encoding, WaveOutEvent playback. | Buffer overflow discard enabled (`DiscardOnBufferOverflow = true`); memory leak during extended two-way talk mitigated. | Good |
| **12** | **Device Communication** | Proprietary TVT port 8000/6036 and ONVIF/RTSP. | Multi-port probing logic (8000 -> 6036 -> 9000) handles non-standard DVR/NVR network configurations. | Good |
| **13** | **Login Logic** | `LoginViewModel.cs` & `MongoUserManager.cs`. | **VULNERABILITY:** `LoginViewModel.cs` lines 16-17 hardcodes default credentials: `_username = "admin"`, `_password = "admin123"`. Dead `MockAuthenticationService` accepts hardcoded bypass. | **HIGH** |
| **14** | **Credential Storage** | `devices.json` & MongoDB Atlas. | **CRITICAL VULNERABILITY:** Camera and NVR passwords stored in plain text (`SavedDevice.Password`). Returned in plaintext via `GET /api/device/list`. Must use Windows DPAPI (`ProtectedData`). | **CRITICAL** |
| **15** | **Database & Storage** | MongoDB Driver 3.7.0 with local JSON fallback. | Local fallback file `local_users.json` uses BCrypt (`$2a$`), but allows plain-text password fallback if prefix is missing (`MongoUserManager.cs` line 430). | **HIGH** |
| **16** | **Application Settings** | `SettingsService.cs` stores to `%LOCALAPPDATA%\VmsEnterprise\user_settings.json`. | Plain-text JSON configuration; `LastServer` forcibly defaulted to AWS ALB HTTP URL. | Medium |
| **17** | **Network Communication** | `ApiService.cs` talks to bridge & remote gateway. | **CRITICAL VULNERABILITY:** Hardcoded remote URLs use unencrypted HTTP (`http://vms-alb-106034903...`). All WAN credentials and tokens transmitted in the clear. | **CRITICAL** |
| **18** | **Error Handling** | `AppDomain.CurrentDomain.UnhandledException` & `DispatcherUnhandledException`. | Global handlers log to `%LOCALAPPDATA%\ColorOnVms\Logs\startup.log` and display user-facing dialogs; prevents silent desktop termination. | Good |
| **19** | **Exception Handling** | P/Invoke calls protected with structured exception handling. | Native SEH crashes (Access Violations in native C++ DLLs) are caught where possible, though corrupted SDK states require process restart. | Medium |
| **20** | **Multithreading** | `SdkSerializerThread` (dedicated MTA thread) and per-device `SemaphoreSlim(2, 2)`. | Excellent architectural solution preventing DirectShow MTA/STA deadlock and TVT SDK Error 98 channel congestion. | Excellent |
| **21** | **Memory Management** | Buffer pooling in `BufferedWaveProvider`; `GCHandle` pinning in playback. | Pinned handles in `PlaybackStreamService` are released during stream termination (`UnpinHandles`). | Good |
| **22** | **Resource Disposal** | `IDisposable` implemented on `VideoDecoder`, `ApiService`, `WanLiveStreamer`. | `OnExit` hook in `App.xaml.cs` explicitly calls `DeviceService.CleanupSdk()`. | Good |
| **23** | **Logging Practices** | Ad-hoc text logging to `startup.log`, `vms_debug.log`, `bridge_debug.log`. | Passwords and tokens could inadvertently be dumped during verbose HTTP logging; sanitization filter required. | Medium |
| **24** | **Application Installer** | WiX Toolset v4 packaging into single MSI. | `KillVmsDesktop` and `KillVmsBridge` custom actions cleanly terminate running processes before upgrade. | Good |
| **25** | **Update Mechanism** | No automated background updater. | Application updates must be pushed via MSI packages; absence of insecure auto-updater eliminates RCE vectors. | Good |

---

## 4. Key Architectural Risks & Remediation Plan

```
+-----------------------------------------------------------------------------------+
|                           CRITICAL VULNERABILITY SUMMARY                          |
+-----------------------------------------------------------------------------------+
| 1. Cleartext NVR/Camera Passwords in devices.json and GET /api/device/list       |
| 2. Unencrypted HTTP Transport for WAN Gateway (AWS ALB over port 80)              |
| 3. Foreign P2P Cloud Server Hardcoded (d2020.autonat.com)                        |
| 4. Hardcoded Default Credentials in LoginViewModel ("admin" / "admin123")         |
| 5. Known CVE Vulnerabilities in SixLabors.ImageSharp 3.1.10                      |
+-----------------------------------------------------------------------------------+
```

### Remediation Actions:
1. **Device Credential Encryption:** Replace plain text device password storage with Windows Data Protection API (DPAPI - `ProtectedData.Protect(bytes, entropy, DataProtectionScope.CurrentUser)`).
2. **Enforce HTTPS / WSS:** Enforce TLS 1.3/1.2 on all remote gateway endpoints; reject plaintext `http://` in production builds.
3. **Sovereign P2P Server Configuration:** Make the NAT2 server configurable in `SettingsView`, defaulting to internal or Indian self-hosted infrastructure rather than `autonat.com`.
4. **Remove Hardcoded Credentials:** Clear default credentials from `LoginViewModel.cs` and enforce a first-run administrator password setup.
5. **Update Vulnerable Packages:** Upgrade `SixLabors.ImageSharp` to the latest secure release (v3.1.11+) or migrate transcoding logic.

