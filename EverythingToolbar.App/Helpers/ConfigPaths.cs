using System;
using System.IO;

namespace EverythingToolbar.App.Helpers
{
    public static class ConfigPaths
    {
        public static string GetConfigDirectory()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EverythingToolbar"
            );
        }

        /// <summary>The settings.ini in use; the SettingsFileOverride variable can redirect it (SETTINGS-030).</summary>
        public static string GetSettingsFilePath()
        {
            return SettingsFileOverride.Resolve(
                Environment.GetEnvironmentVariable(SettingsFileOverride.VariableName),
                GetConfigDirectory()
            );
        }
    }
}
