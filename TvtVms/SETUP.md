# TvtVms 2.0 — Project Files & NuGet Setup

## Solution file (TvtVms.sln)
```
dotnet new sln -n TvtVms
dotnet new wpf     -n TvtVms.App    -f net9.0-windows
dotnet new classlib -n TvtVms.Core  -f net9.0-windows
dotnet new classlib -n TvtVms.Video -f net9.0-windows
dotnet sln add TvtVms.App TvtVms.Core TvtVms.Video
dotnet add TvtVms.App     reference TvtVms.Core TvtVms.Video
dotnet add TvtVms.Video   reference TvtVms.Core
```

## TvtVms.App.csproj — key packages
```xml
<ItemGroup>
  <PackageReference Include="CommunityToolkit.Mvvm"              Version="8.*"/>
  <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="9.*"/>
</ItemGroup>
<!-- Copy DevSdkByCS.dll to the project root and reference it: -->
<ItemGroup>
  <Reference Include="DevSdkByCS">
    <HintPath>..\DevSdkByCS.dll</HintPath>
  </Reference>
</ItemGroup>
```

## TvtVms.Core.csproj — key packages
```xml
<ItemGroup>
  <PackageReference Include="NAudio"                             Version="2.*"/>
  <PackageReference Include="NAudio.Wasapi"                      Version="2.*"/>
  <PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="9.*"/>
</ItemGroup>
```

## TvtVms.Video.csproj — key packages
```xml
<ItemGroup>
  <!-- GPU decode: Media Foundation + D3D11 -->
  <PackageReference Include="Vortice.MediaFoundation"            Version="3.*"/>
  <PackageReference Include="Vortice.Direct3D11"                 Version="3.*"/>
  <PackageReference Include="Vortice.DXGI"                       Version="3.*"/>
  <PackageReference Include="Vortice.D3DCompiler"                Version="3.*"/>

  <!-- FFmpeg fallback decoder (optional) -->
  <PackageReference Include="FFmpeg.AutoGen"                     Version="7.*"/>
</ItemGroup>
```

---

## Implementation Order (recommended)

### Phase 1 — Core plumbing (no video yet)
1. Implement `TvtSdkClientAdapter` → call `DevSdkHelper.NET_SDK_Login`
2. Wire `DeviceSessionManager` → test keepalive loop
3. Implement `TvtSdkLiveAdapter.StartLive` + `RegisterLiveCallback`
4. Verify `LiveEngine` receives packets → print to Debug output

### Phase 2 — Render pipeline
5. Implement `MediaFoundationDecoder.Initialize` + `DecodePacket` (Vortice MFT)
6. Implement `D3D11RendererWpf.Initialize` + `RenderFrame` (Vortice SwapChain)
7. Wire `D3D11Host` into `VideoTileControl` → see first frame

### Phase 3 — Playback
8. Implement `TvtSdkPlaybackAdapter` (QueryRecordings, StartPlayback, SeekPlayback)
9. Wire `PlaybackEngine` → `PlaybackView` timeline
10. Test debounced seek drag

### Phase 4 — Motion + Talk
11. Implement `TvtSdkEventsAdapter.SubscribeAlarms`
12. Wire `MotionService` → tile overlay + notifications panel
13. Test click-event → navigate to playback with 5s pre-roll
14. Implement `TvtSdkTalkAdapter` → wire `TalkService` → mic button hold

### Phase 5 — Hardening
15. Tune `BoundedQueue` sizes per channel count (64-ch: 30 live, 120 playback)
16. Verify `StallWatchdog` auto-restart works
17. Test `RetryPolicy` reconnect under network drop
18. Profile TTFF — should be < 300ms on LAN

---

## Key SDK Method Mapping (fill in your DevSdkByCS names)

| Adapter Method | DevSdkHelper Call |
|---|---|
| `LoginAsync` | `NET_SDK_Login(ip, port, user, pass, out handle)` |
| `LogoutAsync` | `NET_SDK_Logout(handle)` |
| `KeepAliveAsync` | `NET_SDK_KeepAlive(handle)` |
| `StartLive` | `NET_SDK_RealPlay_V2(handle, ch-1, hwnd, ...)` |
| `RegisterLiveCallback` | `NET_SDK_SetRealDataCallBack(liveHandle, cb, user)` |
| `StartPlayback` | `NET_SDK_PlayBackByTimeEx(handle, channels[], 1, ref start, ref end, hwnds[], main)` |
| `SeekPlayback` | `NET_SDK_PlayBackControl(pbHandle, PLAYCTRL_SEEKBYTIME, unixSeconds, ...)` |
| `SubscribeAlarms` | `NET_SDK_SetAlarmCallBack(handle, cb, user)` |
| `StartTalk` | `NET_SDK_StartSoundToSer(handle)` |
| `SendTalkData` | `NET_SDK_SendSoundData(talkHandle, buf, len)` |

> **Note:** Channel index in SDK is 0-based. Your UI uses 1-based. Always pass `channelId - 1` to SDK calls.

---

## Performance Checklist

- [ ] `threads 0` in FFmpeg removed — not needed (decode is Media Foundation/DXVA now)
- [ ] No re-encoding — `-c:v copy` or pure SDK decode → no FFmpeg at all for live
- [ ] GPU decode via DXVA → CPU ≈ 0% per channel
- [ ] Zero-copy: decoder texture → CopyResource to SwapChain back-buffer
- [ ] BoundedQueue drops oldest (live) vs never drops (playback)
- [ ] Seek: debounce 350ms + seek 0.5s before target
- [ ] Sub stream first (instant preview) → switch to main after 1.5s
- [ ] Stall watchdog: auto-restart after 8s with no frames
- [ ] Keepalive: every 20s to maintain NVR session
- [ ] Talk: WASAPI → 44.1k → resample 8k → G711A → 20ms chunks
