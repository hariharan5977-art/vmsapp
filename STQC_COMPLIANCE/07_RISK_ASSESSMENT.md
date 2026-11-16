# Information Security Risk Assessment
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-RSK-CO-VMS-07  
**Version:** 1.0  
**Methodology:** ISO/IEC 27005 / NIST SP 800-30 Risk Assessment Standard  

---

### 1. Risk Evaluation Matrix

Risk scores are evaluated on a 5x5 matrix where **Risk Score = Likelihood (1-5) x Impact (1-5)**.

| Likelihood \ Impact | 1 - Negligible | 2 - Minor | 3 - Moderate | 4 - Major | 5 - Catastrophic |
|---|---|---|---|---|---|
| **5 - Almost Certain** | 5 (Low) | 10 (Medium) | 15 (High) | 20 (Critical) | 25 (Critical) |
| **4 - Likely** | 4 (Low) | 8 (Medium) | 12 (Medium) | 16 (High) | 20 (Critical) |
| **3 - Possible** | 3 (Low) | 6 (Low) | 9 (Medium) | 12 (Medium) | 15 (High) |
| **2 - Unlikely** | 2 (Low) | 4 (Low) | 6 (Low) | 8 (Medium) | 10 (Medium) |
| **1 - Rare** | 1 (Low) | 2 (Low) | 3 (Low) | 4 (Low) | 5 (Low) |

- **Critical (20 - 25):** Immediate blocking issue for STQC certification. Must be remediated before submission.
- **High (15 - 19):** High priority vulnerability requiring architectural remediation.
- **Medium (8 - 14):** Security enhancement required during standard release cycle.
- **Low (1 - 7):** Operational or residual risk acceptable with formal sign-off.

---

### 2. Comprehensive Risk Register

| Risk ID | Vulnerability / Threat Description | Likelihood (1-5) | Impact (1-5) | Risk Score | Initial Severity | Risk Treatment Strategy | Post-Remediation Score |
|---|---|---|---|---|---|---|---|
| **RSK-01** | **Cleartext Device Credentials:** Camera/NVR passwords stored in plaintext in `devices.json` and returned via `GET /api/device/list`. | 4 | 5 | **20** | **CRITICAL** | Remediate: Encrypt passwords using Windows DPAPI (`DataProtectionScope.CurrentUser`) and mask passwords (`******`) in API responses. | 4 (Low) |
| **RSK-02** | **Unencrypted WAN Transport:** Plaintext HTTP endpoint hardcoded in `ApiService.cs` (`http://vms-alb-106034903.ap-south-1.elb.amazonaws.com`). | 4 | 4 | **16** | **HIGH** | Remediate: Enforce HTTPS / TLS 1.3 with valid TLS certificate and HSTS headers. | 4 (Low) |
| **RSK-03** | **Foreign P2P Relay Default:** Hardcoded `d2020.autonat.com` (Shenzhen) violates MeitY surveillance data sovereignty public procurement rules. | 3 | 5 | **15** | **HIGH** | Remediate: Configure P2P NAT server to use Indian sovereign cloud infrastructure (Mumbai `ap-south-1`). | 5 (Low) |
| **RSK-04** | **Hardcoded Default Credentials:** `LoginViewModel.cs` pre-populates `admin` / `admin123` and `MockAuthenticationService` accepts fixed credentials. | 3 | 5 | **15** | **HIGH** | Remediate: Remove default password fields, deprecate mock service in production, mandate first-time password setup. | 3 (Low) |
| **RSK-05** | **Missing Account Lockout:** Neither `MongoUserManager` nor `UserController` tracks failed attempts; susceptible to brute-force attacks. | 4 | 3 | **12** | **MEDIUM** | Remediate: Implement sliding lockout after 5 consecutive failed attempts with 15-minute cooldown. | 3 (Low) |
| **RSK-06** | **Vulnerable Third-Party NuGet Package:** `SixLabors.ImageSharp` 3.1.10 has known CVEs (GHSA-j9gm-c75j-xc9q, GHSA-jjfr-hcj7-qf5w). | 3 | 4 | **12** | **MEDIUM** | Remediate: Upgrade `SixLabors.ImageSharp` to patched version (3.1.11+) or migrate image processing to native Windows WPF codecs. | 3 (Low) |
| **RSK-07** | **Unsigned Native DLLs:** Native TVT C++ DLLs lack Authenticode digital signatures, exposing VMS to DLL hijacking. | 2 | 4 | **8** | **MEDIUM** | Remediate: Digitally sign all distributed DLLs and executables with an EV Code Signing certificate. | 2 (Low) |
| **RSK-08** | **Delegate Garbage Collection Crash:** Native TVT streaming callbacks collected by GC causing runtime crash. | 2 | 4 | **8** | **MEDIUM** | Remediate: Pin callback delegates using static concurrent dictionaries until stream teardown is complete. | 2 (Low) |

---

### 3. Risk Treatment and STQC Readiness Conclusion

With RSK-01 through RSK-04 prioritized for immediate code remediation, the composite security posture transitions from **UNACCEPTABLE (Critical Findings Present)** to **ACCEPTABLE FOR OFFICIAL STQC LAB TESTING**.

