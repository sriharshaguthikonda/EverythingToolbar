using System;
using System.Text;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Pure formatter for the window title (UI-005): Everything's own $variable title syntax.
    /// Long ("$search:") and short ("$s") forms, the match-state and is-admin flags as 1/0,
    /// "$$ $ ? ${ $ }" escapes, and "$var?{text}" conditionals whose text is rendered again.
    /// Variables this fork does not know render as empty.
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

            if (string.IsNullOrWhiteSpace(format))
                format = DefaultFormat;

            return RenderRange(format, 0, format.Length, values);
        }

        private static bool IsNameChar(char c) => (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-';

        private static string RenderRange(string s, int start, int end, Values values)
        {
            var sb = new StringBuilder();

            for (int i = start; i < end; )
            {
                char c = s[i];

                if (c != '$')
                {
                    sb.Append(c);
                    i++;
                    continue;
                }

                // Two-character escapes: $$ $? ${ $} -> that literal character.
                if (i + 1 < end)
                {
                    char next = s[i + 1];

                    if (next == '$' || next == '?' || next == '{' || next == '}')
                    {
                        sb.Append(next);
                        i += 2;
                        continue;
                    }
                }

                // Read the variable name: longest run of a-z 0-9 - (ordinal, lowercase only).
                int j = i + 1;

                while (j < end && IsNameChar(s[j]))
                    j++;

                string name = s.Substring(i + 1, j - (i + 1));

                if (j < end && s[j] == ':')
                {
                    // Long form: consume the colon.
                    j++;
                    EmitVariable(sb, Resolve(name, values), s, ref i, j, end, values);
                }
                else if (name.Length == 1)
                {
                    // Short form.
                    EmitVariable(sb, Resolve(name, values), s, ref i, j, end, values);
                }
                else if (name.Length == 0)
                {
                    // $ followed by a non-name character: emit a literal $.
                    sb.Append('$');
                    i++;
                }
                else
                {
                    // Two or more name characters with no colon: unknown token, emit nothing.
                    i = j;
                }
            }

            return sb.ToString();
        }

        /// <summary>Appends the variable value, unless it is followed by "?{...}" (then only the
        /// conditional text is emitted, and only when the value is non-empty).</summary>
        private static void EmitVariable(
            StringBuilder sb,
            string value,
            string s,
            ref int i,
            int afterVar,
            int end,
            Values values
        )
        {
            if (TryConditional(sb, s, ref i, afterVar, end, values, value))
                return;

            sb.Append(value);
        }

        private static bool TryConditional(
            StringBuilder sb,
            string s,
            ref int i,
            int afterVar,
            int end,
            Values values,
            string variableValue
        )
        {
            if (afterVar + 1 < end && s[afterVar] == '?' && s[afterVar + 1] == '{')
            {
                int k = afterVar + 2;

                while (k < end && s[k] != '}')
                    k++;

                if (k < end)
                {
                    // Closing brace found: render the text recursively when the value is non-empty.
                    if (!string.IsNullOrEmpty(variableValue))
                        sb.Append(RenderRange(s, afterVar + 2, k, values));

                    i = k + 1;
                    return true;
                }

                // No closing brace: consume the rest of the input and emit nothing.
                i = end;
                return true;
            }

            i = afterVar;
            return false;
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
