using System;
using System.Collections.Generic;
using System.IO;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Complete Word for the search box (UI-056): finds the word being typed at the caret and
    /// offers what it may become — documented search functions and modifiers from the generated
    /// catalogues, and indexed paths from the folder the word points into.
    /// </summary>
    public static class SearchCompletion
    {
        public const int DefaultMaxResults = 12;

        /// <summary>A completion: the text that replaces the word, what kind it is and a short description.</summary>
        public sealed record Candidate(string Insert, string Kind, string Description);

        /// <summary>The word being typed: where it starts in the search text, its length and its text.</summary>
        public sealed record Token(int Start, int Length, string Text);

        private static readonly char[] WordBreaks = { ' ', '\t' };

        private static readonly char[] PathSeparators = { '\\', '/' };

        /// <summary>
        /// The run of non-blank characters that ends at the caret. The caret index is clamped into
        /// the text, so a caret inside a word completes the part before it.
        /// </summary>
        public static Token TokenAt(string? text, int caretIndex)
        {
            text ??= string.Empty;
            var end = Math.Clamp(caretIndex, 0, text.Length);
            var start = end;
            while (start > 0 && Array.IndexOf(WordBreaks, text[start - 1]) < 0)
                start--;

            return new Token(start, end - start, text.Substring(start, end - start));
        }

        /// <summary>
        /// Catalogue completions (no I/O): documented functions first, then modifiers, whose name
        /// starts with the word. A word that already contains a colon is a value and completes to
        /// nothing.
        /// </summary>
        public static IReadOnlyList<Candidate> FromCatalogues(string? word, int maxResults = DefaultMaxResults)
        {
            var result = new List<Candidate>();
            if (string.IsNullOrEmpty(word) || word.IndexOf(':') >= 0)
                return result;

            foreach (var function in SearchFunctionCatalog.All)
            {
                if (result.Count >= maxResults)
                    break;

                if (function.Name.StartsWith(word, StringComparison.OrdinalIgnoreCase))
                    result.Add(new Candidate(function.Name + ":", "Function", function.Description));
            }

            foreach (var modifier in SearchModifierCatalog.All)
            {
                if (result.Count >= maxResults)
                    break;

                if (modifier.Name.StartsWith(word, StringComparison.OrdinalIgnoreCase))
                    result.Add(new Candidate(modifier.Name + ":", "Modifier", modifier.Description));
            }

            return result;
        }

        /// <summary>
        /// Path completions: the children of the folder the word points into whose name starts with
        /// the last path segment. Folders get a trailing backslash. A word without a folder part,
        /// or a folder that cannot be read, completes to nothing.
        /// </summary>
        public static IReadOnlyList<Candidate> FromDirectory(string? word, int maxResults = DefaultMaxResults)
        {
            var result = new List<Candidate>();
            if (string.IsNullOrEmpty(word))
                return result;

            var cut = word.LastIndexOfAny(PathSeparators);
            if (cut < 0)
                return result;

            var folder = word.Substring(0, cut + 1);
            var prefix = word.Substring(cut + 1);
            try
            {
                foreach (var entry in Directory.EnumerateFileSystemEntries(folder))
                {
                    if (result.Count >= maxResults)
                        break;

                    var name = Path.GetFileName(entry);
                    if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        continue;

                    var isDirectory = Directory.Exists(entry);
                    result.Add(
                        new Candidate(
                            folder + name + (isDirectory ? "\\" : ""),
                            "Path",
                            isDirectory ? "Folder" : "File"
                        )
                    );
                }
            }
            catch (Exception ex)
                when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                return new List<Candidate>();
            }

            return result;
        }

        /// <summary>
        /// Replaces the word by <paramref name="insert"/>; returns the new text and the caret after it.
        /// </summary>
        public static (string Text, int Caret) Apply(string text, Token token, string insert)
        {
            var before = text.Substring(0, token.Start);
            var after = text.Substring(token.Start + token.Length);
            return (before + insert + after, before.Length + insert.Length);
        }
    }
}
