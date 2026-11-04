using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Expanded-window placement persistence rules: parse accepts only well-formed non-empty
    /// strings, format/parse round-trip, and the restore clamp guarantees an on-screen window
    /// even when the stored geometry came from a monitor layout that no longer exists.
    /// </summary>
    public sealed class WindowPlacementStoreTests
    {
        [Fact]
        public void TryParse_EmptyOrNull_IsNotStored()
        {
            Assert.False(WindowPlacementStore.TryParse("", out _));
            Assert.False(WindowPlacementStore.TryParse(null, out _));
            Assert.False(WindowPlacementStore.TryParse("   ", out _));
        }

        [Theory]
        [InlineData("not-a-placement")]
        [InlineData("1,2,3")]
        [InlineData("1,2,3,4,5")]
        [InlineData("a,b,c,d")]
        [InlineData("0,0,0,700")]
        [InlineData("0,0,1100,-5")]
        public void TryParse_Malformed_IsNotStored(string stored)
        {
            Assert.False(WindowPlacementStore.TryParse(stored, out _));
        }

        [Fact]
        public void TryParse_ValidString_ParsesComponents()
        {
            var ok = WindowPlacementStore.TryParse("100,-40,1100,700", out var placement);

            Assert.True(ok);
            Assert.Equal(100, placement.Left);
            Assert.Equal(-40, placement.Top);
            Assert.Equal(1100, placement.Width);
            Assert.Equal(700, placement.Height);
        }

        [Fact]
        public void Format_TryParse_RoundTrips()
        {
            var placement = new WindowPlacement(1920, -1080, 1280, 720);

            Assert.True(WindowPlacementStore.TryParse(WindowPlacementStore.Format(placement), out var parsed));
            Assert.Equal(placement, parsed);
        }

        [Fact]
        public void Clamp_InBoundsPlacement_Unchanged()
        {
            var placement = new WindowPlacement(100, 50, 1100, 700);

            var clamped = WindowPlacementStore.ClampToVirtualScreen(placement, 0, 0, 3840, 2160);

            Assert.Equal(placement, clamped);
        }

        [Fact]
        public void Clamp_OnMonitorGone_ShiftsBackOnScreen()
        {
            // Stored on a second monitor at x=2500 that no longer exists (primary is 1920 wide).
            var placement = new WindowPlacement(2500, 200, 1100, 700);

            var clamped = WindowPlacementStore.ClampToVirtualScreen(placement, 0, 0, 1920, 1080);

            Assert.Equal(1920 - 1100, clamped.Left);
            Assert.True(clamped.Left + clamped.Width <= 1920);
            Assert.Equal(200, clamped.Top);
        }

        [Fact]
        public void Clamp_SizeLargerThanScreen_FitsScreen()
        {
            var placement = new WindowPlacement(0, 0, 5000, 3000);

            var clamped = WindowPlacementStore.ClampToVirtualScreen(placement, 0, 0, 1920, 1080);

            Assert.Equal(1920, clamped.Width);
            Assert.Equal(1080, clamped.Height);
        }

        [Fact]
        public void Clamp_SmallerThanMinimum_KeepsMinimum()
        {
            var placement = new WindowPlacement(0, 0, 400, 300);

            var clamped = WindowPlacementStore.ClampToVirtualScreen(placement, 0, 0, 1920, 1080);

            Assert.Equal(WindowPlacementStore.MinWidth, clamped.Width);
            Assert.Equal(WindowPlacementStore.MinHeight, clamped.Height);
        }

        [Fact]
        public void Clamp_NegativeCoordinates_StayInsideVirtualScreen()
        {
            // Virtual screen with a monitor to the left/above the primary (negative origin).
            var placement = new WindowPlacement(-500, -500, 1100, 700);
            var clamped = WindowPlacementStore.ClampToVirtualScreen(placement, -1920, -1080, 3840, 2160);

            Assert.Equal(-500, clamped.Left);
            Assert.Equal(-500, clamped.Top);
        }

        [Fact]
        public void Clamp_DegenerateVirtualScreen_ReturnsInput()
        {
            var placement = new WindowPlacement(10, 20, 800, 600);

            Assert.Equal(placement, WindowPlacementStore.ClampToVirtualScreen(placement, 0, 0, 0, 0));
            Assert.Equal(placement, WindowPlacementStore.ClampToVirtualScreen(placement, 0, 0, -1, 100));
        }
    }
}
