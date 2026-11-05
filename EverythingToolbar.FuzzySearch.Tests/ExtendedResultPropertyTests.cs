using System;
using System.IO;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public class ExtendedResultPropertyTests
    {
        private static SearchResult Result() => new("", "fixture.txt", @"C:\fixture.txt", true, 0, default);

        [Fact]
        public void UnavailablePropertiesRemainBlank()
        {
            var result = Result();
            Assert.Equal("", result.HumanReadableDateAccessed);
            Assert.Equal("", result.HumanReadableDateRecentlyChanged);
            Assert.Equal("", result.HumanReadableDateRun);
            Assert.Equal("", result.HumanReadableAttributes);
            Assert.Null(result.RunCount);
        }

        [Fact]
        public void AvailableDatesFollowCurrentCultureAndAttributesAreReadable()
        {
            var date = new DateTime(2026, 11, 5, 10, 11, 0);
            var result = Result() with
            {
                DateAccessed = date,
                DateRecentlyChanged = date,
                DateRun = date,
                Attributes = (uint)(FileAttributes.Archive | FileAttributes.ReadOnly),
                RunCount = 0,
            };
            Assert.Equal(date.ToString("g"), result.HumanReadableDateAccessed);
            Assert.Equal(date.ToString("g"), result.HumanReadableDateRecentlyChanged);
            Assert.Equal(date.ToString("g"), result.HumanReadableDateRun);
            Assert.Contains("Archive", result.HumanReadableAttributes);
            Assert.Contains("ReadOnly", result.HumanReadableAttributes);
            Assert.Equal(0u, result.RunCount);
        }
    }
}
