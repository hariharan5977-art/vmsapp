# Security Maintenance & Patch Management Policy
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-MNT-CO-VMS-18  
**Version:** 1.0  
**Policy Owner:** Chief Information Security Officer / Lead Systems Architect  
**Review Frequency:** Annual or upon major release  

---

### 1. Purpose and Scope

This policy defines the procedures for ongoing vulnerability management, patch deployment, third-party dependency updates, cryptographic key rotation, and disaster recovery for the **COLOR ON PC Video Management System (VMS)** throughout its operational lifecycle.

---

### 2. Vulnerability Management & Patch Deployment SLAs

When security vulnerabilities are discovered through internal audits, automated dependency scanning, or external security advisories (e.g. CERT-In advisories, NVD, GitHub Dependabot), patches must be released according to the following Service Level Agreements (SLAs):

| Severity Level | CVSS v3.1 Range | Remediation & Patch Release SLA | Interim Mitigation Requirement |
|---|---|---|---|
| **CRITICAL** | 9.0 - 10.0 | **Within 7 Calendar Days** | Network isolation / Immediate configuration mitigation within 24 hours |
| **HIGH** | 7.0 - 8.9 | **Within 14 Calendar Days** | Access control restrictions / Firewall rules within 48 hours |
| **MEDIUM** | 4.0 - 6.9 | **Within 30 Calendar Days** | Included in next scheduled maintenance release |
| **LOW** | 0.1 - 3.9 | **Within 90 Calendar Days** | Evaluated during standard release cycle |

---

### 3. Third-Party Dependency & Native SDK Maintenance

#### 3.1 Managed Dependencies (NuGet Packages)
- The engineering team executes weekly automated scans using `dotnet list package --vulnerable` and Snyk/Trivy.
- Packages with identified moderate or high vulnerabilities (such as `SixLabors.ImageSharp`) must be upgraded to the latest vendor patch or replaced with hardened built-in .NET alternatives.

#### 3.2 Native SDK Maintenance (`DVR_NET_SDK.dll`)
- Closed-source vendor DLLs from TVT Security Co., Ltd. are tracked by build version and SHA-256 hash.
- Updated SDK releases from TVT must undergo sandbox validation, regression testing in `Vms.Tests`, and Authenticode signature verification before deployment into production installer bundles.

---

### 4. Code Signing & Cryptographic Hygiene

1. **Digital Signatures:** All production executables (`Vms.Desktop.exe`, `TvtBridge.exe`) and native DLLs must be digitally signed with a FIPS 140-2 Level 2 validated Extended Validation (EV) Code Signing Certificate.
2. **Timestamping:** Signatures must include a trusted RFC 3161 cryptographic timestamp to guarantee validity beyond certificate expiration.
3. **Private Key Protection:** Code signing private keys must reside strictly on hardware security modules (HSM) or secure Azure Key Vault / AWS KMS enclaves.

---

### 5. Data Destruction & End-of-Life Disposal

When decommissioning surveillance workstations or retiring storage volumes containing local video caches:
- Storage media must be sanitized in accordance with **NIST SP 800-88 Rev. 1 (Guidelines for Media Sanitization)** using Cryptographic Erase or multi-pass physical overwrite.
- Local configuration databases (`devices.enc`, `users.db`) must be securely purged using Windows secure deletion utilities.

