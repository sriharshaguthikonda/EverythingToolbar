using System;
using System.Collections.Generic;

namespace EverythingToolbar.App.Search
{
    /// <summary>Which special result Edit > Select Special picks (RESULTS-018).</summary>
    public enum SpecialResultKind
    {
        Top,
        Bottom,
        MostRun,
        LastRun,
        Random,
    }

    /// <summary>One result's ranking facts. Group header rows are left out by the caller.</summary>
    public readonly record struct SpecialResultCandidate(int Index, uint RunCount, DateTime? DateRun);

    /// <summary>
    /// Pure Select Special (RESULTS-018) logic. Top, bottom and random use the whole result count;
    /// most-run and last-run rank only the scanned candidates. Returns -1 when nothing qualifies.
    /// </summary>
    public static class SpecialResultSelector
    {
        public static int Pick(
            SpecialResultKind kind,
            int totalCount,
            IReadOnlyList<SpecialResultCandidate> scanned,
            Func<int, int>? nextRandom = null
        )
        {
            if (totalCount <= 0)
                return -1;

            switch (kind)
            {
                case SpecialResultKind.Top:
                    return 0;
                case SpecialResultKind.Bottom:
                    return totalCount - 1;
                case SpecialResultKind.Random:
                    return (nextRandom ?? Random.Shared.Next)(totalCount);
                case SpecialResultKind.MostRun:
                {
                    var bestIndex = -1;
                    uint best = 0;
                    foreach (var candidate in scanned)
                    {
                        if (candidate.RunCount <= best)
                            continue;
                        best = candidate.RunCount;
                        bestIndex = candidate.Index;
                    }

                    return bestIndex;
                }
                case SpecialResultKind.LastRun:
                {
                    var bestIndex = -1;
                    long best = 0;
                    foreach (var candidate in scanned)
                    {
                        var ticks = candidate.DateRun?.Ticks ?? 0;
                        if (ticks <= best)
                            continue;
                        best = ticks;
                        bestIndex = candidate.Index;
                    }

                    return bestIndex;
                }
                default:
                    return -1;
            }
        }
    }
}
