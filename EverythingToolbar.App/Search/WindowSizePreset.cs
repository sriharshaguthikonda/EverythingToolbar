using System.Globalization;

namespace EverythingToolbar.App.Search
{
    /// <summary>One window size preset (UI-006): a width/height pair parsed from "w,h".</summary>
    public readonly record struct WindowSizePreset(double Width, double Height)
    {
        public static bool TryParse(string value, out WindowSizePreset preset)
        {
            preset = default;
            var parts = value.Split(',');
            if (parts.Length != 2)
                return false;

            if (
                !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var width)
                || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var height)
                || width < 100
                || height < 100
            )
                return false;

            preset = new WindowSizePreset(width, height);
            return true;
        }

        /// <summary>Everything's Alt+1..3 window sizes (UI-006). Null for any other number.</summary>
        public static WindowSizePreset? FromShortcut(int number)
        {
            return number switch
            {
                1 => new WindowSizePreset(512, 398),
                2 => new WindowSizePreset(640, 497),
                3 => new WindowSizePreset(768, 597),
                _ => null,
            };
        }
    }
}
