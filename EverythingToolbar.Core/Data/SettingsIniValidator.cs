using System.IO;

namespace EverythingToolbar.Core.Data
{
    /// <summary>
    /// Loose sanity check for an imported settings ini (SETTINGS-023): the toolbar only needs
    /// to reject empty or non-ini content before it overwrites the live file; the restart-time
    /// Config.Net read is the real parser. A candidate passes when it is non-empty, within a
    /// size cap, and holds at least one key=value line outside comments.
    /// </summary>
    public static class SettingsIniValidator
    {
        public const long MaximumIniBytes = 1024 * 1024;

        public static bool IsValidImportContent(string content)
        {
            if (string.IsNullOrWhiteSpace(content) || content.Length > MaximumIniBytes)
                return false;

            foreach (var rawLine in content.Split('\n'))
            {
                var line = rawLine.Trim().TrimEnd('\r');
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";") || line.StartsWith("["))
                    continue;

                var separator = line.IndexOf('=');
                if (separator <= 0)
                    continue;

                if (line[..separator].Trim().Length > 0)
                    return true;
            }

            return false;
        }

        /// <summary>File-level gate: exists, within the size cap, and passes the content check.</summary>
        public static bool IsValidImportFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            var file = new FileInfo(path);
            if (!file.Exists || file.Length > MaximumIniBytes)
                return false;

            return IsValidImportContent(File.ReadAllText(path));
        }
    }
}
