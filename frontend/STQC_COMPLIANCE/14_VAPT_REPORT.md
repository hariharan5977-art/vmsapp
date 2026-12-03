# Vulnerability Assessment & Penetration Testing (VAPT) Report
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-VAPT-CO-VMS-14  
**Assessment Date:** November 3, 2026  
**Testing Framework:** CERT-In Guidelines for Desktop Application Security / OWASP Desktop Top 10 / CWE / CVSS v3.1  
**Target Platform:** Windows 10 / Windows 11 (x64)  

---

### 1. Executive Summary

A comprehensive Vulnerability Assessment and Penetration Testing (VAPT) audit was conducted on the COLOR ON PC Video Management System. Testing covered the WPF desktop presentation client (`Vms.Desktop.exe`), local bridge microservice (`TvtBridge.exe`), persistent storage mechanisms, network transmission protocols, and native C++ dynamic link libraries.

#### Assessment Metrics Summary
- **Total Security Findings Identified:** 6
- **Critical Severity:** 1
- **High Severity:** 2
- **Medium Severity:** 3
- **Low / Informational:** 0
- **Pre-Remediation Status:** CONDITIONALLY COMPLIANT (Requires mandatory remediation prior to official STQC lab submission)

---

### 2. Detailed Vulnerability Findings

#### VULN-01: Unencrypted Storage & API Exposure of Camera/NVR Passwords
- **Vulnerability ID:** VULN-01
- **CWE Identifier:** CWE-256 (Plaintext Storage of a Password) / CWE-312 (Cleartext Storage of Sensitive Information)
- **CVSS v3.1 Score:** **7.5** (`CVSS:3.1/AV:L/AC:L/PR:L/UI:N/S:U/C:H/I:H/A:N` - High)
- **Vulnerable Component:** `TvtBridge\Services\DeviceManager.cs` (line 119) and `TvtBridge\Models\DeviceConfig.cs`
- **Description:** Device credentials (IP camera and NVR administrator passwords) are serialized into `%ProgramData%\ColorOnVms\devices.json` in cleartext ASCII. Furthermore, when `Vms.Desktop` issues a `GET http://127.0.0.1:5001/api/device/list`, the response payload contains the plain text `password` field for all registered devices.
- **Security Impact:** Any low-privileged user or process running on the workstation can inspect `devices.json` or query the loopback REST API to steal the administrative credentials of every surveillance device on the enterprise network.
- **Remediation Action:**
  1. Encrypt device passwords using Windows DPAPI (`ProtectedData.Protect`) with `DataProtectionScope.CurrentUser` before writing to `devices.json`.
  2. In `DeviceManager.cs` and `DeviceController.cs`, sanitize API responses by omitting the password field or replacing it with a masked value (`******`).

#### VULN-02: Cleartext Network Transmission of Cloud Telemetry & Events
- **Vulnerability ID:** VULN-02
- **CWE Identifier:** CWE-319 (Cleartext Transmission of Sensitive Information)
- **CVSS v3.1 Score:** **7.4** (`CVSS:3.1/AV:N/AC:H/PR:N/UI:N/S:U/C:H/I:H/A:N` - High)
- **Vulnerable Component:** `Vms.Desktop\Services\ApiService.cs` (lines 30-31)
- **Description:** WAN telemetry, event hubs, and signaling endpoints are hardcoded using unencrypted HTTP:
  `http://vms-alb-106034903.ap-south-1.elb.amazonaws.com/wan/` and `http://.../hubs/events`.
- **Security Impact:** An adversary on the WAN network path (ISP, hotel Wi-Fi, malicious router) can perform Man-in-the-Middle (MITM) attacks, intercepting surveillance events, camera metadata, and injecting spoofed alarm notifications.
- **Remediation Action:** Enforce TLS 1.3 / HTTPS and WSS protocols:
  `https://vms-alb-106034903.ap-south-1.elb.amazonaws.com/wan/` and `wss://.../hubs/events`.

#### VULN-03: Hardcoded Default Credentials & Mock Authentication Backdoor
- **Vulnerability ID:** VULN-03
- **CWE Identifier:** CWE-798 (Use of Hard-coded Credentials) / CWE-1188 (Insecure Default Initialization of Resource)
- **CVSS v3.1 Score:** **6.8** (`CVSS:3.1/AV:L/AC:L/PR:N/UI:N/S:U/C:H/I:H/A:N` - Medium)
- **Vulnerable Component:** `Vms.Desktop\ViewModels\LoginViewModel.cs` (lines 16-17) and `MockAuthenticationService.cs`
- **Description:** `LoginViewModel` pre-initializes credentials `Username = "admin"` and `Password = "admin123"`. Additionally, `MockAuthenticationService` accepts hardcoded credentials and bypasses database verification.
- **Security Impact:** Inattentive operators may deploy the application with default credentials, allowing unauthorized console access.
- **Remediation Action:** Remove pre-populated credentials in release builds and eliminate `MockAuthenticationService` from production compilation targets.

#### VULN-04: Lack of Account Lockout & Brute-Force Rate Limiting
- **Vulnerability ID:** VULN-04
- **CWE Identifier:** CWE-307 (Improper Restriction of Excessive Authentication Attempts)
- **CVSS v3.1 Score:** **5.3** (`CVSS:3.1/AV:L/AC:L/PR:N/UI:N/S:U/C:L/I:L/A:N` - Medium)
- **Vulnerable Component:** `TvtBridge\Services\MongoUserManager.cs` and `Vms.Desktop\Services\AuthenticationService.cs`
- **Description:** The authentication service performs BCrypt verification but does not maintain a failed attempt counter. An automated script can execute thousands of password guesses against the local database.
- **Security Impact:** Weak or short user passwords can be compromised via local dictionary attacks.
- **Remediation Action:** Implement an account lockout policy that locks user accounts for 15 minutes after 5 consecutive failed attempts.

#### VULN-05: Known Vulnerabilities in Third-Party Package `SixLabors.ImageSharp`
- **Vulnerability ID:** VULN-05
- **CWE Identifier:** CWE-1395 (Dependency on Vulnerable Third-Party Component)
- **CVSS v3.1 Score:** **6.5** (`CVSS:3.1/AV:N/AC:L/PR:N/UI:R/S:U/C:N/I:N/A:H` - Medium)
- **Vulnerable Component:** `TvtBridge.csproj` (`SixLabors.ImageSharp` version 3.1.10)
- **Description:** ImageSharp 3.1.10 contains known vulnerabilities: GHSA-j9gm-c75j-xc9q (Out-of-bounds Read in WebP/GIF decoder), GHSA-jjfr-hcj7-qf5w, GHSA-v76p-62qx-wwq2.
- **Security Impact:** Specially crafted snapshot or camera thumbnail files could trigger a Denial of Service (crash) in `TvtBridge`.
- **Remediation Action:** Upgrade `SixLabors.ImageSharp` to version 3.1.11+ or replace with native Windows `System.Windows.Media.Imaging` encoders.

#### VULN-06: Non-Sovereign Foreign P2P NAT Server Default
- **Vulnerability ID:** VULN-06
- **CWE Identifier:** CWE-345 (Insufficient Verification of Data Authenticity) / MeitY Public Procurement Violation
- **CVSS v3.1 Score:** **6.8** (`CVSS:3.1/AV:N/AC:L/PR:N/UI:N/S:C/C:H/I:N/A:N` - Medium)
- **Vulnerable Component:** `Vms.SdkAdapter\Services\TvtDeviceService.cs` (line 40)
- **Description:** SDK initialization hardcodes `DevSdkHelper.NET_SDK_SetNat2Addr("d2020.autonat.com", 7968)`. The domain `d2020.autonat.com` resolves to IP infrastructure located in Shenzhen, People's Republic of China.
- **Security Impact:** Transmitting surveillance signaling and P2P connection tokens through foreign cloud servers violates Indian Government MeitY surveillance public procurement mandates.
- **Remediation Action:** Reconfigure the P2P NAT address to an in-country Indian server located in AWS Mumbai (`ap-south-1`) or state-approved data centers.

