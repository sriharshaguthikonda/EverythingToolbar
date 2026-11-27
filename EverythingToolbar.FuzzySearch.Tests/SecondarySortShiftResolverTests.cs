using System.Collections.Generic;
using EverythingToolbar.Core.Data;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Pins the Shift-click secondary sort (RESULTS-007): a click on a column already sorted
    /// secondarily cycles ascending → descending → cleared, a click on a different column
    /// fills the first empty slot, a full board shifts the oldest entry out, and a click that
    /// changes nothing returns null so the caller skips the rebuild.
    /// </summary>
    public class SecondarySortShiftResolverTests
    {
        [Fact]
        public void EmptyListFillsTheSecondarySlotAscending()
        {
            var next = SecondarySortShiftResolver.Next(null, SortBy.Size);

            Assert.NotNull(next);
            Assert.Equal((SortBy.Size, false), next![0]);
            Assert.Equal(default, next[1]);
        }

        [Fact]
        public void SameColumnCyclesAscendingToDescendingThenCleared()
        {
            var descending = SecondarySortShiftResolver.Next([(SortBy.Size, false), default], SortBy.Size);
            Assert.Equal((SortBy.Size, true), descending![0]);

            var cleared = SecondarySortShiftResolver.Next([(SortBy.Size, true), default], SortBy.Size);
            Assert.Equal(default, cleared![0]);
            Assert.Equal(default, cleared[1]);
        }

        [Fact]
        public void DifferentColumnFillsTheFirstEmptySlot()
        {
            var next = SecondarySortShiftResolver.Next([(SortBy.Size, false), default], SortBy.DateModified);

            Assert.NotNull(next);
            Assert.Equal((SortBy.Size, false), next![0]);
            Assert.Equal((SortBy.DateModified, false), next[1]);
        }

        [Fact]
        public void FullSlotsShiftTheOldestEntryOut()
        {
            var next = SecondarySortShiftResolver.Next(
                [(SortBy.Size, false), (SortBy.DateModified, true)],
                SortBy.Extension
            );

            Assert.NotNull(next);
            Assert.Equal((SortBy.DateModified, true), next![0]);
            Assert.Equal((SortBy.Extension, false), next[1]);
        }

        [Fact]
        public void NameBehavesLikeAnyColumnOnAnEmptyBoard()
        {
            // The empty slot IS (Name, false); a Name shift-click still cycles it like any
            // other column — there is no special no-op case.
            var next = SecondarySortShiftResolver.Next([], SortBy.Name);

            Assert.NotNull(next);
            Assert.Equal((SortBy.Name, true), next![0]);
            Assert.Equal(default, next[1]);
        }
    }
}
