using System;

namespace EverythingToolbar.Core.Data
{
    /// <summary>
    /// Shared display formats for the result columns (RESULTS-029, RESULTS-034). The date format
    /// is a .NET format string; "g" (system short date and time) is the default. Raised whenever a
    /// format changes, for callers that want to know.
    /// </summary>
    public static class DisplayFormats
    {
        public const string DefaultDateFormat = "g";

        private static string _dateFormat = DefaultDateFormat;

        public static string DateFormat
        {
            get => _dateFormat;
            set
            {
                var next = string.IsNullOrWhiteSpace(value) ? DefaultDateFormat : value;
                if (_dateFormat == next)
                    return;

                _dateFormat = next;
                RaiseChanged();
            }
        }

        public static event EventHandler? Changed;

        internal static void RaiseChanged() => Changed?.Invoke(null, EventArgs.Empty);
    }
}
