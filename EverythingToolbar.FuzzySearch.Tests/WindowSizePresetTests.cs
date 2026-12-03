using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>Window size preset (UI-006) parsing: "w,h" pairs, sane bounds, no junk.</summary>
    public sealed class WindowSizePresetTests
    {
        [Fact]
        public void ParsesValidPairs()
        {
            Assert.True(WindowSizePreset.TryParse("1100,700", out var preset));
            Assert.Equal(1100, preset.Width);
            Assert.Equal(700, preset.Height);
        }

        [Theory]
        [InlineData("")]
        [InlineData("1100")]
        [InlineData("1100,700,50")]
        [InlineData("abc,700")]
        [InlineData("1100,xyz")]
        [InlineData("50,700")]
        [InlineData("1100,50")]
        public void RejectsJunkAndTinySizes(string value)
        {
            Assert.False(WindowSizePreset.TryParse(value, out _));
        }

        [Theory]
        [InlineData(1, 512, 398)]
        [InlineData(2, 640, 497)]
        [InlineData(3, 768, 597)]
        public void EverythingShortcutSizes(int number, double width, double height)
        {
            Assert.Equal(new WindowSizePreset(width, height), WindowSizePreset.FromShortcut(number));
        }

        [Fact]
        public void NoShortcutSizeOutsideAltOneToThree()
        {
            Assert.Null(WindowSizePreset.FromShortcut(0));
            Assert.Null(WindowSizePreset.FromShortcut(4));
        }
    }
}
