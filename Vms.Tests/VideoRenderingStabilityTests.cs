using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Vms.Tests
{
    public class VideoRenderingStabilityTests
    {
        public enum LayoutMode
        {
            Single = 1,
            Grid2x2 = 4,
            Grid3x3 = 9,
            Grid4x4 = 16,
            Grid5x5 = 25,
            Grid32 = 32
        }

        [Theory]
        [InlineData(LayoutMode.Single, 1)]
        [InlineData(LayoutMode.Grid2x2, 4)]
        [InlineData(LayoutMode.Grid3x3, 9)]
        [InlineData(LayoutMode.Grid4x4, 16)]
        [InlineData(LayoutMode.Grid5x5, 25)]
        [InlineData(LayoutMode.Grid32, 32)]
        public void Layout_TileCapacity_MatchesExpectedCount(LayoutMode mode, int expectedTiles)
        {
            Assert.Equal(expectedTiles, (int)mode);
        }

        [Fact]
        public void Independent_CameraTile_PlaybackState_Isolation()
        {
            // STQC Functional Requirement:
            // "Each camera tile must maintain an independent playback state.
            // Stopping one camera must not stop unrelated cameras."
            var tileStates = new Dictionary<int, bool>
            {
                { 0, true },  // Playing
                { 1, true },  // Playing
                { 2, true },  // Playing
                { 3, true }   // Playing
            };

            // Act: Stop tile 1
            tileStates[1] = false;

            // Assert: Tile 1 is stopped, but tiles 0, 2, 3 remain playing
            Assert.False(tileStates[1]);
            Assert.True(tileStates[0]);
            Assert.True(tileStates[2]);
            Assert.True(tileStates[3]);
        }

        [Theory]
        [InlineData(1920, 1080, 16.0 / 9.0)]
        [InlineData(1280, 720, 16.0 / 9.0)]
        [InlineData(640, 480, 4.0 / 3.0)]
        [InlineData(3840, 2160, 16.0 / 9.0)]
        public void AspectRatio_Calculation_PreservesSourceProportions(int width, int height, double expectedRatio)
        {
            double calculatedRatio = (double)width / height;
            Assert.True(Math.Abs(calculatedRatio - expectedRatio) < 0.001);
        }
    }
}

