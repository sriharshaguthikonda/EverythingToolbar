using System;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Pure formatter for the window title (UI-005): Everything's own $variable title syntax. The
    /// rendering engine itself lives in VariableFormat; this class supplies the fork's variables
    /// and default format to it. Long ("$search:") and short ("$s") forms, the match-state and
    /// is-admin flags as 1/0, "$$ $ ? ${ $ }" escapes, and "$var?{text}" conditionals whose text
    /// is rendered again. Variables this fork does not know render as empty.
    /// </summary>
    public static class WindowTitleFormat
    {
        public const string AppName = "EverythingToolbar";

        /// <summary>Used when the setting is null, empty or whitespace.</summary>
        public const string DefaultFormat = "$t$s?{ - $s}";

        public sealed record Values(
            string Search,
            string Filter,
            string Directory,
            string Version,
            string Instance,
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

        /// <summary>Renders <paramref name="format"/>; null/empty/whitespace uses <see cref="DefaultFormat"/>.</summary>
        public static string Render(string? format, Values values)
        {
            ArgumentNullException.ThrowIfNull(values);

            return VariableFormat.Render(
                string.IsNullOrWhiteSpace(format) ? DefaultFormat : format,
                name => Resolve(name, values)
            );
        }

        private static string Resolve(string name, Values values)
        {
            switch (name.Length)
            {
                case 1:
                    switch (name[0])
                    {
                        case 's':
                            return values.Search;
                        case 'a':
                            return values.Filter;
                        case 'd':
                            return values.Directory;
                        case 'v':
                            return values.Version;
                        case 'i':
                            return values.Instance;
                        case 't':
                            return AppName;
                    }

                    break;

                default:
                    switch (name)
                    {
                        case "search":
                            return values.Search;
                        case "filter":
                        case "current-filter":
                            return values.Filter;
                        case "directory":
                            return values.Directory;
                        case "version":
                            return values.Version;
                        case "instance":
                            return values.Instance;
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
