# TvtVms 2.0 — Commercial-Grade Standalone WPF VMS

## Solution Structure

```
TvtVms.sln
├── TvtVms.App/        (WPF MVVM UI)
├── TvtVms.Core/       (SDK + Business Logic)  
└── TvtVms.Video/      (Decode + Render)
```

## SDK Adapter Interfaces (map these to your DevSdkByCS.dll)

| Interface | Methods |
|---|---|
| ITvtSdkClient | LoginAsync, LogoutAsync, KeepAliveAsync |
| ITvtSdkLive | StartLive, StopLive, RegisterLiveCallback, TryGetRtspUrl |
| ITvtSdkPlayback | QueryRecordingsAsync, StartPlayback, SeekPlayback, StopPlayback, PausePlayback, ResumePlayback, SetPlaybackSpeed, EnableAudio, RegisterPlaybackCallback |
| ITvtSdkEvents | SubscribeAlarms, UnsubscribeAlarms, PollAlarmsAsync |
| ITvtSdkTalk | StartTalk, StopTalk, SendTalkData, GetPreferredFormat |

## Architecture Diagram

```
TvtVms.App (WPF MVVM)
  LiveView / PlaybackView / NotificationsPanel
  VideoTileControl (D3D11Host : HwndHost)
        │
TvtVms.Core
  DeviceSessionManager  → Login cache, keepalive, reconnect
  LiveEngine            → Start/stop per channel, BoundedQueue, stall watchdog
  PlaybackEngine        → Query, start, debounced seek, progress events
  MotionService         → SDK alarm sub, dedupe, tile overlay, navigate trigger
  TalkService           → WASAPI → 8kHz mono → G711A/U → SDK send (20ms)
        │
TvtVms.Video
  IVideoDecoder:
    MediaFoundationDecoder (DXVA2/D3D11 GPU — preferred)
    FfmpegD3D11Decoder     (fallback)
  IVideoRenderer:
    D3D11RendererWpf       (SwapChain → HwndHost HWND, zero-copy GPU blit)
        │
DevSdkByCS.dll (TVT SDK)
```

## Threading Model

```
SDK Callback Thread (native)
    │ → NalPacket
    ▼
BoundedQueue<NalPacket>  (max 60 live / 120 playback)
    │ drop oldest if full (live=latency-first)
    ▼
Drain Loop Task (background)
    │
    ├── IVideoDecoder.DecodePacket()   [background, blocking ok]
    │        │
    │        ▼
    │   VideoFrame (DX texture or CPU buffer)
    │        │
    ▼        ▼
IVideoRenderer.RenderFrame()          [UI-adjacent, D3D11 Present]
```

## Performance Targets

| Metric | Target |
|---|---|
| Time-to-first-frame | < 300ms after I-frame received |
| Live CPU per channel | < 2% with GPU decode |
| Seek response (UI) | Immediate (debounced SDK call 350ms) |
| Talk latency | < 100ms end-to-end |
| Reconnect | Exponential backoff, transparent to UI |
