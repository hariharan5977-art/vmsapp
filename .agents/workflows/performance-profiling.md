---
description: Performance Profiling with Visual Studio (CPU, GPU, D3D11)
---

This workflow describes how to profile the VMS application focusing on native streaming performance, D3D11 rendering, and WASAPI audio usage.

### 1. Prerequisites
- Visual Studio 2022 (with "C++ profiling tools" and "Graphics Debugger" components)
- External GPU or integrated GPU with D3D11 support.

### 2. Prepare for Profiling
1. Ensure the C# Bridge (`TvtBridge.csproj`) is built in **Release** mode for accurate results.
   ```powershell
   dotnet build "d:\project - Copy\TvtBridge\TvtBridge.csproj" -c Release
   ```
2. Start the bridge manually so it stays alive during profiling:
   ```powershell
   dotnet run --project "d:\project - Copy\TvtBridge\TvtBridge.csproj" -c Release --no-build
   ```

### 3. CPU & Memory Profiling (C# Bridge)
1. Open Visual Studio.
2. Select **Debug > Performance Profiler (Alt+F2)**.
3. Choose **Target Object > Running Process**.
4. Search for `TvtBridge.exe`.
5. Select **CPU Usage** and **Memory Usage**.
6. Click **Start**.
7. In the Electron app, start multiple high-resolution native streams.
8. Stop profiling in VS and analyze the "Hot Path" to identify bottlenecks in frame reception or window management.

### 4. GPU & D3D11 Profiling
1. In the Performance Profiler (Alt+F2), select **GPU Usage**.
2. Click **Start**.
3. Observe the **GPU Engine** utilization (3D and Video Decode segments).
4. For frame-by-frame D3D11 analysis:
   - Use **Graphics Diagnostics** (Alt+F5).
   - Capture a frame when a stream is playing.
   - Inspect the pipeline to verify the SDK is correctly using D3D11 surfaces.

### 5. Troubleshooting WASAPI Audio Latency
1. Use the **Performance Profiler** with the **Timeline** tool.
2. Filter by thread to find the audio playback thread (often labeled with `NET_SDK_OpenSound` or `DSound`).
3. Check for high context switch counts which might indicate buffer underruns.

### 6. Summary Report
After profiling, look for:
- **CPU**: < 5% per stream (Native SDK should do most work).
- **GPU Decode**: High utilization during H.264/H.265 playback.
- **D3D11 Composition**: Fast frame presentation in the overlay windows.
