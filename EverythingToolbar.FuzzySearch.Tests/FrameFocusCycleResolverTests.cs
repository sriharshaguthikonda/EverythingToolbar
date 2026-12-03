using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Frame focus cycling (UI-052) order: search box → sidebar (only when visible) → results →
    /// wraps back to the search box.
    /// </summary>
    public sealed class FrameFocusCycleResolverTests
    {
        [Fact]
        public void SearchBoxGoesToResultsWhenSidebarHidden()
        {
            Assert.Equal(
                FrameFocusTarget.Results,
                FrameFocusCycleResolver.Next(FrameFocusTarget.SearchBox, sidebarVisible: false)
            );
        }

        [Fact]
        public void SearchBoxGoesToSidebarWhenVisible()
        {
            Assert.Equal(
                FrameFocusTarget.Sidebar,
                FrameFocusCycleResolver.Next(FrameFocusTarget.SearchBox, sidebarVisible: true)
            );
        }

        [Fact]
        public void SidebarGoesToResults()
        {
            Assert.Equal(
                FrameFocusTarget.Results,
                FrameFocusCycleResolver.Next(FrameFocusTarget.Sidebar, sidebarVisible: true)
            );
        }

        [Fact]
        public void ResultsWrapBackToSearchBox()
        {
            Assert.Equal(
                FrameFocusTarget.SearchBox,
                FrameFocusCycleResolver.Next(FrameFocusTarget.Results, sidebarVisible: false)
            );
        }

        [Theory]
        [InlineData(FrameFocusTarget.SearchBox, true, FrameFocusTarget.Results)]
        [InlineData(FrameFocusTarget.Results, true, FrameFocusTarget.Sidebar)]
        [InlineData(FrameFocusTarget.Sidebar, true, FrameFocusTarget.SearchBox)]
        [InlineData(FrameFocusTarget.SearchBox, false, FrameFocusTarget.Results)]
        [InlineData(FrameFocusTarget.Results, false, FrameFocusTarget.SearchBox)]
        [InlineData(FrameFocusTarget.Sidebar, false, FrameFocusTarget.SearchBox)]
        public void PreviousWalksTheCycleBackwards(
            FrameFocusTarget current,
            bool sidebarVisible,
            FrameFocusTarget expected
        )
        {
            Assert.Equal(expected, FrameFocusCycleResolver.Previous(current, sidebarVisible));
        }
    }
}
