# Threat Model Document (STRIDE)
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-THRT-CO-VMS-06  
**Version:** 1.0  
**Target Platform:** Windows 10 / Windows 11 (x64)  
**Methodology:** Microsoft STRIDE Threat Modeling Framework / CERT-In Threat Vectors  

---

### 1. System Boundary and Data Flow Diagram (DFD)

```
[ Operator ] ---> (1. Auth Request) ---> [ Vms.Desktop.exe ]
                                               |
                                     (2. IPC via Loopback)
                                               v
                                       [ TvtBridge.exe ]
                                         |           |
               (3. Encrypted Credentials)|           |(4. TVT Protocol / RTSP)
                                         v           v
                                   [ DPAPI Store ] [ CCTV NVR / IPC ]
                                                     |
                                                     |(5. Cloud Signaling)
                                                     v
                                           [ AWS Wan Gateway ]
```

---

### 2. STRIDE Threat Analysis

#### 2.1 Spoofing (Identity Deception)
- **Threat-S1: Device Impersonation on LAN.** An attacker on the local surveillance VLAN assigns a rogue IP to mimic a legitimate NVR and harvest connection credentials.
  - *Mitigation:* Require unique TLS certificates or MAC-IP binding verification on managed surveillance switches; store expected device serial numbers and verify during handshake.
- **Threat-S2: User Session Spoofing.** An unauthorized local user takes over an active operator session when an operator leaves the console unattended.
  - *Mitigation:* Configurable idle-session lockout after 10 minutes of inactivity; Windows screen-saver lock integration.

#### 2.2 Tampering (Data Modification)
- **Threat-T1: Modification of Local Configuration (`devices.json`).** A low-privilege user edits `devices.json` to redirect video streams to an attacker-controlled recorder.
  - *Mitigation:* Protect application data directory (`%ProgramData%\ColorOnVms\`) with Windows ACLs allowing write access only to `Administrators` and `SYSTEM`; calculate HMAC-SHA256 checksums over configuration state.
- **Threat-T2: Video Evidence Tampering.** Exported surveillance footage is altered prior to court submission.
  - *Mitigation:* Embed cryptographic digital watermarks and SHA-256 hashes generated at the moment of MP4 export, outputting an accompanying `.integrity.json` certificate.

#### 2.3 Repudiation (Denial of Action)
- **Threat-R1: Unauthorized Video Export Denied by Operator.** An operator leaks sensitive surveillance clips and claims another user or system error was responsible.
  - *Mitigation:* Mandatory immutable audit log recording operator ID, timestamp, camera ID, time-range exported, and destination file path.
- **Threat-R2: PTZ Camera Maliciously Misdirected.** A camera is panned away from a security entrance during an incident.
  - *Mitigation:* Every PTZ command is logged in `audit.log` with the initiating user identity.

#### 2.4 Information Disclosure (Data Leakage)
- **Threat-I1: Cleartext Credential Exposure in `devices.json`.** Camera usernames and passwords stored unencrypted on disk.
  - *Mitigation:* Replace cleartext JSON password fields with Windows DPAPI-encrypted base64 strings (`ProtectedData.Protect`).
- **Threat-I2: Plaintext WAN Transmission.** Cloud signaling and event streams transmitted over plain HTTP (`http://vms-alb-106034903.ap-south-1.elb.amazonaws.com`).
  - *Mitigation:* Enforce HTTPS / TLS 1.3 with HSTS and strict certificate validation; reject unencrypted HTTP connections.
- **Threat-I3: Password Exposure in Debug Logs.** Loggers writing raw request payloads containing user passwords.
  - *Mitigation:* Implement a regex redaction filter in logging middleware intercepting `password`, `pwd`, `secret`, and `token` fields.

#### 2.5 Denial of Service (Service Interruption)
- **Threat-D1: Bridge Port Saturation.** An unauthorized process on the local machine floods `http://127.0.0.1:5001` with garbage HTTP requests.
  - *Mitigation:* Enforce rate limiting and request size limits in Kestrel; require an internal authentication bearer token exchanged between `Vms.Desktop` and `TvtBridge` at launch.
- **Threat-D2: Memory Exhaustion via Unstopped Streams.** Switching layouts repeatedly creates dangling native stream handles, consuming unmanaged memory until out-of-memory crash.
  - *Mitigation:* Rigorous layout teardown pipeline ensuring all active handles are passed to `NET_SDK_StopLivePlay` before new stream handles are instantiated.

#### 2.6 Elevation of Privilege (Unauthorized Access)
- **Threat-E1: DLL Search Order Hijacking.** An attacker places a malicious `DVR_NET_SDK.dll` in the current working directory or a path higher in the Windows DLL search order.
  - *Mitigation:* Enforce `SetDefaultDllDirectories(LOAD_LIBRARY_SEARCH_APPLICATION_DIR)` and verify Authenticode digital signatures before loading native DLLs.
- **Threat-E2: Role Escalation via API Manipulation.** A user with `Viewer` credentials sends REST commands directly to `TvtBridge` to delete devices.
  - *Mitigation:* Enforce role-based token validation on all mutative REST endpoints in `TvtBridge`.

