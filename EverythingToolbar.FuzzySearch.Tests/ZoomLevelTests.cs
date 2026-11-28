using System.Linq;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Zoom level (UI-007): the stepped percent scale, clamping to range and turning a level into a
    /// layout scale factor. Mirrors how Everything zooms in fixed steps rather than arbitrary values.
    /// </summary>
    public sealed class ZoomLevelTests
    {
        [Fact]
        public void StepsAreAscendingAndCoverTheRange()
        {
            var steps = ZoomLevel.Steps;

            Assert.Equal(ZoomLevel.MinPercent, steps.First());
            Assert.Equal(ZoomLevel.MaxPercent, steps.Last());
            Assert.Contains(ZoomLevel.DefaultPercent, steps);

            for (var i = 1; i < steps.Count; i++)
                Assert.True(
                    steps[i] > steps[i - 1],
                    $"Step {i} ({steps[i]}) is not strictly greater than the previous step ({steps[i - 1]})"
                );
        }

        [Theory]
        [InlineData(100, 110)]
        [InlineData(110, 125)]
        [InlineData(105, 110)]
        [InlineData(67, 75)]
        [InlineData(299, 300)]
        [InlineData(300, 300)]
        [InlineData(400, 300)]
        [InlineData(10, 50)]
        public void ZoomInMovesToTheNextStep(int input, int expected)
        {
            Assert.Equal(expected, ZoomLevel.ZoomIn(input));
        }

        [Theory]
        [InlineData(100, 90)]
        [InlineData(90, 80)]
        [InlineData(105, 100)]
        [InlineData(75, 67)]
        [InlineData(50, 50)]
        [InlineData(10, 50)]
        [InlineData(400, 300)]
        public void ZoomOutMovesToThePreviousStep(int input, int expected)
        {
            Assert.Equal(expected, ZoomLevel.ZoomOut(input));
        }

        [Theory]
        [InlineData(0, 50)]
        [InlineData(-5, 50)]
        [InlineData(50, 50)]
        [InlineData(120, 120)]
        [InlineData(300, 300)]
        [InlineData(999, 300)]
        public void ClampKeepsTheRange(int input, int expected)
        {
            Assert.Equal(expected, ZoomLevel.Clamp(input));
        }

        [Theory]
        [InlineData(100, 1.0)]
        [InlineData(150, 1.5)]
        [InlineData(50, 0.5)]
        [InlineData(300, 3.0)]
        public void ToScaleFactorDividesByHundred(int input, double expected)
        {
            Assert.Equal(expected, ZoomLevel.ToScaleFactor(input));
        }
    }
}
