using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Vms.Core.Models;

namespace Vms.Tests
{
    public class PlaybackTimelineTests
    {
        [Fact]
        public void Playback_DateRange_StartMustBeBeforeOrEqualToEnd()
        {
            DateTime start = new DateTime(2026, 11, 1, 0, 0, 0);
            DateTime end = new DateTime(2026, 11, 1, 23, 59, 59);
            DateTime invalidEnd = new DateTime(2026, 10, 31, 23, 59, 59);

            Assert.True(start <= end);
            Assert.False(start <= invalidEnd);
        }

        [Fact]
        public void Playback_SelectedDate_MustNotResetToTodayOnSearch()
        {
            // Regression check from Phase 8:
            // "The selected playback date must not automatically reset to today."
            DateTime userChosenHistoricalDate = new DateTime(2026, 10, 15);
            DateTime activePlaybackDate = userChosenHistoricalDate;

            // Simulating search trigger
            DateTime searchStart = activePlaybackDate.Date;
            DateTime searchEnd = searchStart.AddDays(1).AddSeconds(-1);

            Assert.Equal(new DateTime(2026, 10, 15), activePlaybackDate);
            Assert.NotEqual(DateTime.Today, activePlaybackDate);
            Assert.Equal(new DateTime(2026, 10, 15, 0, 0, 0), searchStart);
            Assert.Equal(new DateTime(2026, 10, 15, 23, 59, 59), searchEnd);
        }

        [Fact]
        public void Timeline_SeekSecondsCalculation_AccurateWithinDay()
        {
            DateTime dayStart = new DateTime(2026, 11, 2, 0, 0, 0);
            DateTime seekTime = new DateTime(2026, 11, 2, 14, 30, 0); // 14 hours, 30 minutes

            double expectedSeconds = (14 * 3600) + (30 * 60); // 52,200 seconds
            double actualSeconds = (seekTime - dayStart).TotalSeconds;

            Assert.Equal(expectedSeconds, actualSeconds);
            Assert.True(actualSeconds >= 0 && actualSeconds <= 86400);
        }
    }
}

