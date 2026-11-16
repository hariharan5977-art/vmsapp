# Security Architecture Document
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-SEC-CO-VMS-03  
**Version:** 1.0  
**Compliance Standards:** CERT-In Cyber Security Guidelines / ISO/IEC 27001 Annex A / MeitY Public Procurement (Surveillance Hardware & Software)  

---

### 1. Security Architecture Principles

The COLOR ON PC VMS security architecture is designed around Defense-in-Depth, Least Privilege, Data Sovereignty, and Strong Cryptographic Foundations.

```
+-----------------------------------------------------------------------------+
|                          TRUST BOUNDARIES & ENCLAVES                        |
|                                                                             |
|  +---------------------------+            +------------------------------+  |
|  |    OPERATOR WORKSTATION   |            |   SECURE LOCAL STORAGE       |  |
|  |                           |            |                              |  |
|  |  [Vms.Desktop.exe (WPF)]  |  DPAPI Enc |  - devices.enc (DPAPI)       |  |
|  |  - Windows Authenticated  | ---------> |  - users.db (BCrypt Hashes)  |  |
|  |  - RBAC Token / Session   |            |  - audit.log (Append-only)   |  |
|  +---------------------------+            +------------------------------+  |
|                |                                                            |
|                | Loopback REST / WSS (127.0.0.1:5001)                       |
|                v                                                            |
|  +---------------------------+                                              |
|  |      LOCAL BRIDGE         |                                              |
|  |  - TvtBridge.exe          |                                              |
|  |  - Non-loopback Rejected  |                                              |
|  +---------------------------+                                              |
+----------------|------------------------------------------------------------+
                 |
                 | TLS 1.3 Encrypted / Authenticated Network Traffic
                 v
+-----------------------------------------------------------------------------+
|                            EXTERNAL NETWORK ZONE                            |
|                                                                             |
|    +-----------------------------+       +-------------------------------+  |
|    | Local Surveillance Network  |       | Sovereign Indian Cloud Relay  |  |
|    | (NVRs / IP Cameras / ONVIF) |       | (ap-south-1 Mumbai / MeitY)   |  |
|    | - Challenge-Response Auth   |       | - TLS 1.3 End-to-End          |  |
|    | - Isolated VLAN             |       | - Mutual Auth (mTLS)          |  |
|    +-----------------------------+       +-------------------------------+  |
+-----------------------------------------------------------------------------+
```

---

### 2. Identity and Access Management (IAM)

#### 2.1 Role-Based Access Control (RBAC)
The application defines three strict hierarchical security roles:
1. **Administrator:**
   - Full configuration privileges (Add/Edit/Delete NVRs and Cameras).
   - User account lifecycle management (Create, Modify, Unlock, Deactivate accounts).
   - System audit trail access and export directory authorization.
   - Network adapter and proxy binding configuration.
2. **Security Operator:**
   - Live camera view across all authorized camera groups.
   - PTZ steering control and preset navigation.
   - Historical playback review and incident export.
   - Prohibited from viewing or modifying device passwords or clearing logs.
3. **Viewer / Guest:**
   - Read-only live view of designated public channels.
   - Prohibited from PTZ operation, audio capture, two-way audio talk, and video export.

#### 2.2 Password Policy & Hashing
- **Hashing Algorithm:** BCrypt (`BCrypt.Net-Next`) with a work factor / cost parameter of `12`.
- **Salting:** Cryptographically secure random salt generated per user; embedded in the standard BCrypt Modular Crypt Format (MCF).
- **Complexity Requirements:**
  - Minimum length: 8 characters.
  - Character variety: At least 1 uppercase letter (`A-Z`), 1 lowercase letter (`a-z`), 1 numerical digit (`0-9`), and 1 special symbol (`!@#$%^&*()_+~|}{[]:;?><,./-=`).
- **Account Lockout Policy:**
  - Maximum consecutive failed login attempts: 5.
  - Lockout duration: 15 minutes or manual unlock by an Administrator.

---

### 3. Cryptographic Controls & Credential Protection

#### 3.1 Windows Data Protection API (DPAPI)
Device passwords (passwords for connected NVRs, DVRs, and IP cameras) must never be stored in plain text.
- **Implementation:** Windows `System.Security.Cryptography.ProtectedData.Protect` using `DataProtectionScope.CurrentUser` combined with an application-specific cryptographic entropy salt.
- **Key Storage:** The master cryptographic key is managed directly by the Windows Local Security Authority Subsystem Service (LSASS) backed by the user's Windows DPAPI master key, preventing offline exfiltration by unauthorized users.

#### 3.2 Transport Layer Security (Data in Transit)
- **Local Interprocess Communication:** `TvtBridge` is hard-bound to `IPAddress.Loopback` (`127.0.0.1`). Any request originating from an external IP or non-loopback network adapter is rejected immediately with HTTP 403 Forbidden.
- **Wide Area Network (WAN) & Cloud Relay:**
  - Mandatory TLS 1.3 / TLS 1.2 using modern cipher suites (`TLS_AES_256_GCM_SHA384`, `TLS_CHACHA20_POLY1305_SHA256`).
  - Cleartext HTTP transport (e.g. `http://...elb.amazonaws.com`) is deprecated and blocked in production builds. All endpoints must enforce HTTPS / WSS.

---

### 4. Data Sovereignty & MeitY Compliance (India)

Under the Ministry of Electronics and Information Technology (MeitY) guidelines for public procurement of CCTV and surveillance systems (Order No. 42(1)/2018-IPHW and related directives):
1. **Relay Server Sovereignty:** Surveillance video streams and control telemetry must not traverse foreign cloud servers or unverified foreign P2P relays.
2. **Remediation of Default P2P Relay:** The TVT default P2P server (`d2020.autonat.com`, Shenzhen, China) must be replaced with an indigenous Indian relay server located in MeitY-empanelled cloud data centers (e.g., AWS Mumbai `ap-south-1` or Indian Government NIC servers).
3. **Data Localization:** All video recordings, snapshots, and configuration metadata reside strictly on local storage or sovereign cloud servers within India.

---

### 5. Audit Logging and Accountability

- **Event Categories Logged:**
  - User authentication events (Success, Failure, Lockout, Logout).
  - Device configuration changes (Device Added, Modified, Deleted).
  - Video export activities (Channel, Timestamp range, Destination path, Operator ID).
  - PTZ commands and camera preset updates.
- **Log Integrity:** Local audit logs are written to an append-only file with file-system ACLs restricted to the Administrator and the VMS execution account.
- **Sanitization:** Log sanitizers ensure that passwords, session tokens, and cryptographic keys are never written to log files.

