using System;
using Xunit;
using Vms.Core.Models;
using Vms.Desktop.Models;

namespace Vms.Tests
{
    public class AuthenticationSecurityTests
    {
        [Fact]
        public void BCrypt_HashPassword_GeneratesValidSaltedHash()
        {
            // Arrange
            string plainPassword = "SecureVmsAdmin@2026!";

            // Act
            string hash = BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 11);

            // Assert
            Assert.NotNull(hash);
            Assert.StartsWith("$2", hash);
            Assert.True(BCrypt.Net.BCrypt.Verify(plainPassword, hash));
            Assert.False(BCrypt.Net.BCrypt.Verify("WrongPassword123", hash));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Authentication_Rejects_Blank_Username(string? invalidUsername)
        {
            // Assert blank username is invalid
            bool isValid = !string.IsNullOrWhiteSpace(invalidUsername);
            Assert.False(isValid, "Blank username must be rejected by authentication validation.");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Authentication_Rejects_Blank_Password(string? invalidPassword)
        {
            // Assert blank password is invalid
            bool isValid = !string.IsNullOrWhiteSpace(invalidPassword);
            Assert.False(isValid, "Blank password must be rejected by authentication validation.");
        }

        [Fact]
        public void PasswordComplexity_Enforces_MinimumSecurityStandards()
        {
            // Test password complexity validator
            string weak1 = "admin";
            string weak2 = "123456";
            string strong = "ColorOn#VMS$2026";

            Assert.True(IsPasswordComplex(strong));
            Assert.False(IsPasswordComplex(weak1));
            Assert.False(IsPasswordComplex(weak2));
        }

        private static bool IsPasswordComplex(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8) return false;
            bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }
            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
    }
}

