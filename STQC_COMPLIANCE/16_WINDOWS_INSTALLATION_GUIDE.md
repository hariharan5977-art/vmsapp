# Windows Installation & Deployment Guide
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-INST-CO-VMS-16  
**Version:** 1.0  
**Target Operating Systems:** Windows 10 Pro / Enterprise (64-bit), Windows 11 Pro / Enterprise (64-bit)  

---

### 1. Hardware and Software Prerequisites

#### 1.1 Minimum & Recommended Hardware Specifications

| Component | Minimum Specification | Recommended Specification (16+ Channels) |
|---|---|---|
| **Processor (CPU)** | Intel Core i5 8th Gen / AMD Ryzen 5 2600 (4 Cores) | Intel Core i7 11th Gen / AMD Ryzen 7 5800X (8+ Cores) |
| **System Memory (RAM)** | 8 GB DDR4 | 16 GB - 32 GB DDR4/DDR5 |
| **Graphics Adapter (GPU)** | Intel UHD Graphics 630 (DirectX 11 Feature Level 11_0) | NVIDIA GeForce GTX 1650 / RTX 3060 (4GB+ VRAM) |
| **Storage** | 10 GB free space on SSD (OS Drive) | NVMe M.2 SSD for OS + Dedicated HDD/SSD for local clips |
| **Network Interface** | 100 Mbps Ethernet adapter | 1000 Mbps (Gigabit) Full Duplex Ethernet adapter |
| **Display Resolution** | 1920 x 1080 (Full HD) | 2560 x 1440 or 3840 x 2160 (Dual Monitor supported) |

#### 1.2 Software Prerequisites
1. **Operating System:** Windows 10 Version 21H2 (Build 19044) or later, or Windows 11 Version 22H2 or later (64-bit strictly required).
2. **Microsoft .NET 9.0 Desktop Runtime (x64):** Required for WPF application execution.
3. **Microsoft Visual C++ 2015-2022 Redistributable (x64):** Required by `DVR_NET_SDK.dll` and FFmpeg native binaries.
4. **DirectX End-User Runtimes:** DirectX 11 hardware-accelerated drivers.

---

### 2. Installation Procedure

#### 2.1 Interactive GUI Installation
1. Locate the installer package `ColorOnVmsSetup-1.0.0-x64.msi`.
2. Right-click the installer and select **Run as administrator**.
3. Accept the End User License Agreement (EULA).
4. Select the destination installation directory (Default: `C:\Program Files\ColorOn VMS\`).
5. Ensure the checkbox **"Register Windows Defender Firewall Rules"** is selected.
6. Click **Install**. The installer automatically places application binaries, registers local loopback services, and places desktop shortcuts.
7. Click **Finish**.

#### 2.2 Unattended / Silent Enterprise Deployment
For large-scale control room deployments via Microsoft Intune or Group Policy (GPO):
```cmd
msiexec.exe /i "ColorOnVmsSetup-1.0.0-x64.msi" /qn /norestart /l*v "C:\Windows\Logs\ColorOnVms_Install.log"
```

---

### 3. File System & Directory Structure

Upon completion, files are installed into the following standard Windows paths:

```
C:\Program Files\ColorOn VMS\
├── Vms.Desktop.exe          (Main WPF Presentation Executable)
├── TvtBridge.exe            (Native SDK Microservice Bridge)
├── Vms.Core.dll             (Business Domain Assembly)
├── Vms.SdkAdapter.dll       (P/Invoke Interop Assembly)
├── DVR_NET_SDK.dll          (TVT Native Hardware Driver)
├── NetClientSDK.dll         (TVT Socket Networking Driver)
├── libmp4v2.dll             (Video Export Container Library)
└── native\x64\              (FFmpeg Codec Binaries)

C:\ProgramData\ColorOnVms\
├── devices.enc              (DPAPI-Encrypted Registered Device Inventory)
├── users.db                 (Local User Credentials & Role Definitions)
├── logs\                    (Application & Audit Log Files)
└── snapshots\               (Default Image Capture Export Directory)
```

---

### 4. Windows Firewall & Network Configuration

The installer registers the following firewall exceptions in Windows Defender Firewall with Advanced Security:

```powershell
# Inbound exception for internal loopback bridge communication
New-NetFirewallRule -DisplayName "ColorOn VMS Bridge (Loopback)" `
  -Direction Inbound -Program "C:\Program Files\ColorOn VMS\TvtBridge.exe" `
  -Protocol TCP -LocalPort 5001 -Action Allow -Profile Domain,Private

# Outbound rules for CCTV camera and NVR communication
New-NetFirewallRule -DisplayName "ColorOn VMS CCTV Outbound" `
  -Direction Outbound -Program "C:\Program Files\ColorOn VMS\Vms.Desktop.exe" `
  -Protocol TCP -RemotePort 8000,6036,554,80,443 -Action Allow
```

---

### 5. Post-Installation Verification Checklist

- [ ] Verify `Vms.Desktop.exe` launches to the Login screen without missing DLL warnings.
- [ ] Confirm `TvtBridge.exe` starts automatically in the background and responds on `http://127.0.0.1:5001/api/health`.
- [ ] Verify GPU hardware decoding is active in Task Manager (`GPU 0 - Video Decode`).
- [ ] Verify logs are actively generated in `C:\ProgramData\ColorOnVms\logs\`.

