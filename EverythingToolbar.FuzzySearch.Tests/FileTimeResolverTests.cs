using System;
using System.IO;
using EverythingToolbar.App.Search;
using Xunit;
using Plan = EverythingToolbar.App.Search.FileTimeResolver.Plan;
using TimeSource = EverythingToolbar.App.Search.FileTimeResolver.TimeSource;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// ACTION-013 "Set file time": the FileTimeResolver maps each of a file's three timestamps to
    /// its chosen value (leave, copy another timestamp of the same file, now or custom) and writes
    /// it back, reporting errors instead of throwing on an unreadable file.
    /// </summary>
    public sealed class FileTimeResolverTests : IDisposable
    {
        private static readonly DateTime C = new(2001, 2, 3, 4, 5, 6, DateTimeKind.Utc);
        private static readonly DateTime M = new(2002, 3, 4, 5, 6, 7, DateTimeKind.Utc);
        private static readonly DateTime A = new(2003, 4, 5, 6, 7, 8, DateTimeKind.Utc);
        private static readonly DateTime N = new(2004, 5, 6, 7, 8, 9, DateTimeKind.Utc);
        private static readonly DateTime Custom = new(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);

        private readonly string _path;

        public FileTimeResolverTests()
        {
            _path = Path.Combine(Path.GetTempPath(), "etb-filetime-" + Guid.NewGuid().ToString("N") + ".txt");
            File.WriteAllText(_path, "x");
        }

        public void Dispose()
        {
            try
            {
                File.Delete(_path);
            }
            catch (IOException)
            {
                // Temp cleanup is best-effort.
            }
        }

        private Plan NoChange() =>
            new(
                TimeSource.NoChange,
                TimeSource.NoChange,
                TimeSource.NoChange,
                new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc),
                new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc),
                new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc)
            );

        [Fact]
        public void NoChangeResolvesToNothing()
        {
            var result = FileTimeResolver.Resolve(NoChange(), C, M, A, N);

            Assert.Null(result.CreatedUtc);
            Assert.Null(result.ModifiedUtc);
            Assert.Null(result.AccessedUtc);
        }

        [Theory]
        [InlineData(TimeSource.DateCreated, 2001, 2, 3, 4, 5, 6)]
        [InlineData(TimeSource.DateModified, 2002, 3, 4, 5, 6, 7)]
        [InlineData(TimeSource.DateAccessed, 2003, 4, 5, 6, 7, 8)]
        [InlineData(TimeSource.Now, 2004, 5, 6, 7, 8, 9)]
        [InlineData(TimeSource.Custom, 2020, 1, 2, 3, 4, 5)]
        public void EachSourceResolvesToItsValue(
            TimeSource source,
            int year,
            int month,
            int day,
            int hour,
            int minute,
            int second
        )
        {
            var expected = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);

            var plan = new Plan(source, source, source, expected, expected, expected);

            var result = FileTimeResolver.Resolve(plan, C, M, A, N);

            Assert.Equal(expected, result.CreatedUtc);
            Assert.Equal(expected, result.ModifiedUtc);
            Assert.Equal(expected, result.AccessedUtc);
        }

        [Fact]
        public void CopiedTimestampsUseTheOriginalValues()
        {
            var plan = new Plan(
                TimeSource.DateModified,
                TimeSource.DateCreated,
                TimeSource.DateModified,
                Custom,
                Custom,
                Custom
            );

            var result = FileTimeResolver.Resolve(plan, C, M, A, N);

            Assert.Equal(M, result.CreatedUtc);
            Assert.Equal(C, result.ModifiedUtc);
            Assert.Equal(M, result.AccessedUtc);
        }

        [Fact]
        public void ApplyWritesTheChosenTimestampOnly()
        {
            File.SetCreationTimeUtc(_path, C);
            File.SetLastWriteTimeUtc(_path, M);
            File.SetLastAccessTimeUtc(_path, A);

            var plan = new Plan(TimeSource.NoChange, TimeSource.Custom, TimeSource.NoChange, Custom, Custom, Custom);

            var error = FileTimeResolver.Apply(_path, plan);

            Assert.Null(error);
            Assert.Equal(
                Custom.Ticks / TimeSpan.TicksPerSecond,
                File.GetLastWriteTimeUtc(_path).Ticks / TimeSpan.TicksPerSecond
            );
            Assert.Equal(
                C.Ticks / TimeSpan.TicksPerSecond,
                File.GetCreationTimeUtc(_path).Ticks / TimeSpan.TicksPerSecond
            );
            Assert.Equal(
                A.Ticks / TimeSpan.TicksPerSecond,
                File.GetLastAccessTimeUtc(_path).Ticks / TimeSpan.TicksPerSecond
            );
        }

        [Fact]
        public void ApplyWithNoChangeLeavesTheFileAlone()
        {
            File.SetCreationTimeUtc(_path, C);
            File.SetLastWriteTimeUtc(_path, M);
            File.SetLastAccessTimeUtc(_path, A);

            var error = FileTimeResolver.Apply(_path, NoChange());

            Assert.Null(error);
            Assert.Equal(
                C.Ticks / TimeSpan.TicksPerSecond,
                File.GetCreationTimeUtc(_path).Ticks / TimeSpan.TicksPerSecond
            );
            Assert.Equal(
                M.Ticks / TimeSpan.TicksPerSecond,
                File.GetLastWriteTimeUtc(_path).Ticks / TimeSpan.TicksPerSecond
            );
            Assert.Equal(
                A.Ticks / TimeSpan.TicksPerSecond,
                File.GetLastAccessTimeUtc(_path).Ticks / TimeSpan.TicksPerSecond
            );
        }

        [Fact]
        public void ApplyCopiesAnotherTimestamp()
        {
            File.SetCreationTimeUtc(_path, C);
            File.SetLastWriteTimeUtc(_path, M);
            File.SetLastAccessTimeUtc(_path, A);
            var modifiedBefore = File.GetLastWriteTimeUtc(_path);

            var plan = new Plan(
                TimeSource.NoChange,
                TimeSource.NoChange,
                TimeSource.DateModified,
                Custom,
                Custom,
                Custom
            );

            var error = FileTimeResolver.Apply(_path, plan);

            Assert.Null(error);
            Assert.Equal(
                modifiedBefore.Ticks / TimeSpan.TicksPerSecond,
                File.GetLastAccessTimeUtc(_path).Ticks / TimeSpan.TicksPerSecond
            );
        }

        [Fact]
        public void ApplyReportsAMissingFileInsteadOfThrowing()
        {
            var missing = Path.Combine(
                Path.GetTempPath(),
                "etb-filetime-missing-" + Guid.NewGuid().ToString("N") + ".txt"
            );

            var error = FileTimeResolver.Apply(missing, NoChange());

            Assert.NotNull(error);
            Assert.NotEqual(string.Empty, error);
        }

        [Fact]
        public void NullPlanThrows()
        {
            Assert.Throws<ArgumentNullException>(() => FileTimeResolver.Apply(_path, null!));
            Assert.Throws<ArgumentNullException>(() => FileTimeResolver.Resolve(null!, C, M, A, N));
        }
    }
}
