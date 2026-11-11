namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Pure decision logic for the "Default to window mode" setting. Kept free of any WPF or
    /// controller dependency so the activation rule can be unit-tested directly; the caller maps
    /// each outcome onto its own open/activate/close primitives.
    /// </summary>
    public static class SearchWindowActivationResolver
    {
        public enum Activation
        {
            /// <summary>Open (or restore + focus) the expanded search window.</summary>
            OpenWindow,

            /// <summary>Focus an already-open expanded window without stacking a duplicate.</summary>
            ActivateWindow,

            /// <summary>Close the currently open expanded window.</summary>
            CloseWindow,

            /// <summary>Ignore this activation; fall back to the legacy popup behavior.</summary>
            LegacyBehavior,
        }

        /// <summary>
        /// True when the shortcut/start-menu trigger should drive the expanded window instead of the
        /// compact popup. When off, every caller keeps its existing popup path untouched.
        /// </summary>
        public static bool ShouldOpenWindow(bool defaultToWindowMode) => defaultToWindowMode;

        /// <summary>
        /// Resolves what to do with the expanded window for a single activation: open it when closed,
        /// focus it when already visible but not active, and close it when it is the active window.
        /// </summary>
        public static Activation ResolveToggle(
            bool defaultToWindowMode,
            bool windowVisibleAndActive,
            bool windowVisible
        )
        {
            if (!defaultToWindowMode)
                return Activation.LegacyBehavior;

            if (windowVisibleAndActive)
                return Activation.CloseWindow;

            if (windowVisible)
                return Activation.ActivateWindow;

            return Activation.OpenWindow;
        }
    }
}
