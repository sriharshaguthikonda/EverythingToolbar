using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Markup;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the dynamic property column state (PROPERTY-012): persisted id lists parse and
    /// serialize round-trip, name/path can never become dynamic columns, duplicates and invalid
    /// ids are dropped, the merge/remove helpers keep existing order, and the cell converter
    /// renders the requested property text or blank.
    /// </summary>
    public class DynamicPropertyColumnStateTests
    {
        [Fact]
        public void ParseRoundTripsSerializedIds()
        {
            var saved = DynamicPropertyColumnState.Serialize([25, 18, 13]);

            Assert.Equal("25|18|13", saved);
            Assert.Equal([25u, 18u, 13u], DynamicPropertyColumnState.Parse(saved));
        }

        [Fact]
        public void ParseDropsInvalidEntriesAndDuplicates()
        {
            var ids = DynamicPropertyColumnState.Parse("abc|25|25|18|");

            Assert.Equal([25u, 18u], ids);
        }

        [Fact]
        public void NameAndPathCanNeverBeDynamicColumns()
        {
            Assert.Equal([25u], DynamicPropertyColumnState.Parse("0|1|25"));
            Assert.Equal("25", DynamicPropertyColumnState.Serialize([0, 1, 25]));
        }

        [Fact]
        public void ParseCapsTheColumnCount()
        {
            var ids = string.Join("|", Enumerable.Range(10, 100).Select(i => i.ToString()));
            var parsed = DynamicPropertyColumnState.Parse(ids);

            Assert.Equal(DynamicPropertyColumnState.MaxDynamicColumns, parsed.Count);
        }

        [Fact]
        public void MergeAppendsNewIdsAfterExistingOnes()
        {
            var merged = DynamicPropertyColumnState.Merge("18", [25, 18, 13]);

            Assert.Equal("18|25|13", merged);
            Assert.Equal("25", DynamicPropertyColumnState.Merge(null, [25]));
        }

        [Fact]
        public void RemoveKeepsRelativeOrderOfRemainingIds()
        {
            var removed = DynamicPropertyColumnState.Remove("18|25|13", 25);

            Assert.Equal("18|13", removed);
        }

        [Fact]
        public void ColumnKeyIsStableForLayoutPersistence()
        {
            Assert.Equal("Property-25", DynamicPropertyColumnState.ColumnKey(25));
        }

        [Fact]
        public void ConverterRendersRequestedPropertyTextOrBlank()
        {
            var row = new SearchResult(
                "C:/docs/report.txt",
                "report.txt",
                "C:/docs/report.txt",
                IsFile: true,
                FileSize: 0,
                default
            )
            {
                DynamicProperties = new Dictionary<uint, string> { [25] = "Quarterly Report" },
            };

            var text = (string)
                DynamicPropertyTextConverter.Instance.Convert(
                    [row],
                    typeof(string),
                    "25",
                    CultureInfo.InvariantCulture
                )!;
            var blank = (string)
                DynamicPropertyTextConverter.Instance.Convert(
                    [row],
                    typeof(string),
                    "18",
                    CultureInfo.InvariantCulture
                )!;
            var nonRow = (string)
                DynamicPropertyTextConverter.Instance.Convert(
                    [null],
                    typeof(string),
                    "25",
                    CultureInfo.InvariantCulture
                )!;

            Assert.Equal("Quarterly Report", text);
            Assert.Equal(string.Empty, blank);
            Assert.Equal(string.Empty, nonRow);
        }
    }
}
