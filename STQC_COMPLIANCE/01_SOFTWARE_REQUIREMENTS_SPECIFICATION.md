# Software Requirements Specification (SRS)
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-SRS-CO-VMS-01  
**Version:** 1.0  
**Date:** November 3, 2026  
**Target Platform:** Windows 10 / Windows 11 (64-bit Desktop Application)  
**Standard Compliance Baseline:** ISO/IEC 25010 / ISO/IEC 25051 / CERT-In Desktop Security Guidelines / MeitY Surveillance Procurement Norms  

---

### 1. Introduction

#### 1.1 Purpose
This document specifies the software requirements for the **COLOR ON PC Video Management System (VMS)**, a native 64-bit Microsoft Windows desktop surveillance management application. It serves as the formal functional, security, and quality baseline for testing under the STQC (Standardisation Testing and Quality Certification) Directorate, Ministry of Electronics and Information Technology (MeitY), Government of India.

#### 1.2 Scope & Demarcation
- **In Scope:**
  - Standalone Windows 10 / Windows 11 (x64) desktop application runtime (`Vms.Desktop.exe`).
  - Native communication bridge service (`TvtBridge.exe`) operating on loopback (`127.0.0.1:5001`).
  - Video rendering engine using Direct3D 11 / WPF hardware acceleration.
  - Integration with TVT CCTV SDK (`DVR_NET_SDK.dll`) for live streaming, device management, and timeline playback.
  - Native RTSP / ONVIF Profile S stream consumption.
  - Local configuration storage, authentication, and operator role segregation.
- **Out of Scope (Explicit Demarcation):**
  - Physical CCTV camera hardware characteristics (Ingress Protection IP66/IP67, Impact Protection IK10, physical lens focal length/MTF, physical surge protection).
  - Mobile operating systems (Android, iOS).
  - Cloud server infrastructure management (AWS VPC internal policies).

#### 1.3 Definitions and Acronyms
- **VMS:** Video Management System
- **STQC:** Standardisation Testing and Quality Certification Directorate (India)
- **CERT-In:** Indian Computer Emergency Response Team
- **DPAPI:** Data Protection Application Programming Interface (Microsoft Windows)
- **NVR / DVR:** Network Video Recorder / Digital Video Recorder
- **PTZ:** Pan-Tilt-Zoom
- **P2P / NAT:** Peer-to-Peer Network Address Translation traversal

---

### 2. Overall Description

#### 2.1 Product Perspective
The COLOR ON PC VMS operates as a centralized management console on Windows workstations. It connects over IP (Local Area Network, Wide Area Network, or P2P/NAT) to edge recording devices (NVRs, DVRs) and IP cameras to display multi-channel live video feeds, control PTZ operations, search historical recordings, and trigger playback.

```
+------------------------------------------------------------------+
|                    COLOR ON PC VMS (Windows 10/11 x64)          |
|                                                                  |
|   +-------------------+       +------------------------------+   |
|   |  WPF UI / XAML    | <---> | Direct3D11 / FFmpeg Renderer |   |
|   +-------------------+       +------------------------------+   |
|             ^                                ^                   |
|             | (Internal REST / WebSocket)    |                   |
|             v                                v                   |
|   +-------------------+       +------------------------------+   |
|   | TvtBridge Service | <---> | TVT Native SDK (DVR_NET_SDK) |   |
|   +-------------------+       +------------------------------+   |
+-------------|--------------------------------|-------------------+
              | (Port 8000 / 6036 / 554)       |
              v                                v
    [ CCTV NVR / DVR / IPC ]         [ Camera Streams / Playback ]
```

#### 2.2 User Classes and Characteristics
1. **System Administrator:** Full access to device registration, IP network configuration, user account management, export directory configuration, and system logging.
2. **Security Operator:** Access to multi-channel live view, PTZ steering, instant snapshots, digital zoom, audio monitoring, and recorded video playback. Restricted from modifying network topologies or deleting user audit logs.
3. **Auditor / Viewer:** Read-only access to specific camera grids and playback review. Cannot alter camera configurations or perform PTZ overrides.

#### 2.3 Operating Environment
- **Operating System:** Windows 10 Pro/Enterprise (Build 19041+) or Windows 11 (64-bit).
- **Runtime:** Microsoft .NET 9.0 Desktop Runtime (x64).
- **Hardware Acceleration:** DirectX 11 compatible GPU with Feature Level 11_0 or higher.
- **Memory Requirements:** Minimum 8 GB RAM (16 GB recommended for 32+ channel live grid).
- **Display Resolution:** Minimum 1920x1080 (Full HD). Multi-monitor display supported.

---

### 3. Functional Requirements

#### 3.1 Device Management (REQ-DEV)
- **REQ-DEV-01:** System shall support adding TVT and compatible NVRs/DVRs via IPv4 static address and proprietary SDK port (default: 8000 / 6036).
- **REQ-DEV-02:** System shall support direct ONVIF Profile S and RTSP stream URLs.
- **REQ-DEV-03:** System shall probe and accurately enumerate physical channels. When an NVR provides 16 channel slots but only 10 cameras are physically connected, the VMS shall display exactly 10 active channels and 6 inactive/empty indicators without stream errors.
- **REQ-DEV-04:** System shall validate IP format, port bounds (1-65535), and verify device reachability prior to saving.
- **REQ-DEV-05:** System shall detect duplicate entries based on IP/Port or Cloud P2P serial number.

#### 3.2 Live View & Video Rendering (REQ-LVE)
- **REQ-LVE-01:** System shall support screen layouts: 1x1 (Single), 2x2 (4-ch), 3x3 (9-ch), 4x4 (16-ch), 5x5 (25-ch), and 32-channel grid view.
- **REQ-LVE-02:** Each camera tile shall maintain an isolated rendering pipeline. Stopping or failure of one stream must not disrupt neighboring tiles.
- **REQ-LVE-03:** System shall decode H.264 (AVC) and H.265 (HEVC) streams with hardware decoding fallback to FFmpeg software pipeline.
- **REQ-LVE-04:** System shall maintain source aspect ratios (16:9, 4:3) with letterboxing to prevent video stretching.
- **REQ-LVE-05:** Double-clicking a tile shall toggle full-screen view for that tile; double-clicking again shall return to previous grid layout without dropping connection.

#### 3.3 Playback & Recording Investigation (REQ-PBK)
- **REQ-PBK-01:** System shall query NVR/DVR recording indexes by channel, date, and recording type (Continuous, Motion, Alarm).
- **REQ-PBK-02:** The selected playback date must remain fixed during timeline queries and not involuntarily reset to the current calendar day.
- **REQ-PBK-03:** Timeline interface shall display visual color-coded segments representing recorded chunks over a 24-hour horizontal bar.
- **REQ-PBK-04:** Seeking across the timeline shall calculate exact second offsets (`0` to `86400`) and command the SDK to seek within 1.5 seconds.
- **REQ-PBK-05:** Exported footage shall be packaged in standard MP4/AVI containers with cryptographic checksum calculation (SHA-256) for evidence integrity.

#### 3.4 Audio & PTZ Control (REQ-AUD / REQ-PTZ)
- **REQ-AUD-01:** Audio playback on live camera tiles must be MUTED by default to comply with surveillance privacy standards.
- **REQ-AUD-02:** Two-way talk / microphone capture must require explicit operator action with prominent visual indication of active microphone broadcast.
- **REQ-PTZ-01:** PTZ commands (Up, Down, Left, Right, Zoom In, Zoom Out, Focus, Presets) shall transmit with low-latency non-blocking asynchronous calls.

---

### 4. Non-Functional & Security Requirements (STQC / CERT-In)

#### 4.1 Security & Authentication (REQ-SEC)
- **REQ-SEC-01:** User passwords must be hashed using salted cryptographic algorithms (BCrypt, PBKDF2 with >= 100,000 iterations, or Argon2). Plaintext storage is prohibited.
- **REQ-SEC-02:** Device credentials (NVR/camera passwords) stored locally on Windows must be encrypted using Windows Data Protection API (DPAPI) bound to the `CurrentUser` or `LocalMachine` scope.
- **REQ-SEC-03:** Network communications to remote gateways and cloud relays must use TLS 1.3 / TLS 1.2 with verified certificates. Plaintext HTTP transport is strictly prohibited.
- **REQ-SEC-04:** P2P relay servers must comply with MeitY data sovereignty policies and must not route video telemetry through unauthorized foreign jurisdictions.
- **REQ-SEC-05:** Password policy shall enforce minimum 8 characters with at least one uppercase letter, one lowercase letter, one numeric digit, and one special character.
- **REQ-SEC-06:** Account lockout shall engage after 5 consecutive failed authentication attempts.

#### 4.2 Reliability & Fault Tolerance (REQ-REL)
- **REQ-REL-01:** Application shall gracefully reconnect dropped camera streams using exponential backoff without freezing the UI thread.
- **REQ-REL-02:** Native SDK crashes or unhandled native exceptions in worker threads must be caught and logged via `AppDomain.UnhandledException` and native structured exception handling.
- **REQ-REL-03:** Memory usage for 16-channel concurrent 1080p rendering must remain bounded under 1.5 GB private working set without progressive leaks over 72 hours.

