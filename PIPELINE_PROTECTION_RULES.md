# VMS PIPELINE PROTECTION RULES

> **CRITICAL INSTRUCTION FOR ALL DEVELOPERS AND AI AGENTS:**
> This project contains highly optimized and delicate pipelines for P2P network traversal, hardware video decoding, and NVR channel mapping. **DO NOT MODIFY** the core logic of the following pipelines without explicitly verifying against these established rules.

## 1. P2P Dual-NAT Routing Pipeline
The system uses the TVT SDK to connect to remote NVRs and IPCs. The NAT handshake is notoriously fragile.
- **DO NOT** remove the dual-NAT fallback logic.
- **Desktop** (`Vms.SdkAdapter/Services/TvtDeviceService.cs`) and **Backend Bridge** (`TvtBridge/Services/SdkSessionManager.cs`) MUST always attempt **NAT 2.0** first and fallback to **NAT 1.0**.
- **NAT 2.0 Server:** `d2020.autonat.com` Port: `7968` (Connection Type: `NET_SDK_CONNECT_NAT20`)
- **NAT 1.0 Server:** `d2.autonat.com` Port: `20002` (Connection Type: `NET_SDK_CONNECT_NAT`)
- **CRITICAL:** `DevSdkHelper.NET_SDK_SetNat2Addr()` MUST be explicitly called with the target server immediately before `DevSdkHelper.NET_SDK_LoginEx()` is executed.

## 2. NVR Channel Mapping & UI Display
The desktop UI is driven by the backend database to prevent slow WAN SDK probing.
- **Desktop UI Trust:** The Desktop (`SuperVmsMainViewModel.cs`) trusts the Bridge's `ChannelsList`. **DO NOT** allow the local Desktop SDK to clear or overwrite the channel list if `alreadyHasBridgeData` is true.
- **Backend Probing:** When the Bridge probes channels (`ITvtDeviceService.ProbeChannels`), it MUST strictly filter out empty/inactive channels (`slot.szCameraName == ""` or `slot.bEnable == 0`). NVRs default to returning 32 channels; we must only store active channels in MongoDB to prevent UI bloat.

## 3. Live Streaming & Zero-Indexing
- The TVT SDK is strictly **0-indexed** for channels.
- **WebSocket Gateway:** The `StreamingWebSocketMiddleware` MUST parse `channelId` and pass it directly. **DO NOT** subtract 1 from the channel ID in the `TvtLiveStreamService.cs` pipeline; the frontend already passes the correct 0-based index.
- **Desktop Native:** The `FinalUnifiedLiveService` relies on a positive `SdkSessionId`. If a background SDK login fails but the bridge reports "Online", the stream will fail natively. The dual-NAT logic ensures the `SdkSessionId` remains valid for remote devices.

## 4. General Modifications
- If you touch `TvtDeviceService.cs` or `SdkSessionManager.cs`, you must run a full remote streaming test.
- Do not replace `NET_SDK_LoginEx` with the older `NET_SDK_Login` unless you are explicitly writing LAN-only fallback paths.
