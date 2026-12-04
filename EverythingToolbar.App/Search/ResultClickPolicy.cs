namespace EverythingToolbar.App.Search
{
    public enum ResultOpenAction
    {
        None,
        Open,
        OpenPath,
        ShowProperties,
        ShowInEverything,
    }

    /// <summary>
    /// Pure click-open and close-on-execute decisions shared by the expanded results view and
    /// SearchCommands (RESULTS-014, RESULTS-022).
    /// </summary>
    public static class ResultClickPolicy
    {
        /// <summary>
        /// Whether a command that normally hides the window should do so under the
        /// Close Window on Execute setting (RESULTS-022).
        /// </summary>
        public static bool ShouldCloseAfterExecute(bool commandRequestsHide, bool closeWindowOnExecute) =>
            commandRequestsHide && closeWindowOnExecute;

        /// <summary>
        /// Maps a single- or double-click event on a result row to the action to run (RESULTS-014).
        /// Matches the compact popup's modifier rules (Alt = Properties, Ctrl = Open Path,
        /// Shift = Show in Everything) and preserves double-click-on-Path-column = Open Path.
        /// </summary>
        public static ResultOpenAction ResolveClickAction(
            bool isDoubleClickToOpen,
            bool isDoubleClickEvent,
            bool isPathColumn,
            bool altHeld,
            bool ctrlHeld,
            bool shiftHeld
        )
        {
            if (isDoubleClickEvent != isDoubleClickToOpen)
                return ResultOpenAction.None;

            if (altHeld)
                return ResultOpenAction.ShowProperties;
            if (ctrlHeld || isPathColumn)
                return ResultOpenAction.OpenPath;
            if (shiftHeld)
                return ResultOpenAction.ShowInEverything;

            return ResultOpenAction.Open;
        }
    }
}
