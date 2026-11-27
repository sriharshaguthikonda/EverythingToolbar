using System.Windows;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Fullscreen (UI-009) is defined as chromeless + maximized; the toggle logic itself is pure,
    /// so these tests pin the classification without needing a real window.
    /// </summary>
    public sealed class WindowFullscreenLogicTests
    {
        [Theory]
        [InlineData(WindowStyle.None, WindowState.Maximized, true)]
        [InlineData(WindowStyle.None, WindowState.Normal, false)]
        [InlineData(WindowStyle.SingleBorderWindow, WindowState.Maximized, false)]
        [InlineData(WindowStyle.SingleBorderWindow, WindowState.Normal, false)]
        [InlineData(WindowStyle.ToolWindow, WindowState.Maximized, false)]
        public void IsFullscreen_ClassifiesChromelessMaximizedOnly(WindowStyle style, WindowState state, bool expected)
        {
            Assert.Equal(expected, WindowFullscreenLogic.IsFullscreen(style, state));
        }

        [Fact]
        public void Snapshot_RemembersNormalChrome()
        {
            var snapshot = new WindowChromeSnapshot(
                WindowStyle.SingleBorderWindow,
                ResizeMode.CanResize,
                WindowState.Normal
            );

            Assert.Equal(WindowStyle.SingleBorderWindow, snapshot.Style);
            Assert.Equal(ResizeMode.CanResize, snapshot.Resize);
            Assert.Equal(WindowState.Normal, snapshot.State);
        }
    }
}
