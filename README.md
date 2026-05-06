# 🎥 VMS Pro - Standalone Desktop Edition

Professional-grade Video Management System (VMS) built for high-performance direct hardware access on Windows.

---

## 🚀 Overview

VMS Pro is a standalone native application suite designed for security monitoring and device management. This edition focuses exclusively on the desktop experience, utilizing Direct3D 11 for hardware-accelerated video rendering and direct NetSDK integration.

## 🏗️ Project Structure

- **VmsDesktopSolution/**: The primary WPF application solution.
  - **Vms.Desktop**: The main UI application (WPF).
  - **Vms.SdkAdapter**: High-level C# wrapper for hardware interaction.
  - **Vms.Core**: Shared core logic, models, and low-level rendering.
- **TvtVms/**: Shared SDK and Video rendering core libraries.
- **TvtBridge/**: Background service for P2P connectivity, health monitoring, and persistent device storage (MongoDB).
- **NetSdk.**/: Native hardware SDK binaries (64-bit).

---

## 🛠️ Getting Started

### 1. Prerequisites
- **Windows 10/11**
- **.NET 9.0 SDK**
- **MongoDB** (Local or Cloud connection string in `TvtBridge/appsettings.json`)

### 2. Initialization
1. Open `project.sln` or `VmsDesktopSolution/VmsDesktop.sln` in Visual Studio 2022.
2. Ensure `Vms.Desktop` is set as the StartUp project.
3. Start the **TvtBridge** background service first to enable the database and P2P logic.

### 3. Usage
- **Login**: Secure authentication with local/cloud user management.
- **Live View**: Hardware-accelerated 4K multi-camera grid with PTZ support.
- **Playback**: Date-based calendar search with synchronous multi-channel playback.
- **Remote Access**: Dynamic Serial Number (Cloud ID) management for firewall traversal.

---

## ✨ Features

✅ **Native Direct3D 11 Rendering**: Ultra-low latency video decoding.
✅ **Hybrid Connectivity**: Automatic switching between Local TCP and Cloud P2P.
✅ **Advanced Playback**: Integrated timeline with date-time precision.
✅ **Device Health**: Background monitoring of all NVRs and IP cameras.
✅ **Configuration**: Easy-to-use dialogs for network and authentication setup.

---

*VMS Pro - Optimized for Performance. Powered by NetSDK.*
