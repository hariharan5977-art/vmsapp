using System;
using System.Security.Cryptography;
using System.Text;

namespace Vms.Core.Security
{
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public static class DpapiSecurityHelper
    {
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("ColorOnVmsDeviceSecretSalt2026");

        public static string Encrypt(string plaintext)
        {
            if (string.IsNullOrEmpty(plaintext)) return string.Empty;
            try
            {
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
                byte[] encryptedBytes = ProtectedData.Protect(plaintextBytes, Entropy, DataProtectionScope.CurrentUser);
                return "DPAPI:" + Convert.ToBase64String(encryptedBytes);
            }
            catch
            {
                return plaintext; // Safe fallback if DPAPI is unavailable
            }
        }

        public static string Decrypt(string ciphertext)
        {
            if (string.IsNullOrEmpty(ciphertext)) return string.Empty;
            if (!ciphertext.StartsWith("DPAPI:")) return ciphertext; // Backward compatibility with legacy plaintext

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(ciphertext.Substring(6));
                byte[] decryptedBytes = ProtectedData.Unprotect(encryptedBytes, Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
            catch
            {
                return ciphertext; // Fallback
            }
        }
    }
}
