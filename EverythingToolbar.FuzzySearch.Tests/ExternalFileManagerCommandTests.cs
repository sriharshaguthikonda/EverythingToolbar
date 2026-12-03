using System;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// ACTION-016 "External file manager": the command template parser splits an executable from its
    /// arguments and fills in the selected item's path as a quoted %1 placeholder.
    /// </summary>
    public sealed class ExternalFileManagerCommandTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\"unterminated.exe")]
        [InlineData("\"\"")]
        public void ParseRejectsEmptyOrBrokenTemplates(string? template)
        {
            Assert.Null(ExternalFileManagerCommand.Parse(template));
        }

        [Theory]
        [InlineData("\"C:\\Tools\\File Manager\\fm.exe\" -select %1", "C:\\Tools\\File Manager\\fm.exe", "-select %1")]
        [InlineData("fm.exe -select %1", "fm.exe", "-select %1")]
        [InlineData("fm.exe", "fm.exe", "")]
        [InlineData("  fm.exe   -x  ", "fm.exe", "-x")]
        [InlineData("C:\\Program Files\\fm.exe", "C:\\Program", "Files\\fm.exe")]
        public void ParseSplitsExecutableAndArguments(string template, string fileName, string arguments)
        {
            var spec = ExternalFileManagerCommand.Parse(template);

            Assert.NotNull(spec);
            Assert.Equal(fileName, spec!.FileName);
            Assert.Equal(arguments, spec.Arguments);
        }

        [Theory]
        [InlineData("fm.exe -select %1", "C:\\a b\\c.txt", "fm.exe", "-select \"C:\\a b\\c.txt\"")]
        [InlineData("fm.exe \"%1\"", "C:\\x.txt", "fm.exe", "\"C:\\x.txt\"")]
        [InlineData("fm.exe", "C:\\x.txt", "fm.exe", "\"C:\\x.txt\"")]
        [InlineData("fm.exe %1 %1", "C:\\x.txt", "fm.exe", "\"C:\\x.txt\" \"C:\\x.txt\"")]
        [InlineData(
            "\"C:\\Tools\\File Manager\\fm.exe\" -select %1",
            "C:\\x.txt",
            "C:\\Tools\\File Manager\\fm.exe",
            "-select \"C:\\x.txt\""
        )]
        public void BuildFillsTheItemPath(
            string template,
            string itemPath,
            string expectedFileName,
            string expectedArguments
        )
        {
            var spec = ExternalFileManagerCommand.Build(template, itemPath);

            Assert.NotNull(spec);
            Assert.Equal(expectedFileName, spec!.FileName);
            Assert.Equal(expectedArguments, spec.Arguments);
        }

        [Fact]
        public void BuildReturnsNothingWithoutACommand()
        {
            Assert.Null(ExternalFileManagerCommand.Build(null, "x"));
            Assert.Null(ExternalFileManagerCommand.Build("", "x"));
        }

        [Fact]
        public void BuildThrowsOnNullPath()
        {
            Assert.Throws<ArgumentNullException>(() => ExternalFileManagerCommand.Build("fm.exe", null!));
        }
    }
}
