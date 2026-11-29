using System;
using System.Windows;
using System.Windows.Controls;

namespace EverythingToolbar.App
{
    /// <summary>
    /// Set File Time (ACTION-013): for the created, modified and accessed timestamp the user picks
    /// No change, another timestamp of the same file, Now, or a custom date and time. OK exposes
    /// the plan through <see cref="Plan"/>; the caller applies it to the selected items.
    /// </summary>
    public partial class SetFileTimeDialog : Window
    {
        private sealed class TimestampGroup
        {
            public required RadioButton NoChange { get; init; }
            public required RadioButton DateCreated { get; init; }
            public required RadioButton DateModified { get; init; }
            public required RadioButton DateAccessed { get; init; }
            public required RadioButton Now { get; init; }
            public required RadioButton Custom { get; init; }
            public required DatePicker Picker { get; init; }
            public required TextBox Time { get; init; }

            public FileTimeResolver.TimeSource Source()
            {
                if (DateCreated.IsChecked == true)
                    return FileTimeResolver.TimeSource.DateCreated;
                if (DateModified.IsChecked == true)
                    return FileTimeResolver.TimeSource.DateModified;
                if (DateAccessed.IsChecked == true)
                    return FileTimeResolver.TimeSource.DateAccessed;
                if (Now.IsChecked == true)
                    return FileTimeResolver.TimeSource.Now;
                if (Custom.IsChecked == true)
                    return FileTimeResolver.TimeSource.Custom;

                return FileTimeResolver.TimeSource.NoChange;
            }

            public DateTime CustomUtc()
            {
                var date = Picker.SelectedDate ?? DateTime.Today;
                if (!TimeSpan.TryParse(Time.Text, out var time))
                    time = TimeSpan.Zero;

                return DateTime.SpecifyKind(date.Date + time, DateTimeKind.Utc);
            }
        }

        private readonly TimestampGroup _created;
        private readonly TimestampGroup _modified;
        private readonly TimestampGroup _accessed;

        public SetFileTimeDialog()
        {
            InitializeComponent();

            var now = DateTime.Now;
            _created = AddGroup("Date created", now);
            _modified = AddGroup("Date modified", now);
            _accessed = AddGroup("Date accessed", now);
            Loaded += (_, _) => _modified.NoChange.Focus();
        }

        /// <summary>The choices made in the dialog.</summary>
        public FileTimeResolver.Plan Plan =>
            new(
                _created.Source(),
                _modified.Source(),
                _accessed.Source(),
                _created.CustomUtc(),
                _modified.CustomUtc(),
                _accessed.CustomUtc()
            );

        private static RadioButton Radio(string group, string text, bool isChecked)
        {
            return new RadioButton
            {
                GroupName = group,
                Content = text,
                IsChecked = isChecked,
                Margin = new Thickness(0, 0, 12, 0),
                VerticalContentAlignment = VerticalAlignment.Center,
            };
        }

        private TimestampGroup AddGroup(string header, DateTime now)
        {
            var picker = new DatePicker
            {
                Width = 140,
                SelectedDate = now.Date,
                IsEnabled = false,
            };
            var time = new TextBox
            {
                Width = 80,
                Margin = new Thickness(8, 0, 0, 0),
                Text = now.ToString("HH:mm:ss"),
                IsEnabled = false,
            };
            var group = new TimestampGroup
            {
                NoChange = Radio(header, "No change", true),
                DateCreated = Radio(header, "Date created", false),
                DateModified = Radio(header, "Date modified", false),
                DateAccessed = Radio(header, "Date accessed", false),
                Now = Radio(header, "Now", false),
                Custom = Radio(header, "Custom:", false),
                Picker = picker,
                Time = time,
            };

            var choices = new StackPanel { Orientation = Orientation.Horizontal };
            choices.Children.Add(group.NoChange);
            choices.Children.Add(group.DateCreated);
            choices.Children.Add(group.DateModified);
            choices.Children.Add(group.DateAccessed);
            choices.Children.Add(group.Now);

            var custom = new StackPanel { Margin = new Thickness(0, 6, 0, 0), Orientation = Orientation.Horizontal };
            custom.Children.Add(group.Custom);
            custom.Children.Add(picker);
            custom.Children.Add(time);

            var panel = new StackPanel();
            panel.Children.Add(choices);
            panel.Children.Add(custom);
            GroupsHost.Children.Add(
                new GroupBox
                {
                    Header = header,
                    Content = panel,
                    Margin = new Thickness(0, 4, 0, 4),
                }
            );

            foreach (
                var radio in new[]
                {
                    group.NoChange,
                    group.DateCreated,
                    group.DateModified,
                    group.DateAccessed,
                    group.Now,
                    group.Custom,
                }
            )
            {
                radio.Checked += (_, _) =>
                {
                    picker.IsEnabled = group.Custom.IsChecked == true;
                    time.IsEnabled = group.Custom.IsChecked == true;
                };
            }

            return group;
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
