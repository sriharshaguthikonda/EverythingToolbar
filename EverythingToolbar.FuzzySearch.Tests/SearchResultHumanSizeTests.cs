using System.Runtime.InteropServices.ComTypes;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Folder-size display: Everything 1.5 reports folder sizes when folder-size indexing is on,
    /// so the Size column must render them (native parity) while unknown sizes stay blank.
    /// </summary>
    public class SearchResultHumanSizeTests
    {
        private static SearchResult Result(bool isFile, long fileSize)
        {
            return new SearchResult(
                HighlightedPath: "C:\\",
                HighlightedFileName: "x",
                FullPathAndFileName: "C:\\x",
                IsFile: isFile,
                FileSize: fileSize,
                DateModified: default
            );
        }

        [Theory]
        [InlineData(178234757, "170 MB")]
        [InlineData(0, "0 B")]
        public void FilesAlwaysRenderTheirSize(long fileSize, string expected)
        {
            Assert.Equal(expected, Result(isFile: true, fileSize).HumanReadableFileSize);
        }

        [Fact]
        public void FolderWithIndexedSizeRenders()
        {
            Assert.Equal("170 MB", Result(isFile: false, 178234757).HumanReadableFileSize);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void FolderWithUnknownSizeStaysBlank(long fileSize)
        {
            Assert.Equal(string.Empty, Result(isFile: false, fileSize).HumanReadableFileSize);
        }
    }
}
