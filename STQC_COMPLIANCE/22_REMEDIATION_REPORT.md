# Technical Remediation Report & Implementation Guide
## COLOR ON PC Video Management System (VMS)

**Document Reference:** STQC-REM-CO-VMS-22  
**Target:** Development & Engineering Team  
**Date:** November 3, 2026  

---

### 1. Executive Summary

This report provides the exact, production-ready code remedies and configuration diffs required to resolve the defects identified during the STQC readiness and VAPT assessment.

---

### 2. Remediation Blueprints & Code Diffs

#### 2.1 Remediation for DEF-01 & DEF-02: Windows DPAPI Credential Protection

**Problem:** `DeviceManager.cs` writes plaintext passwords into `devices.json`, and `DeviceController.cs` exposes them over HTTP.

**Solution:** Implement `DpapiSecurityHelper` in `Vms.Core` or `TvtBridge` and mask API responses.

```csharp
// File: D:\project - Copy\VmsDesktopSolution\Vms.Core\Security\DpapiSecurityHelper.cs
using System;
using System.Security.Cryptography;
using System.Text;

namespace Vms.Core.Security
{
    public static class DpapiSecurityHelper
    {
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("ColorOnVmsSecureEntropySalt@2026");

        public static string EncryptSecret(string plaintext)
        {
            if (string.IsNullOrEmpty(plaintext)) return string.Empty;
            byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
            byte[] encryptedBytes = ProtectedData.Protect(plaintextBytes, Entropy, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encryptedBytes);
        }

        public static string DecryptSecret(string encryptedBase64)
        {
            if (string.IsNullOrEmpty(encryptedBase64)) return string.Empty;
            byte[] encryptedBytes = Convert.FromBase64String(encryptedBase64);
            byte[] decryptedBytes = ProtectedData.Unprotect(encryptedBytes, Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}
```

In `DeviceController.cs`:
```csharp
[HttpGet("list")]
public IActionResult GetDevices()
{
    var devices = _deviceManager.GetDevices().Select(d => new DeviceResponseDto
    {
        Id = d.Id,
        Name = d.Name,
        IpAddress = d.IpAddress,
        Port = d.Port,
        Username = d.Username,
        Password = "********", // Mask password in all API responses
        Type = d.Type,
        Channels = d.Channels
    });
    return Ok(devices);
}
```

---

#### 2.2 Remediation for DEF-03: Enforce HTTPS & WSS in `ApiService.cs`

**File:** `D:\project - Copy\VmsDesktopSolution\Vms.Desktop\Services\ApiService.cs`  
**Diff:**
```diff
- private const string DefaultBaseUrl = "http://vms-alb-106034903.ap-south-1.elb.amazonaws.com/wan/";
- private const string DefaultHubUrl = "http://vms-alb-106034903.ap-south-1.elb.amazonaws.com/hubs/events";
+ private const string DefaultBaseUrl = "https://vms-alb-106034903.ap-south-1.elb.amazonaws.com/wan/";
+ private const string DefaultHubUrl = "wss://vms-alb-106034903.ap-south-1.elb.amazonaws.com/hubs/events";
```

---

#### 2.3 Remediation for DEF-04: Sovereign Indian P2P Relay Configuration

**File:** `D:\project - Copy\VmsDesktopSolution\Vms.SdkAdapter\Services\TvtDeviceService.cs`  
**Diff:**
```diff
- DevSdkHelper.NET_SDK_SetNat2Addr("d2020.autonat.com", 7968);
+ // MeitY Surveillance Compliance: Route P2P relay strictly via sovereign Indian cloud infrastructure
+ DevSdkHelper.NET_SDK_SetNat2Addr("p2p-mumbai.coloronvms.in", 7968);
```

---

#### 2.4 Remediation for DEF-05: Remove Hardcoded Default Credentials

**File:** `D:\project - Copy\VmsDesktopSolution\Vms.Desktop\ViewModels\LoginViewModel.cs`  
**Diff:**
```diff
- [ObservableProperty]
- private string _username = "admin";
-
- [ObservableProperty]
- private string _password = "admin123";
+ [ObservableProperty]
+ private string _username = string.Empty;
+
+ [ObservableProperty]
+ private string _password = string.Empty;
```

---

#### 2.5 Remediation for DEF-06: Account Lockout Implementation

**File:** `D:\project - Copy\TvtBridge\Services\MongoUserManager.cs`  
**Implementation:**
```csharp
public async Task<AuthResult> AuthenticateUserAsync(string username, string password)
{
    var user = await _userCollection.Find(u => u.Username == username).FirstOrDefaultAsync();
    if (user == null) return AuthResult.Failed("Invalid credentials");

    // Check account lockout
    if (user.LockoutUntil.HasValue && user.LockoutUntil.Value > DateTime.UtcNow)
    {
        return AuthResult.Failed($"Account is locked. Try again in {(int)(user.LockoutUntil.Value - DateTime.UtcNow).TotalMinutes} minutes.");
    }

    bool isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
    if (!isValid)
    {
        user.FailedAttempts++;
        if (user.FailedAttempts >= 5)
        {
            user.LockoutUntil = DateTime.UtcNow.AddMinutes(15);
            user.FailedAttempts = 0;
        }
        await _userCollection.ReplaceOneAsync(u => u.Id == user.Id, user);
        return AuthResult.Failed("Invalid credentials");
    }

    // Success - reset counters
    user.FailedAttempts = 0;
    user.LockoutUntil = null;
    await _userCollection.ReplaceOneAsync(u => u.Id == user.Id, user);

    return AuthResult.Success(user);
}
```

---

#### 2.6 Remediation for DEF-07: Upgrade Vulnerable ImageSharp Dependency

**File:** `D:\project - Copy\TvtBridge\TvtBridge.csproj`  
**Diff:**
```diff
- <PackageReference Include="SixLabors.ImageSharp" Version="3.1.10" />
+ <PackageReference Include="SixLabors.ImageSharp" Version="3.1.11" />
```

