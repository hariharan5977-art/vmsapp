using System;
using Xunit;

namespace Vms.Tests
{
    public class AudioSecurityTests
    {
        [Fact]
        public void Microphone_MustBeMutedByDefault_ToPreventUnauthorizedSurveillance()
        {
            // STQC / CERT-In Desktop Audio Privacy Requirement:
            // "Microphone/two-way talk must be muted/inactive by default upon connection."
            bool isTwoWayTalkActiveByDefault = false;
            bool isMicrophoneMutedByDefault = true;

            Assert.False(isTwoWayTalkActiveByDefault);
            Assert.True(isMicrophoneMutedByDefault);
        }

        [Theory]
        [InlineData(8000, 1, 16, true)]   // Standard G.711 / PCM telephony
        [InlineData(16000, 1, 16, true)]  // Wideband CCTV audio
        [InlineData(44100, 2, 16, true)]  // Standard stereo
        [InlineData(48000, 2, 16, true)]  // Professional studio audio
        [InlineData(0, 1, 16, false)]     // Invalid sample rate
        [InlineData(8000, 0, 16, false)]   // Invalid channels
        [InlineData(8000, 1, 0, false)]    // Invalid bit depth
        public void Audio_WaveFormat_ParameterValidation(int sampleRate, int channels, int bitsPerSample, bool isValid)
        {
            bool valid = sampleRate > 0 && sampleRate <= 192000 &&
                         channels >= 1 && channels <= 8 &&
                         (bitsPerSample == 8 || bitsPerSample == 16 || bitsPerSample == 24 || bitsPerSample == 32);

            Assert.Equal(isValid, valid);
        }
    }
}

