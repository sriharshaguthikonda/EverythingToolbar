using System;
using System.Globalization;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Persisted normal-state placement of the expanded search window, in DIPs (the same
    /// units WPF's Left/Top/Width/Height already use, so no DPI conversion is needed).
    /// </summary>
    public readonly record struct WindowPlacement(int Left, int Top, int Width, int Height)
    {
        public static WindowPlacement Default => new WindowPlacement(0, 0, 1100, 700);
    }

    /// <summary>
    /// Pure parse/format/clamp rules for the persisted expanded-window placement string
    /// ("left,top,width,height"). Kept WPF-free so the restore clamping is unit-testable;
    /// the window itself only supplies the live virtual-screen bounds.
    /// </summary>
    public static class WindowPlacementStore
    {
        public const int MinWidth = 720;
        public const int MinHeight = 480;

        /// <summary>
        /// Parses a stored placement. Empty, malformed or non-positive-size values count as
        /// "not stored" so the window falls back to its XAML defaults.
        /// </summary>
        public static bool TryParse(string? stored, out WindowPlacement placement)
        {
            placement = WindowPlacement.Default;
            if (string.IsNullOrWhiteSpace(stored))
                return false;

            var parts = stored.Split(',');
            if (parts.Length != 4)
                return false;

            var values = new int[4];
            for (var i = 0; i < 4; i++)
            {
                if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out values[i]))
                    return false;
            }

            if (values[2] <= 0 || values[3] <= 0)
                return false;

            placement = new WindowPlacement(values[0], values[1], values[2], values[3]);
            return true;
        }

        public static string Format(WindowPlacement placement) =>
            string.Create(
                CultureInfo.InvariantCulture,
                $"{placement.Left},{placement.Top},{placement.Width},{placement.Height}"
            );

        /// <summary>
        /// Makes a stored placement safe for the CURRENT monitor layout: the size is kept
        /// between the minimum and the virtual screen, and the rect is shifted inside the
        /// virtual screen, so the window always restores on-screen after a monitor is
        /// disconnected or the display layout changes.
        /// </summary>
        public static WindowPlacement ClampToVirtualScreen(
            WindowPlacement placement,
            int virtualLeft,
            int virtualTop,
            int virtualWidth,
            int virtualHeight
        )
        {
            if (virtualWidth <= 0 || virtualHeight <= 0)
                return placement;

            var width = Math.Clamp(placement.Width, MinWidth, virtualWidth);
            var height = Math.Clamp(placement.Height, MinHeight, virtualHeight);

            var left = Math.Clamp(placement.Left, virtualLeft, virtualLeft + virtualWidth - width);
            var top = Math.Clamp(placement.Top, virtualTop, virtualTop + virtualHeight - height);

            return new WindowPlacement(left, top, width, height);
        }
    }
}
