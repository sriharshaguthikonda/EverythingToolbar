using System;
using System.IO;

namespace EverythingToolbar.App.Helpers
{
    /// <summary>
    /// Custom settings file (SETTINGS-030): the environment variable names an alternative ini.
    /// Everything has an ini_file setting; the toolbar's code runs inside Explorer (deskband), the
    /// Launcher and the standalone window, so a variable every process inherits is the one switch
    /// that reaches them all. Without it (or with an unusable value) settings.ini in the config
    /// directory is used.
    /// </summary>
    public static class SettingsFileOverride
    {
        public const string VariableName = "EVERYTHINGTOOLBAR_SETTINGS";
        public const string DefaultFileName = "settings.ini";

        /// <summary>
        /// The ini to use: the variable's file, or settings.ini in
        /// <paramref name="configDirectory"/>. A relative value is taken against the config
        /// directory; one pair of surrounding quotes is dropped; an unusable value falls back to the default file.
        /// </summary>
        public static string Resolve(string? variableValue, string configDirectory)
        {
            if (!string.IsNullOrWhiteSpace(variableValue))
            {
                // "set VAR="D:\a b.ini"" keeps its quotes; drop one pair around the value.
                var candidate = variableValue.Trim();
                if (candidate.Length >= 2 && candidate[0] == '"' && candidate[^1] == '"')
                    candidate = candidate[1..^1];

                if (candidate.Length > 0 && !candidate.AsSpan().Contains('\0'))
                {
                    try
                    {
                        return Path.GetFullPath(candidate, configDirectory);
                    }
                    catch (Exception e) when (e is ArgumentException or PathTooLongException)
                    {
                        // Unusable path (too long): keep the default file.
                    }
                }
            }

            return Path.Combine(configDirectory, DefaultFileName);
        }
    }
}
