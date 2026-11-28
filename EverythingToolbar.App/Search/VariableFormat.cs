using System;
using System.Text;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Shared renderer for Everything's $variable text syntax, used by the window title and the
    /// status bar formats. Long ("$name:") and short ("$x") forms are resolved through the supplied
    /// function, "$$ $? ${ $}" are literal escapes, and "$var?{text}" renders its text again and
    /// emits it only while the variable is non-empty. A lone "$" stays literal; an unknown token
    /// renders as empty.
    /// </summary>
    public static class VariableFormat
    {
        /// <summary>Renders <paramref name="format"/>; a null or empty format renders as empty.</summary>
        public static string Render(string? format, Func<string, string> resolve)
        {
            ArgumentNullException.ThrowIfNull(resolve);

            return string.IsNullOrEmpty(format) ? string.Empty : RenderRange(format, 0, format.Length, resolve);
        }

        private static bool IsNameChar(char c) => (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-';

        private static string RenderRange(string s, int start, int end, Func<string, string> resolve)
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
                    EmitVariable(sb, resolve(name), s, ref i, j, end, resolve);
                }
                else if (name.Length == 1)
                {
                    // Short form.
                    EmitVariable(sb, resolve(name), s, ref i, j, end, resolve);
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
            Func<string, string> resolve
        )
        {
            if (TryConditional(sb, s, ref i, afterVar, end, resolve, value))
                return;

            sb.Append(value);
        }

        private static bool TryConditional(
            StringBuilder sb,
            string s,
            ref int i,
            int afterVar,
            int end,
            Func<string, string> resolve,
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
                        sb.Append(RenderRange(s, afterVar + 2, k, resolve));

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
    }
}
