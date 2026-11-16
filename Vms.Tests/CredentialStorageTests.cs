using System;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace Vms.Tests
{
    public class CredentialStorageTests
    {
        [Fact]
        public void Windows_DPAPI_DataProtection_RoundTrip_EncryptsAndDecrypts()
        {
            // Verifies that Windows DPAPI (ProtectedData) can securely protect device credentials
            // without storing them as cleartext strings in local JSON config files
            string cleartextPassword = "SuperSecretCameraPassword!2026#";
            byte[] entropy = Encoding.UTF8.GetBytes("ColorOnVmsEntropySalt");

            byte[] plaintextBytes = Encoding.UTF8.GetBytes(cleartextPassword);
            
            // Encrypt using CurrentUser scope
            byte[] encryptedBytes = ProtectedData.Protect(
                plaintextBytes,
                entropy,
                DataProtectionScope.CurrentUser);

            Assert.NotNull(encryptedBytes);
            Assert.NotEqual(plaintextBytes, encryptedBytes);

            // Decrypt
            byte[] decryptedBytes = ProtectedData.Unprotect(
                encryptedBytes,
                entropy,
                DataProtectionScope.CurrentUser);

            string recoveredPassword = Encoding.UTF8.GetString(decryptedBytes);
            Assert.Equal(cleartextPassword, recoveredPassword);
        }

        [Theory]
        [InlineData("{\"password\": \"admin123\"}", true)]
        [InlineData("{\"devicePassword\": \"123456\"}", true)]
        [InlineData("{\"encryptedSecret\": \"AQAAANCMnd8BFdERjHoAwE...\"}", false)]
        public void Cleartext_Password_Pattern_Detection(string jsonPayload, bool hasExposedCleartext)
        {
            // Evaluates configuration payloads for unencrypted credential leakage
            bool detectedCleartext = jsonPayload.Contains("\"password\":") || jsonPayload.Contains("\"devicePassword\":");
            Assert.Equal(hasExposedCleartext, detectedCleartext);
        }
    }
}

