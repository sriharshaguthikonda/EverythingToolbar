using System;
using System.IO;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Set File Time (ACTION-013): resolves, for each of the three timestamps of a file, the new
    /// value chosen in the dialog — leave it, copy another timestamp of the same file, now, or a
    /// custom moment — and writes the result.
    /// </summary>
    public static class FileTimeResolver
    {
        public enum TimeSource
        {
            NoChange,
            DateCreated,
            DateModified,
            DateAccessed,
            Now,
            Custom,
        }

        /// <summary>The choice made for a file or a set of files.</summary>
        public sealed record Plan(
            TimeSource Created,
            TimeSource Modified,
            TimeSource Accessed,
            DateTime CustomCreated,
            DateTime CustomModified,
            DateTime CustomAccessed
        );

        /// <summary>The three resolved timestamps in UTC; null leaves that timestamp unchanged.</summary>
        public sealed record Result(DateTime? CreatedUtc, DateTime? ModifiedUtc, DateTime? AccessedUtc);

        /// <summary>
        /// Resolves the plan against the file's ORIGINAL timestamps: a copied timestamp always
        /// takes its value from before any change, so the order of the three writes does not matter.
        /// </summary>
        public static Result Resolve(
            Plan plan,
            DateTime createdUtc,
            DateTime modifiedUtc,
            DateTime accessedUtc,
            DateTime nowUtc
        )
        {
            ArgumentNullException.ThrowIfNull(plan);

            DateTime? Pick(TimeSource source, DateTime custom)
            {
                return source switch
                {
                    TimeSource.DateCreated => createdUtc,
                    TimeSource.DateModified => modifiedUtc,
                    TimeSource.DateAccessed => accessedUtc,
                    TimeSource.Now => nowUtc,
                    TimeSource.Custom => custom,
                    _ => null,
                };
            }

            return new Result(
                Pick(plan.Created, plan.CustomCreated),
                Pick(plan.Modified, plan.CustomModified),
                Pick(plan.Accessed, plan.CustomAccessed)
            );
        }

        /// <summary>
        /// Applies the plan to one file. Returns the error message instead of throwing, so one
        /// unreadable file does not stop the rest of a multi-selection; null means success.
        /// </summary>
        public static string? Apply(string path, Plan plan, DateTime? nowUtc = null)
        {
            ArgumentNullException.ThrowIfNull(plan);

            try
            {
                if (!File.Exists(path))
                    return $"The file '{path}' was not found.";

                var result = Resolve(
                    plan,
                    File.GetCreationTimeUtc(path),
                    File.GetLastWriteTimeUtc(path),
                    File.GetLastAccessTimeUtc(path),
                    nowUtc ?? DateTime.UtcNow
                );
                if (result.CreatedUtc is { } created)
                    File.SetCreationTimeUtc(path, created);
                if (result.ModifiedUtc is { } modified)
                    File.SetLastWriteTimeUtc(path, modified);
                if (result.AccessedUtc is { } accessed)
                    File.SetLastAccessTimeUtc(path, accessed);

                return null;
            }
            catch (Exception ex)
                when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                return ex.Message;
            }
        }
    }
}
