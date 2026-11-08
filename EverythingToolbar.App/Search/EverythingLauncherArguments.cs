using System.Collections.Generic;
using System.Linq;
using System.Text;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.App.Search
{
    /// <summary>Pure helpers for building Everything.exe command-line arguments.</summary>
    public static class EverythingLauncherArguments
    {
        /// <summary>
        /// Bare <c>dupe:</c> query; Everything's Tools > Find Duplicate Names equivalent
        /// (finds files that share the same name with other files).
        /// </summary>
        public const string DuplicateNamesSearchTerm = "dupe:";

        /// <summary>Builds the quoted path arguments for <c>-rename</c> (one argument per path).</summary>
        public static IReadOnlyList<string> BuildRenameArguments(IReadOnlyList<string> paths)
        {
            return paths.Select(Quote).ToList();
        }

        /// <summary>Builds the positional argument for opening an Everything 1.5 EFU file list.</summary>
        public static IReadOnlyList<string> BuildFileListArguments(string fileListPath)
        {
            if (string.IsNullOrWhiteSpace(fileListPath))
                throw new System.ArgumentException("A file list path is required.", nameof(fileListPath));

            return new[] { Quote(fileListPath) };
        }

        /// <summary>Documented Everything 1.5 secondary/tertiary sort switches.</summary>
        public static string BuildAdditionalSortArguments(IReadOnlyList<(SortBy SortBy, bool Descending)>? sorts)
        {
            var args = new StringBuilder();
            for (var i = 0; i < System.Math.Min(sorts?.Count ?? 0, SearchState.MaxSecondarySorts); i++)
            {
                var slot = i == 0 ? "secondary" : "tertiary";
                var sort = sorts![i];
                args.Append($" -{slot}-sort {Quote(sort.SortBy.ToCliName())}");
                args.Append(sort.Descending ? $" -{slot}-sort-descending" : $" -{slot}-sort-ascending");
            }
            return args.ToString();
        }

        private static string Quote(string path)
        {
            return "\"" + path.Replace("\"", "\"\"") + "\"";
        }
    }
}
