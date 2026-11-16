# Device Communication Design
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-COMM-CO-VMS-04  
**Version:** 1.0  
**Target Platform:** Windows 10 / Windows 11 (x64)  
**Supported Protocols:** TVT Proprietary Binary (Port 8000/6036), ONVIF Profile S, RTSP/RTP/RTCP, HTTP/HTTPS  

---

### 1. Communication Protocol Overview

COLOR ON PC VMS establishes IP communication with edge surveillance equipment across three primary protocol families:

| Protocol Family | Transport | Default Ports | Functional Role | Security Controls |
|---|---|---|---|---|
| **TVT Proprietary SDK** | TCP Binary | 8000 / 6036 | Full NVR/DVR control, streaming, PTZ, timeline playback | Challenge-response authentication, Session Tokens |
| **ONVIF Profile S** | HTTP / SOAP / XML | 80 / 8080 | Multi-vendor IP camera discovery, PTZ, media profile extraction | WS-UsernameToken digest authentication |
| **RTSP / RTP** | TCP (RTSP Interleaved) | 554 | Raw video/audio streaming from generic cameras | Digest authentication (RFC 2617), TLS tunneling |
| **P2P / NAT Relay** | UDP / TCP | 7968 / 8000 | Remote access behind firewalls without port forwarding | Sovereign Indian Relay, HMAC verification |

---

### 2. TVT SDK Binary Protocol Flow

#### 2.1 Connection & Authentication Sequence

```
[VMS Client / TvtBridge]                             [TVT NVR / DVR Device]
           |                                                    |
           | 1. TCP Connect (SYN -> SYN/ACK)                    |
           |--------------------------------------------------->|
           |                                                    |
           | 2. NET_SDK_Login (Device IP, Port, Username)       |
           |--------------------------------------------------->|
           |                                                    |
           | 3. Auth Challenge (Nonce / Salt)                   |
           |<---------------------------------------------------|
           |                                                    |
           | 4. Auth Response (MD5/SHA256(Nonce + Password))    |
           |--------------------------------------------------->|
           |                                                    |
           | 5. Login Success + Device Capabilities Struct      |
           |    (Total Channels: 16, Disk Count: 2, Model No)   |
           |<---------------------------------------------------|
           |                                                    |
           | 6. Channel Status Query (NET_SDK_GetDEVWorkState)  |
           |--------------------------------------------------->|
           |                                                    |
           | 7. Channel Map (Channels 0-9 Online, 10-15 Empty)  |
           |<---------------------------------------------------|
```

#### 2.2 Channel Enumeration and Active Verification
A critical compliance requirement in CCTV VMS evaluation is avoiding "ghost channels" or presenting empty physical connectors as active cameras.
- **Protocol Mechanism:**
  1. `TvtBridge` retrieves `DEV_WORK_STATE` via `NET_SDK_GetDEVWorkState`.
  2. For each channel slot (`0` to `n-1`):
     - The channel's signal state (`bySignalState`) and camera connection state (`byHardwareError`) are inspected.
     - If the channel slot has no camera connected or lacks video signal, `IsOnline` is assigned `false`.
  3. `Vms.Desktop` displays an inactive camera glyph for offline channels and skips live stream allocation, preventing socket resource exhaustion.

---

### 3. ONVIF Profile S Protocol Design

For third-party IP cameras conforming to the ONVIF specification:
- **Discovery:** WS-Discovery probe transmitted over UDP multicast (`239.255.255.250:3702`).
- **Device Management Service:** Interrogates `GetDeviceInformation` and `GetCapabilities`.
- **Media Service:**
  - Queries `GetProfiles` to enumerate high-resolution (Main) and low-resolution (Sub) profiles.
  - Queries `GetStreamUri` with `StreamType=RTP-Unicast` and `Transport=RTSP`.
- **PTZ Service:** Sends `ContinuousMove`, `AbsoluteMove`, and `Stop` SOAP envelopes with WS-UsernameToken authentication headers.

---

### 4. RTSP Streaming & Session Teardown

To guarantee firewall traversal and prevent packet loss:
- **RTSP Interleaved Mode:** Video (RTP) and control (RTCP) packets are interleaved directly within the single TCP connection on port 554, avoiding blocked UDP ports on enterprise firewalls.
- **Keep-Alive Mechanism:** The client issues RTSP `GET_PARAMETER` or `OPTIONS` requests every 30 seconds to maintain the socket through stateful NAT firewalls.
- **Graceful Teardown:** Upon stopping a stream or changing layouts:
  1. Client sends RTSP `TEARDOWN`.
  2. Client closes the TCP socket and deallocates native frame buffer handles.
  3. Timeout safety: If the remote camera does not respond within 1500 ms, the socket is forcibly closed via `closesocket()` / `Socket.Close()` to prevent resource leakage.

