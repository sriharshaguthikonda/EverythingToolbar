using System;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Select special result (RESULTS-018): top, bottom and random cover the whole list, most-run
    /// and last-run rank the scanned candidates, and nothing selectable gives -1.
    /// </summary>
    public sealed class SpecialResultSelectorTests
    {
        private static readonly SpecialResultCandidate[] Scanned =
        {
            new(0, 0, null),
            new(1, 7, new DateTime(2026, 1, 5, 10, 0, 0)),
            new(2, 7, new DateTime(2026, 2, 5, 10, 0, 0)),
            new(3, 3, new DateTime(2026, 3, 5, 10, 0, 0)),
        };

        [Fact]
        public void NothingToSelectGivesMinusOne()
        {
            foreach (SpecialResultKind kind in Enum.GetValues(typeof(SpecialResultKind)))
            {
                Assert.Equal(-1, SpecialResultSelector.Pick(kind, 0, Scanned));
                Assert.Equal(-1, SpecialResultSelector.Pick(kind, -1, Scanned));
            }
        }

        [Fact]
        public void TopAndBottomUseTheWholeCount()
        {
            var none = Array.Empty<SpecialResultCandidate>();
            Assert.Equal(0, SpecialResultSelector.Pick(SpecialResultKind.Top, 50000, none));
            Assert.Equal(49999, SpecialResultSelector.Pick(SpecialResultKind.Bottom, 50000, none));
        }

        [Fact]
        public void RandomUsesTheGivenSourceAndTheWholeCount()
        {
            var seen = -1;
            var index = SpecialResultSelector.Pick(
                SpecialResultKind.Random,
                50000,
                Array.Empty<SpecialResultCandidate>(),
                max =>
                {
                    seen = max;
                    return 12345;
                }
            );
            Assert.Equal(50000, seen);
            Assert.Equal(12345, index);
        }

        [Fact]
        public void RandomWithoutASourceStaysInsideTheList()
        {
            for (var i = 0; i < 20; i++)
                Assert.InRange(SpecialResultSelector.Pick(SpecialResultKind.Random, 7, Scanned), 0, 6);
        }

        [Fact]
        public void MostRunTakesTheFirstOfEqualCounts()
        {
            Assert.Equal(1, SpecialResultSelector.Pick(SpecialResultKind.MostRun, 4, Scanned));
        }

        [Fact]
        public void MostRunGivesMinusOneWhenNothingWasRun()
        {
            var neverRun = new[] { new SpecialResultCandidate(0, 0, null), new SpecialResultCandidate(1, 0, null) };
            Assert.Equal(-1, SpecialResultSelector.Pick(SpecialResultKind.MostRun, 2, neverRun));
        }

        [Fact]
        public void LastRunTakesTheNewest()
        {
            Assert.Equal(3, SpecialResultSelector.Pick(SpecialResultKind.LastRun, 4, Scanned));
        }

        [Fact]
        public void LastRunIgnoresItemsWithoutARunDate()
        {
            var dated = new DateTime(2026, 2, 5, 10, 0, 0);
            var mixed = new[] { new SpecialResultCandidate(0, 5, null), new SpecialResultCandidate(1, 0, dated) };
            Assert.Equal(1, SpecialResultSelector.Pick(SpecialResultKind.LastRun, 2, mixed));
            Assert.Equal(-1, SpecialResultSelector.Pick(SpecialResultKind.LastRun, 2, neverRun));
        }

        [Fact]
        public void UnknownKindGivesMinusOne()
        {
            Assert.Equal(-1, SpecialResultSelector.Pick((SpecialResultKind)99, 4, Scanned));
        }

        private static readonly SpecialResultCandidate[] neverRun = { new(0, 0, null), new(1, 0, null) };
    }
}
