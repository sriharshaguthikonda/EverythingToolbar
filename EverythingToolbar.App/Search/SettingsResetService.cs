using System;
using System.Linq;
using System.Reflection;
using Config.Net;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Restore default settings (SETTINGS-029): writes every IToolbarSettings property back to
    /// the DefaultValue declared on its Config.Net [Option] attribute. Pure logic so the reset
    /// scope is unit-testable; the proxy persists each written value to the ini source.
    /// </summary>
    public static class SettingsResetService
    {
        /// <summary>
        /// Resets every setting that declares a DefaultValue and returns how many were written.
        /// Properties without a DefaultValue (none today) are left untouched.
        /// </summary>
        public static int ResetToDefaults(ISettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            var changed = 0;
            foreach (var property in typeof(IToolbarSettings).GetProperties())
            {
                var option = property.GetCustomAttributes(inherit: false).OfType<OptionAttribute>().FirstOrDefault();
                if (option?.DefaultValue == null)
                    continue;

                property.SetValue(settings, option.DefaultValue);
                changed++;
            }

            return changed;
        }
    }
}
