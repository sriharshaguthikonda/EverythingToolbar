using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// The resolver is pure decision logic, so these cases pin down every branch of the window-mode
    /// activation rule without any WPF or controller dependency.
    /// </summary>
    public sealed class SearchWindowActivationResolverTests
    {
        [Fact]
        public void ShouldOpenWindow_FollowsTheSetting()
        {
            Assert.False(SearchWindowActivationResolver.ShouldOpenWindow(defaultToWindowMode: false));
            Assert.True(SearchWindowActivationResolver.ShouldOpenWindow(defaultToWindowMode: true));
        }

        [Fact]
        public void ResolveToggle_Off_ReturnsLegacyBehaviorRegardlessOfWindowState()
        {
            Assert.Equal(
                SearchWindowActivationResolver.Activation.LegacyBehavior,
                SearchWindowActivationResolver.ResolveToggle(
                    defaultToWindowMode: false,
                    windowVisibleAndActive: true,
                    windowVisible: true
                )
            );

            Assert.Equal(
                SearchWindowActivationResolver.Activation.LegacyBehavior,
                SearchWindowActivationResolver.ResolveToggle(false, windowVisibleAndActive: false, windowVisible: true)
            );

            Assert.Equal(
                SearchWindowActivationResolver.Activation.LegacyBehavior,
                SearchWindowActivationResolver.ResolveToggle(false, windowVisibleAndActive: false, windowVisible: false)
            );
        }

        [Fact]
        public void ResolveToggle_On_ClosedWindow_Opens()
        {
            Assert.Equal(
                SearchWindowActivationResolver.Activation.OpenWindow,
                SearchWindowActivationResolver.ResolveToggle(
                    defaultToWindowMode: true,
                    windowVisibleAndActive: false,
                    windowVisible: false
                )
            );
        }

        [Fact]
        public void ResolveToggle_On_OpenAndActive_Closes()
        {
            Assert.Equal(
                SearchWindowActivationResolver.Activation.CloseWindow,
                SearchWindowActivationResolver.ResolveToggle(
                    defaultToWindowMode: true,
                    windowVisibleAndActive: true,
                    windowVisible: true
                )
            );
        }

        [Fact]
        public void ResolveToggle_On_OpenButInactive_Activates()
        {
            Assert.Equal(
                SearchWindowActivationResolver.Activation.ActivateWindow,
                SearchWindowActivationResolver.ResolveToggle(
                    defaultToWindowMode: true,
                    windowVisibleAndActive: false,
                    windowVisible: true
                )
            );
        }
    }
}
