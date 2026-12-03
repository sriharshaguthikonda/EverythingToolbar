namespace EverythingToolbar.App.Search
{
    /// <summary>Focusable frames in the expanded search window, in cycle order.</summary>
    public enum FrameFocusTarget
    {
        SearchBox,
        Sidebar,
        Results,
    }

    /// <summary>
    /// Frame focus cycling (UI-052): Ctrl+Tab walks search box → (visible sidebar) → results
    /// list and wraps. Pure logic so the cycle order is unit-testable.
    /// </summary>
    public static class FrameFocusCycleResolver
    {
        /// <summary>The frame to focus after <paramref name="current"/>; hidden frames are skipped.</summary>
        public static FrameFocusTarget Next(FrameFocusTarget current, bool sidebarVisible)
        {
            return current switch
            {
                FrameFocusTarget.SearchBox => sidebarVisible ? FrameFocusTarget.Sidebar : FrameFocusTarget.Results,
                FrameFocusTarget.Sidebar => FrameFocusTarget.Results,
                FrameFocusTarget.Results or _ => FrameFocusTarget.SearchBox,
            };
        }

        /// <summary>The frame to focus before <paramref name="current"/>; hidden frames are skipped.</summary>
        public static FrameFocusTarget Previous(FrameFocusTarget current, bool sidebarVisible)
        {
            return current switch
            {
                FrameFocusTarget.Results => sidebarVisible ? FrameFocusTarget.Sidebar : FrameFocusTarget.SearchBox,
                FrameFocusTarget.Sidebar => FrameFocusTarget.SearchBox,
                FrameFocusTarget.SearchBox or _ => FrameFocusTarget.Results,
            };
        }
    }
}
