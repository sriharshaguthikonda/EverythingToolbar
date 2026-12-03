using System;
using System.Collections.Generic;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Pure formatter for tab captions (UI-004), Everything's tabs_title_format. The rendering
    /// engine lives in VariableFormat; this class supplies the tab variables: $s search, $a filter,
    /// $d directory, $v version, $i instance, $t app name (long forms search:, filter:,
    /// current-filter:, directory:, version:, instance:). Everything's default is a TEXTJOIN of
    /// search, filter and directory; VariableFormat has no functions, so the default format and an
    /// empty setting join the non-empty parts with " - " in code.
    /// </summary>
    public static class TabTitleFormat
    {
        public const string AppName = "EverythingToolbar";

        /// <summary>Everything's own default; rendered as the code join, not as literal text.</summary>
        public const string DefaultFormat = "<TEXTJOIN:\" - \",TRUE,$s,$a,$d>";

        /// <summary>Shown when a caption renders blank, so an empty tab is never nameless.</summary>
        public const string EmptyCaption = "New Tab";

        public sealed record Values(string Search, string Filter, string Directory, string Version, string Instance);

        /// <summary>Renders <paramref name="format"/>; null/empty/whitespace or Everything's default joins the parts.</summary>
        public static string Render(string? format, Values values)
        {
            ArgumentNullException.ThrowIfNull(values);

            if (
                string.IsNullOrWhiteSpace(format)
                || string.Equals(format.Trim(), DefaultFormat, StringComparison.OrdinalIgnoreCase)
            )
                return JoinDefault(values);

            return VariableFormat.Render(format, name => Resolve(name, values));
        }

        /// <summary>The caption a tab header shows: <see cref="Render"/> with a blank result shown as <see cref="EmptyCaption"/>.</summary>
        public static string RenderCaption(string? format, Values values)
        {
            var caption = Render(format, values);
            return caption.Trim().Length == 0 ? EmptyCaption : caption;
        }

        private static string JoinDefault(Values values)
        {
            var parts = new List<string>(3);
            AddPart(parts, values.Search);
            AddPart(parts, values.Filter);
            AddPart(parts, values.Directory);
            return string.Join(" - ", parts);
        }

        private static void AddPart(List<string> parts, string part)
        {
            if (!string.IsNullOrEmpty(part))
                parts.Add(part);
        }

        private static string Resolve(string name, Values values)
        {
            switch (name)
            {
                case "s":
                case "search":
                    return values.Search;
                case "a":
                case "filter":
                case "current-filter":
                    return values.Filter;
                case "d":
                case "directory":
                    return values.Directory;
                case "v":
                case "version":
                    return values.Version;
                case "i":
                case "instance":
                    return values.Instance;
                case "t":
                    return AppName;
                default:
                    return string.Empty;
            }
        }
    }
}
