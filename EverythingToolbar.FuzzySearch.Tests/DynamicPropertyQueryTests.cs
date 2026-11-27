using System;
using System.Collections.Generic;
using System.Linq;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;
using EverythingToolbar.FuzzySearch.Tests.Support;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the dynamic property column plumbing (C01): extra property ids ride on
    /// SearchQuery.ExtraPropertyIds, the client receives them with the query and every returned
    /// row carries the requested property text in DynamicProperties.
    /// </summary>
    public class DynamicPropertyQueryTests
    {
        private static readonly string[] Corpus = ["C:/docs/report.txt", "C:/docs/notes.txt", "C:/media/song.mp3"];

        [Fact]
        public void QueryWithoutExtraPropertyIdsReturnsRowsWithoutDynamicProperties()
        {
            var client = new FakeEverythingClient { PathCorpus = Corpus };

            var results = client.QueryRangeSync(
                new SearchQuery("txt", SortBy.Name, false, false, false, false, false),
                0,
                10,
                default
            );

            Assert.NotEmpty(results);
            Assert.All(results, row => Assert.Null(row.DynamicProperties));
        }

        [Fact]
        public void RequestedPropertyIdsReachTheClientAndFillRowDynamicProperties()
        {
            var client = new FakeEverythingClient { PathCorpus = Corpus };
            var extraIds = new List<uint> { 25, 18 };

            var query = new SearchQuery("txt", SortBy.Name, false, false, false, false, false)
            {
                ExtraPropertyIds = extraIds,
            };
            var results = client.QueryRangeSync(query, 0, 10, default);

            Assert.NotNull(client.LastQuery);
            Assert.Same(extraIds, client.LastQuery!.ExtraPropertyIds);
            Assert.NotEmpty(results);
            Assert.All(
                results,
                row =>
                {
                    Assert.NotNull(row.DynamicProperties);
                    Assert.Equal(2, row.DynamicProperties!.Count);
                    Assert.Contains(25u, row.DynamicProperties.Keys);
                    Assert.Contains(18u, row.DynamicProperties.Keys);
                    Assert.All(row.DynamicProperties.Values, text => Assert.NotEmpty(text));
                }
            );
        }

        [Fact]
        public void DynamicPropertyTextIsDeterministicPerRow()
        {
            var client = new FakeEverythingClient { PathCorpus = Corpus };
            var query = new SearchQuery("txt", SortBy.Name, false, false, false, false, false)
            {
                ExtraPropertyIds = new List<uint> { 13 },
            };

            var results = client.QueryRangeSync(query, 0, 10, default);

            var report = results.Single(row => row.FileName == "report.txt");
            Assert.Equal("prop-13:report.txt", report.DynamicProperties![13]);
        }

        [Fact]
        public void ExtraPropertyIdsParticipateInQueryEqualityByReference()
        {
            var query = new SearchQuery("txt", SortBy.Name, false, false, false, false, false);
            var withIds = query with { ExtraPropertyIds = new List<uint> { 25 } };
            var sameIdsAgain = withIds with { };

            Assert.NotEqual(query, withIds);
            Assert.Equal(withIds, sameIdsAgain);
            Assert.NotEqual(withIds, withIds with { ExtraPropertyIds = new List<uint> { 25 } });
        }

        [Fact]
        public void CorrectedFallbackQueryKeepsExtraPropertyIds()
        {
            var query = new SearchQuery("txt", SortBy.Name, false, false, false, false, false)
            {
                ExtraPropertyIds = new List<uint> { 25, 18 },
            };

            // The typo fallback corrects the search text with a `with` expression; the dynamic
            // property requests must survive it so columns stay populated on the fallback path.
            var corrected = query with
            {
                SearchText = "corrected",
            };

            Assert.Same(query.ExtraPropertyIds, corrected.ExtraPropertyIds);
            Assert.Equal("corrected", corrected.SearchText);
        }
    }
}
