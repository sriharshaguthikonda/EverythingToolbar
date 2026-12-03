using System;

namespace EverythingToolbar.App.Search
{
    /// <summary>An executable and its ready-made command line.</summary>
    public sealed record LaunchSpec(string FileName, string Arguments);

    /// <summary>
    /// External file manager (ACTION-016): parses the user's command template — an executable,
    /// quoted when its path has spaces, followed by arguments — and fills in the selected item.
    /// %1 stands for the item's path; a template without it gets the path appended.
    /// </summary>
    public static class ExternalFileManagerCommand
    {
        /// <summary>
        /// Splits the template into executable and raw arguments. The executable is the text up
        /// to the first space, or the whole quoted text. Null when the template is empty or unusable.
        /// </summary>
        public static LaunchSpec? Parse(string? template)
        {
            if (string.IsNullOrWhiteSpace(template))
                return null;

            var text = template.Trim();
            string fileName;
            string arguments;
            if (text[0] == '"')
            {
                var end = text.IndexOf('"', 1);
                if (end < 0)
                    return null;

                fileName = text.Substring(1, end - 1);
                arguments = text.Substring(end + 1).Trim();
            }
            else
            {
                var space = text.IndexOf(' ');
                fileName = space < 0 ? text : text.Substring(0, space);
                arguments = space < 0 ? string.Empty : text.Substring(space + 1).Trim();
            }

            return fileName.Length == 0 ? null : new LaunchSpec(fileName, arguments);
        }

        /// <summary>
        /// The command line for one item: every %1 becomes the quoted path and a template without
        /// a placeholder gets the quoted path appended. Null when no command is configured.
        /// </summary>
        public static LaunchSpec? Build(string? template, string itemPath)
        {
            ArgumentNullException.ThrowIfNull(itemPath);

            if (Parse(template) is not { } spec)
                return null;

            var quoted = "\"" + itemPath + "\"";
            var arguments = spec
                .Arguments.Replace("\"%1\"", quoted, StringComparison.Ordinal)
                .Replace("%1", quoted, StringComparison.Ordinal);
            return new LaunchSpec(spec.FileName, arguments.Length == 0 ? quoted : arguments);
        }
    }
}
