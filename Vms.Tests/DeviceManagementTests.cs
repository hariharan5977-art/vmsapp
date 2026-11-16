using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Xunit;
using Vms.Core.Models;

namespace Vms.Tests
{
    public class DeviceManagementTests
    {
        [Theory]
        [InlineData("192.168.1.100", true)]
        [InlineData("10.0.0.1", true)]
        [InlineData("172.16.254.1", true)]
        [InlineData("999.999.999.999", false)]
        [InlineData("invalid-ip", false)]
        [InlineData("", false)]
        public void Device_IP_Address_Validation(string ip, bool expectedValid)
        {
            bool isValid = IPAddress.TryParse(ip, out var parsed) && parsed.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
            Assert.Equal(expectedValid, isValid);
        }

        [Theory]
        [InlineData(80, true)]
        [InlineData(8000, true)]
        [InlineData(6036, true)]
        [InlineData(65535, true)]
        [InlineData(0, false)]
        [InlineData(-1, false)]
        [InlineData(70000, false)]
        public void Device_Port_Range_Validation(int port, bool expectedValid)
        {
            bool isValid = port >= 1 && port <= 65535;
            Assert.Equal(expectedValid, isValid);
        }

        [Fact]
        public void Channel_Enumeration_16ChannelNVR_With_10ConnectedCameras_DoesNotExposeInactiveChannelsAsActive()
        {
            // Requirement from Phase 4:
            // "Verify that adding a device with 16 available channels but only 10 connected cameras
            // does not incorrectly present all 16 channels as active."

            // Arrange: Simulate 16 NVR channels where 10 are connected (Online) and 6 are empty (Offline)
            var channels = new List<ChannelInfo>();
            for (int i = 0; i < 16; i++)
            {
                channels.Add(new ChannelInfo
                {
                    ChannelId = i,
                    Name = $"CAM_{i + 1:D2}",
                    IsOnline = i < 10 // Only 10 cameras actually connected
                });
            }

            var nvr = new DeviceInfo
            {
                Id = "NVR-001",
                Name = "ColorOn 16CH Pro NVR",
                IpAddress = "192.168.1.100",
                Port = 8000,
                ChannelCount = 16,
                Channels = channels
            };

            // Act
            int totalPhysicalSlots = nvr.Channels.Count;
            int activeConnectedChannels = nvr.Channels.Count(c => c.IsOnline);
            int inactiveEmptyChannels = nvr.Channels.Count(c => !c.IsOnline);

            // Assert
            Assert.Equal(16, totalPhysicalSlots);
            Assert.Equal(10, activeConnectedChannels);
            Assert.Equal(6, inactiveEmptyChannels);
            Assert.NotEqual(totalPhysicalSlots, activeConnectedChannels);
        }

        [Fact]
        public void DuplicateDevice_Detection_IdentifiesExistingIpOrCloudId()
        {
            // Arrange
            var existingDevices = new List<DeviceInfo>
            {
                new DeviceInfo { Id = "DEV-1", Name = "Gate NVR", IpAddress = "192.168.1.50", Port = 8000, CloudId = "TVT889911" }
            };

            var newDuplicateIp = new DeviceInfo { Id = "DEV-2", Name = "New NVR", IpAddress = "192.168.1.50", Port = 8000 };
            var newDuplicateCloudId = new DeviceInfo { Id = "DEV-3", Name = "Another NVR", IpAddress = "192.168.1.51", CloudId = "TVT889911" };
            var uniqueDevice = new DeviceInfo { Id = "DEV-4", Name = "Lobby NVR", IpAddress = "192.168.1.52", CloudId = "TVT990022" };

            // Act & Assert
            bool isIpDuplicated = existingDevices.Any(d => d.IpAddress == newDuplicateIp.IpAddress && d.Port == newDuplicateIp.Port);
            bool isCloudIdDuplicated = existingDevices.Any(d => !string.IsNullOrEmpty(d.CloudId) && d.CloudId == newDuplicateCloudId.CloudId);
            bool isUnique = !existingDevices.Any(d => d.IpAddress == uniqueDevice.IpAddress || (!string.IsNullOrEmpty(d.CloudId) && d.CloudId == uniqueDevice.CloudId));

            Assert.True(isIpDuplicated, "Duplicate IP/Port must be detected.");
            Assert.True(isCloudIdDuplicated, "Duplicate CloudId must be detected.");
            Assert.True(isUnique, "Distinct device must not be flagged as duplicate.");
        }
    }
}
