using System;
using System.Collections.Generic;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Zoom level of the standalone window (UI-007), in percent. Everything's zoom is a stepped
    /// scale: this helper walks those steps, keeps a persisted value inside the range and turns a
    /// level into the factor a layout is scaled by.
    /// </summary>
    public static class ZoomLevel
    {
        public const int DefaultPercent = 100;
        public const int MinPercent = 50;
        public const int MaxPercent = 300;

        /// <summary>The zoom steps in ascending order; a level between two steps rounds to the next step in the zoom direction.</summary>
        public static IReadOnlyList<int> Steps { get; } =
            new[] { 50, 67, 75, 80, 90, 100, 110, 125, 150, 175, 200, 250, 300 };

        /// <summary>Keeps a persisted zoom inside the range: anything outside snaps to the nearest bound.</summary>
        public static int Clamp(int percent) => Math.Clamp(percent, MinPercent, MaxPercent);

        /// <summary>
        /// One step up from <paramref name="percent"/>: the first step greater than it, or the top
        /// step when it is already at or above the top.
        /// </summary>
        public static int ZoomIn(int percent)
        {
            foreach (var step in Steps)
            {
                if (step > percent)
                    return step;
            }

            return Clamp(percent);
        }

        /// <summary>
        /// One step down from <paramref name="percent"/>: the last step smaller than it, or the
        /// bottom step when it is already at or below the bottom.
        /// </summary>
        public static int ZoomOut(int percent)
        {
            // Mirror of ZoomIn: walk Steps (ascending) and keep the largest step still below percent;
            // once a step reaches percent no later step can be smaller, so stop early. When nothing is
            // below percent we fall back to clamping, which snaps a value below the bottom up to it.
            var result = Clamp(percent);
            foreach (var step in Steps)
            {
                if (step < percent)
                    result = step;
                else
                    break;
            }

            return result;
        }

        /// <summary>The factor a layout is scaled by at this zoom: 150 percent → 1.5.</summary>
        public static double ToScaleFactor(int percent) => Clamp(percent) / 100.0;
    }
}
