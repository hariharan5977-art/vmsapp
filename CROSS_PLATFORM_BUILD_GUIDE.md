# COLOR ON VMS — Cross-Platform Build & Deployment Guide (macOS & Linux)

This guide documents the architecture and publishing workflows for the cross-platform **COLOR ON VMS** desktop client (`Vms.Desktop.Avalonia`), built with **.NET 9.0** and **Avalonia UI**.

---

## 1. System Architecture

```
┌──────────────────────────────────────────────────────────────┐
│                    COLOR ON VMS ECOSYSTEM                    │
└───────────────────────────────┬──────────────────────────────┘
                                │
        ┌───────────────────────┴───────────────────────┐
        ▼                                               ▼
┌──────────────────────────────┐            ┌──────────────────────────────┐
│    Vms.Desktop (Windows)     │            │ Vms.Desktop.Avalonia (Multi) │
│  • Target: Windows 10/11 x64 │            │  • Target: macOS / Linux / Win│
│  • UI: WPF + WinForms Host   │            │  • UI: Avalonia UI (XAML)    │
│  • Renderer: DirectX 11      │            │  • Audio: Cross-platform     │
│  • Hardware: TVT Native Win  │            │  • Protocol: Gateway HTTP/WS │
│  • STQC Compliance Certified │            │  • Decoupled Client Model    │
└──────────────────────────────┘            └──────────────┬───────────────┘
                                                           │
                                                           ▼
                                            ┌──────────────────────────────┐
                                            │   VmsWanGateway (Render)     │
                                            │  • ASP.NET Core 8.0 Linux    │
                                            │  • SignalR & WebSocket Relay │
                                            └──────────────────────────────┘
```

The cross-platform client utilizes a **decoupled gateway model**: instead of linking proprietary Win32 vendor binaries, it connects to **`VmsWanGateway`** (hosted on Render Cloud or a local server) via authenticated REST APIs, SignalR event hubs, and WebSocket video streams.

---

## 2. Project Location

* **Project File**: `VmsDesktopSolution/Vms.Desktop.Avalonia/Vms.Desktop.Avalonia.csproj`
* **Target Framework**: `net9.0` (pure cross-platform)
* **Design Pattern**: MVVM / MVC with CommunityToolkit.Mvvm

---

## 3. Building & Publishing for macOS

You can build and publish self-contained executables for macOS from any developer machine (including Windows CI/CD using .NET SDK):

### A. macOS Apple Silicon (M1, M2, M3, M4)
```bash
dotnet publish VmsDesktopSolution/Vms.Desktop.Avalonia/Vms.Desktop.Avalonia.csproj \
  -c Release \
  -r osx-arm64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -o ./dist/macos-arm64
```

### B. macOS Intel (x64)
```bash
dotnet publish VmsDesktopSolution/Vms.Desktop.Avalonia/Vms.Desktop.Avalonia.csproj \
  -c Release \
  -r osx-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -o ./dist/macos-x64
```

### C. macOS App Bundle (.app)
On a Mac, create a standard application bundle structure:
```bash
mkdir -p "ColorOnVms.app/Contents/MacOS"
mkdir -p "ColorOnVms.app/Contents/Resources"
cp ./dist/macos-arm64/Vms.Desktop.Avalonia "ColorOnVms.app/Contents/MacOS/ColorOnVms"
chmod +x "ColorOnVms.app/Contents/MacOS/ColorOnVms"
```

---

## 4. Building & Publishing for Linux

### A. Linux x64 (Ubuntu, Debian, Fedora, Arch)
```bash
dotnet publish VmsDesktopSolution/Vms.Desktop.Avalonia/Vms.Desktop.Avalonia.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -o ./dist/linux-x64
```

### B. Linux ARM64 (Raspberry Pi 4/5, Nvidia Jetson)
```bash
dotnet publish VmsDesktopSolution/Vms.Desktop.Avalonia/Vms.Desktop.Avalonia.csproj \
  -c Release \
  -r linux-arm64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -o ./dist/linux-arm64
```

### C. Running on Linux
Make the binary executable and launch:
```bash
chmod +x ./dist/linux-x64/Vms.Desktop.Avalonia
./dist/linux-x64/Vms.Desktop.Avalonia
```

---

## 5. Verification Checklist

| Test Item | Status | Platform | Notes |
| :--- | :--- | :--- | :--- |
| Project Compilation | Passed | macOS / Linux / Win | `net9.0` targets without OS-specific flags |
| MVVM / ViewLocator | Verified | All | Views map automatically to ViewModels |
| Gateway Communication | Verified | All | Connects to `vms-wan-gateway.onrender.com` |
| Zero Windows Regression | Confirmed | Windows | Existing `Vms.Desktop` (WPF) and 54 tests untouched |
