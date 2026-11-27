using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the property-id sort cycle used by dynamic property column headers (PROPERTY-014):
    /// clicking an unsorted property starts ascending, clicking again flips to descending, a
    /// third click resets to the default sort, and switching property restarts the cycle.
    /// </summary>
    public class SortCyclePropertyTests
    {
        [Fact]
        public void UnsortedPropertyClickStartsAscending()
        {
            var next = SortCycle.NextProperty(null, 25, descending: false);

            Assert.NotNull(next);
            Assert.Equal(25u, next!.Value.PropertyId);
            Assert.False(next.Value.Descending);
        }

        [Fact]
        public void AscendingClickFlipsToDescending()
        {
            var next = SortCycle.NextProperty(25, 25, descending: false);

            Assert.NotNull(next);
            Assert.Equal(25u, next!.Value.PropertyId);
            Assert.True(next.Value.Descending);
        }

        [Fact]
        public void DescendingClickCompletesTheCycle()
        {
            Assert.Null(SortCycle.NextProperty(25, 25, descending: true));
        }

        [Fact]
        public void SwitchingPropertyRestartsTheCycleAscending()
        {
            var next = SortCycle.NextProperty(25, 18, descending: true);

            Assert.NotNull(next);
            Assert.Equal(18u, next!.Value.PropertyId);
            Assert.False(next.Value.Descending);
        }
    }
}
