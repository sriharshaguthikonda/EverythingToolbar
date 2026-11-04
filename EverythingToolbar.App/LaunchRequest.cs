using System;

namespace EverythingToolbar.App
{
    /// <summary>What one EverythingToolbar.Launcher.exe invocation should do.</summary>
    public enum LaunchAction
    {
        /// <summary>Start (or forward to) the background instance and toggle the compact popup.</summary>
        TogglePopup,

        /// <summary>Start (or forward to) the background instance and open the full search window.</summary>
        OpenSearchWindow,

        /// <summary>Forward to the background instance and show the setup assistant.</summary>
        ShowSetupAssistant,
    }

    /// <summary>
    /// Pure parser for EverythingToolbar.Launcher.exe command-line arguments. Shared by the
    /// first-instance startup path and the single-instance forwarding branch so both sides
    /// agree on what "--window" means; unit-tested for exactly that reason.
    /// </summary>
    public static class LaunchRequest
    {
        public static LaunchAction Parse(string[]? args)
        {
            foreach (var arg in args ?? Array.Empty<string>())
            {
                switch (arg?.ToLowerInvariant())
                {
                    case "--window":
                    case "--expanded":
                        return LaunchAction.OpenSearchWindow;
                    case "--run-setup-assistant":
                        return LaunchAction.ShowSetupAssistant;
                }
            }

            return LaunchAction.TogglePopup;
        }
    }
}
