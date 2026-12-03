# COLOR ON VMS — Video Management System

Professional-grade Video Management System (VMS) with a strict two-folder MVC architecture (`frontend/` and `backend/`).

---

## Project Structure

### 1. `frontend/`
- **`Vms.Desktop/`**: Windows WPF Desktop Client (Direct3D 11 rendering, MVVM/MVC).
- **`Vms.Desktop.Avalonia/`**: Cross-platform Desktop Client for macOS, Linux, and Windows (Avalonia UI).
- **`Vms.Core/`**: Shared client domain models, security helpers, and interfaces.
- **`Vms.SdkAdapter/`**: High-level C# wrapper for device and ONVIF interaction.
- **`Vms.Tests/`**: Automated unit & security test suite (54 tests).
- **`VMS.Installer/`**: WiX 64-bit Windows MSI installer and build script ([build-installer.ps1](./frontend/build-installer.ps1)).
- **`STQC_COMPLIANCE/` & `STQC_REPORTS/`**: STQC compliance documentation and reports.

### 2. `backend/`
- **`VmsWanGateway/`**: ASP.NET Core 8.0 MVC Cloud Gateway (Render Cloud & Docker ready).
- **`TvtBridge/`**: ASP.NET Core 9.0 MVC Hardware Bridge for P2P NAT, live streaming, playback, and MongoDB persistence.
- **`TvtVms/`**: Native video engine and core libraries.
- **`NetSdk.csharp.win.1.3.2.202512011718/` & `NetSdk.cpp.win.1.3.2.202512021353/`**: Native TVT SDK binaries and headers.
- **`DbFixer/`**: Database maintenance utility.

---

## Getting Started

### Frontend
1. Open [frontend/VmsDesktop.sln](./frontend/VmsDesktop.sln) or build with .NET 9 SDK:
   ```powershell
   dotnet build frontend/VmsDesktop.sln
   dotnet test frontend/Vms.Tests/Vms.Tests.csproj
   ```
2. See [frontend/CROSS_PLATFORM_BUILD_GUIDE.md](./frontend/CROSS_PLATFORM_BUILD_GUIDE.md) for macOS and Linux publishing instructions.

### Backend
1. Open [backend/VmsBackend.sln](./backend/VmsBackend.sln) or build with .NET 8/9 SDK:
   ```powershell
   dotnet build backend/VmsBackend.sln
   ```
2. See [backend/RENDER_CLOUD_MIGRATION.md](./backend/RENDER_CLOUD_MIGRATION.md) and [render.yaml](./render.yaml) for Render Cloud deployment.
