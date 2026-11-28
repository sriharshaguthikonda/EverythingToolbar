using System;
using EverythingToolbar.Core.Helpers;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Pure formatter for the status bar (UI-032): Everything's statusbar_format variables in the
    /// shared $variable syntax. Three formats — nothing selected, one item selected, several items
    /// selected; a null, empty or whitespace format uses its default. The defaults reproduce the
    /// fork's earlier fixed texts exactly.
    /// </summary>
    public static class StatusBarFormat
    {
        public const string DefaultNoSelectionFormat = "$o objects$query-milliseconds:?{ ($query-milliseconds: ms)}";
        public const string DefaultSelectedItemFormat = "";
        public const string DefaultSelectionFormat =
            "$selection-count-plain: items selected$total-selection-size:?{, $total-selection-size:}";

        public sealed record Values(
            int ResultCount,
            int SelectionCount,
            long TotalSelectionSizeBytes,
            int? QueryMilliseconds,
            string Search,
            string Version,
            string Instance,
            bool IsMaximized,
            bool IsOnTop,
            string View,
            bool IsMatchCase,
            bool IsMatchDiacritics,
            bool IsMatchPath,
            bool IsMatchWholeWords,
            bool IsMatchPrefix,
            bool IsMatchSuffix,
            bool IsIgnorePunctuation,
            bool IsIgnoreWhitespace,
            bool IsMatchRegex,
            bool IsAdmin
        );

        /// <summary>Renders one status bar format; null/empty/whitespace falls back to <paramref name="defaultFormat"/>.</summary>
        public static string Render(string? format, string defaultFormat, Values values)
        {
            ArgumentNullException.ThrowIfNull(values);

            return VariableFormat.Render(
                string.IsNullOrWhiteSpace(format) ? (defaultFormat ?? "") : format,
                name => Resolve(name, values)
            );
        }

        /// <summary>
        /// Picks the format for the current selection: one selected item uses the selected-item
        /// format, two or more the selection format, none the no-selection format.
        /// </summary>
        public static string RenderForSelection(
            string? noSelectionFormat,
            string? selectedItemFormat,
            string? selectionFormat,
            Values values
        )
        {
            ArgumentNullException.ThrowIfNull(values);

            if (values.SelectionCount == 1)
                return Render(selectedItemFormat, DefaultSelectedItemFormat, values);

            if (values.SelectionCount >= 2)
                return Render(selectionFormat, DefaultSelectionFormat, values);

            return Render(noSelectionFormat, DefaultNoSelectionFormat, values);
        }

        private static string Resolve(string name, Values values)
        {
            switch (name.Length)
            {
                case 1:
                    switch (name[0])
                    {
                        case 'o':
                            return values.ResultCount.ToString("N0");
                        case 'x':
                            return values.SelectionCount.ToString("N0");
                        case 'z':
                            return values.TotalSelectionSizeBytes > 0
                                ? FileSizeFormatter.GetHumanReadableFileSize(values.TotalSelectionSizeBytes)
                                : string.Empty;
                        case 's':
                            return values.Search;
                        case 'v':
                            return values.Version;
                        case 'i':
                            return values.Instance;
                    }

                    break;

                default:
                    switch (name)
                    {
                        case "result-count":
                            return values.ResultCount.ToString("N0");
                        case "selection-count":
                            return values.SelectionCount.ToString("N0");
                        case "selection-count-plain":
                            return values.SelectionCount.ToString();
                        case "total-selection-size":
                            return values.TotalSelectionSizeBytes > 0
                                ? FileSizeFormatter.GetHumanReadableFileSize(values.TotalSelectionSizeBytes)
                                : string.Empty;
                        case "query-milliseconds":
                            return values.QueryMilliseconds is { } ms ? ms.ToString() : string.Empty;
                        case "search":
                            return values.Search;
                        case "version":
                            return values.Version;
                        case "instance":
                            return values.Instance;
                        case "view":
                            return values.View;
                        case "is-maximized":
                            return Flag(values.IsMaximized);
                        case "isontop":
                            return Flag(values.IsOnTop);
                        case "match-case":
                            return Flag(values.IsMatchCase);
                        case "match-diacritics":
                            return Flag(values.IsMatchDiacritics);
                        case "match-path":
                            return Flag(values.IsMatchPath);
                        case "match-whole-words":
                            return Flag(values.IsMatchWholeWords);
                        case "match-prefix":
                            return Flag(values.IsMatchPrefix);
                        case "match-suffix":
                            return Flag(values.IsMatchSuffix);
                        case "ignore-punctuation":
                            return Flag(values.IsIgnorePunctuation);
                        case "ignore-white-space":
                            return Flag(values.IsIgnoreWhitespace);
                        case "match-regex":
                            return Flag(values.IsMatchRegex);
                        case "is-admin":
                            return Flag(values.IsAdmin);
                    }

                    break;
            }

            return string.Empty;
        }

        private static string Flag(bool flag) => flag ? "1" : "0";
    }
}
