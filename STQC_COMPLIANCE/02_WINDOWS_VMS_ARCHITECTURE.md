# Windows VMS Architecture Document
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-ARCH-CO-VMS-02  
**Version:** 1.0  
**Target Platform:** Windows 10 / Windows 11 (x64)  
**Engineering Baseline:** .NET 9.0 Desktop Runtime / WPF / C# 13 / C++ Native Interop  

---

### 1. Architectural Overview

The COLOR ON PC VMS is structured as a modular, decoupled desktop client application with a local microservice bridge to ensure native SDK stability and process isolation.

```
+=============================================================================+
|                           WINDOWS 10 / 11 WORKSTATION                       |
|                                                                             |
|  +-----------------------------------------------------------------------+  |
|  |                 PRESENTATION TIER (Vms.Desktop.exe)                   |  |
|  |                                                                       |  |
|  |   [MainWindow.xaml]          [LiveViewControl.xaml]  [PlaybackView]   |  |
|  |   [DeviceManagementView]     [SettingsView]          [UserAdmin]      |  |
|  |                                                                       |  |
|  |                      MVVM ViewModel Layer                             |  |
|  |       (LiveViewModel, PlaybackViewModel, DeviceTreeViewModel)         |  |
|  |                                                                       |  |
|  |                  Hardware Accelerated Rendering Engine                |  |
|  |          Direct3D 11 (Vortice / D3DImage / Shared DirectX Texture)    |  |
|  |                             |                                         |  |
|  |                             v                                         |  |
|  |                   Audio Playback (NAudio / WASAPI)                    |  |
|  +-----------------------------------------------------------------------+  |
|                                    |                                         |
|      (Internal Localhost IPC via HTTP / WebSocket - Port 5001)               |
|                                    v                                         |
|  +-----------------------------------------------------------------------+  |
|  |                  SDK BRIDGE TIER (TvtBridge.exe)                      |  |
|  |                                                                       |  |
|  |   [DeviceController]   [StreamController]   [PlaybackController]      |  |
|  |                                                                       |  |
|  |                          DeviceManager Engine                         |  |
|  |      - Channel State Cache   - Device Config JSON Cache               |  |
|  |      - Stream Session Pools  - SdkSerializerThread Event Queue        |  |
|  +-----------------------------------------------------------------------+  |
|                                    |                                         |
|                   (Managed to Native P/Invoke Interop)                      |
|                                    v                                         |
|  +-----------------------------------------------------------------------+  |
|  |                    NATIVE CCTV ENGINE LIBRARIES                       |  |
|  |                                                                       |  |
|  |   - DVR_NET_SDK.dll  (TVT Hardware SDK Engine)                        |  |
|  |   - NetClientSDK.dll (Client Networking Library)                     |  |
|  |   - libmp4v2.dll     (Video Container Exporter)                       |  |
|  |   - FFmpeg DLLs      (libavcodec, libavformat, libswscale x64)       |  |
|  +-----------------------------------------------------------------------+  |
+====================================|========================================+
                                     |
               (IP Network: TCP 8000 / 6036 / 554 / HTTPS / P2P)
                                     v
                       [ CCTV NVR / DVR / IP Cameras ]
```

---

### 2. Subsystem Decomposition

#### 2.1 Presentation Tier (`Vms.Desktop`)
- **Technology:** WPF, XAML, .NET 9.0-windows, x64.
- **Architectural Pattern:** Model-View-ViewModel (MVVM) utilizing `CommunityToolkit.Mvvm`.
- **View Layer:** Provides responsive layouts including 1x1, 2x2, 3x3, 4x4, 5x5, and 32-tile camera displays. Includes custom WPF visual styles, PTZ steering controls, snapshot utilities, and timeline controls.
- **Hardware Rendering Subsystem:**
  - Interfaces with DirectX 11 via Direct3D shared handles and WPF `D3DImage`.
  - Supports fallback rendering via FFmpeg frame decoders writing directly to `WriteableBitmap` back-buffers.
- **Audio Subsystem:** Utilizes `NAudio` with WASAPI rendering for crystal-clear audio output and low-latency microphone audio capture for two-way audio talk.

#### 2.2 Core Domain Tier (`Vms.Core`)
- **Technology:** .NET 9.0 Class Library (OS-agnostic business logic).
- **Domain Models:**
  - `DeviceInfo`: Identifiers, IP addresses, port definitions, encrypted credential references, channel counts, and connection health status.
  - `ChannelInfo`: Channel indexing (0-based), online/offline status, stream type selectors (Main/Sub), and camera name annotations.
  - `RecordFile`: Playback segments with timestamps, file sizes, and record types (Continuous, Motion, Schedule, Manual).
  - `AlarmInfo`: Motion detection, sensor trigger, and system alert representations.

#### 2.3 SDK Adapter Tier (`Vms.SdkAdapter`)
- **Technology:** .NET 9.0 Class Library encapsulating unmanaged P/Invoke wrappers.
- **Components:**
  - `DevSdkHelper`: Direct P/Invoke declarations for `DVR_NET_SDK.dll` functions (`NET_SDK_Init`, `NET_SDK_Login`, `NET_SDK_LivePlay`, `NET_SDK_FindFile`, etc.).
  - `SdkSerializerThread`: Thread-affinity marshaler ensuring that vendor SDK calls requiring single-threaded apartment (STA) or thread-consistent execution are serialized safely.
  - `OnvifService`: SOAP/XML protocol client for discovering and controlling third-party ONVIF Profile S cameras.
  - `RtspClientService`: Direct RTSP/RTP streaming receiver over TCP/UDP.

#### 2.4 Local Bridge Microservice (`TvtBridge`)
- **Technology:** ASP.NET Core 9.0 Kestrel service listening strictly on loopback `http://127.0.0.1:5001`.
- **Purpose:** Process isolation. If the unmanaged vendor SDK DLL encounters an unhandled C++ access violation or memory corruption during high-throughput multi-channel decoding, the crash boundary is contained within `TvtBridge.exe`, allowing `Vms.Desktop.exe` to detect the crash and restart the bridge gracefully without losing operator context.
- **Security Boundary:** Bound to `127.0.0.1` only. Rejects non-loopback network interfaces.

#### 2.5 Cloud & Gateway Services (`VmsWanGateway`)
- **Technology:** ASP.NET Core 8.0 AWS-hosted relay service.
- **Purpose:** P2P signal brokerage, remote device event distribution, and WAN relay traversal for mobile and remote client interconnects.

#### 2.6 Installer Package (`VMS.Installer`)
- **Technology:** WiX Toolset v4 / MSI packaging.
- **Distribution:** Self-contained Windows Installer delivering x64 binaries, .NET 9 Desktop Runtime prerequisites, Visual C++ 2015-2022 Redistributable, and native TVT SDK DLLs with digital code signing.

---

### 3. Data Flow Architecture

#### 3.1 Live Stream Acquisition & Display
1. The user selects a camera from the Device Tree and drags it to a tile.
2. `LiveViewModel` dispatches a command to `ApiService` / `TvtBridge`.
3. `TvtBridge` executes `NET_SDK_LivePlay` via `DVR_NET_SDK.dll`.
4. The native SDK registers a native frame callback (`fRealDataCallBack`).
5. As H.264/H.265 NAL units arrive, they are decoded via hardware acceleration (Direct3D / Media Foundation) or software (FFmpeg).
6. Decoded YUV420P frames are converted to BGRA32 textures and presented to the WPF composition pipeline.

#### 3.2 Historical Video Playback
1. Operator selects a camera channel, calendar date, and query criteria.
2. `PlaybackViewModel` queries `TvtBridge` -> `NET_SDK_FindFile`.
3. The NVR returns an array of recorded intervals.
4. The timeline renders color-coded blocks for schedule and event recordings.
5. The operator clicks a point on the timeline (e.g., 14:30:00).
6. The system executes `NET_SDK_PlayBackByTime` and initializes stream decoding for that specific tile.

