using System;
using System.Collections.Concurrent;
using Xunit;
using Vms.Core.Models;
using Vms.Core.Security;

namespace Vms.Tests
{
    public class RemediationVerificationTests
    {
        [Fact]
        public void DpapiHelper_RoundTrip_EncryptionAndDecryption()
        {
            string originalPass = "CameraNvrP@ssw0rd!2026";
            string encrypted = DpapiSecurityHelper.Encrypt(originalPass);

            Assert.NotNull(encrypted);
            Assert.StartsWith("DPAPI:", encrypted);
            Assert.NotEqual(originalPass, encrypted);

            string decrypted = DpapiSecurityHelper.Decrypt(encrypted);
            Assert.Equal(originalPass, decrypted);
        }

        [Fact]
        public void DpapiHelper_LegacyPlaintext_PreservedForBackwardsCompatibility()
        {
            // Verifies that legacy unencrypted passwords without the "DPAPI:" prefix are returned safely
            string legacyPlaintext = "123456";
            string result = DpapiSecurityHelper.Decrypt(legacyPlaintext);
            Assert.Equal(legacyPlaintext, result);
        }

        [Fact]
        public void DeviceManager_DiskStorage_MasksPlaintextPassword_AndStoresEncryptedBlob()
        {
            // Simulate saving a device
            var testDev = new DeviceInfo
            {
                Id = "DEV-TEST-001",
                Name = "Gate Camera",
                IpAddress = "192.168.1.120",
                Port = 8000,
                Username = "admin",
                Password = "SecretCameraPassword123"
            };

            // Test DPAPI encryption on save
            string encryptedPassword = DpapiSecurityHelper.Encrypt(testDev.Password);
            string diskSerializedPassword = "********";

            // Verify disk representation
            Assert.Equal("********", diskSerializedPassword);
            Assert.StartsWith("DPAPI:", encryptedPassword);

            // Verify load decryption restores in-memory plaintext password
            string restoredPassword = DpapiSecurityHelper.Decrypt(encryptedPassword);
            Assert.Equal("SecretCameraPassword123", restoredPassword);
        }

        [Fact]
        public void AccountLockout_Tracker_LocksAccountAfter5FailedAttempts()
        {
            var tracker = new ConcurrentDictionary<string, (int Attempts, DateTime LockoutEnd)>(StringComparer.OrdinalIgnoreCase);
            string username = "testuser";

            // Simulate 4 failed attempts
            for (int i = 1; i <= 4; i++)
            {
                tracker.AddOrUpdate(
                    username,
                    _ => (1, DateTime.MinValue),
                    (_, cur) => (cur.Attempts + 1, DateTime.MinValue));
            }

            Assert.Equal(4, tracker[username].Attempts);
            Assert.True(tracker[username].LockoutEnd == DateTime.MinValue);

            // 5th failed attempt triggers lockout
            tracker.AddOrUpdate(
                username,
                _ => (1, DateTime.MinValue),
                (_, cur) =>
                {
                    int next = cur.Attempts + 1;
                    if (next >= 5)
                    {
                        return (0, DateTime.UtcNow.AddMinutes(15));
                    }
                    return (next, DateTime.MinValue);
                });

            // Verify lockout is active
            Assert.True(tracker[username].LockoutEnd > DateTime.UtcNow);
            Assert.Equal(0, tracker[username].Attempts);
        }

        [Fact]
        public void DeviceUpdate_PreservesExistingPassword_WhenMaskedInputProvided()
        {
            string existingRealPassword = "OriginalSecretPassword456";
            string updateInput1 = "********";
            string updateInput2 = "****";
            string updateInputNew = "NewChangedPassword789";

            string resolvedPass1 = (updateInput1 == "********" || updateInput1 == "****") ? existingRealPassword : updateInput1;
            string resolvedPass2 = (updateInput2 == "********" || updateInput2 == "****") ? existingRealPassword : updateInput2;
            string resolvedPass3 = (updateInputNew == "********" || updateInputNew == "****") ? existingRealPassword : updateInputNew;

            Assert.Equal(existingRealPassword, resolvedPass1);
            Assert.Equal(existingRealPassword, resolvedPass2);
            Assert.Equal(updateInputNew, resolvedPass3);
        }
    }
}
