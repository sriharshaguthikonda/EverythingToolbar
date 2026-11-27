using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.App
{
    /// <summary>
    /// Searchable picker for the built-in Everything property catalogue (PROPERTY-012). Shows
    /// every built-in property that is not already an enabled dynamic column; the confirmed
    /// selection is returned as property ids and merged into the persisted column list. The
    /// filter narrows the full list in place and previously selected entries stay selected
    /// while they still match.
    /// </summary>
    public partial class PropertyPickerDialog : Window
    {
        private sealed class PickerEntry
        {
            public uint Id { get; init; }
            public string DisplayName { get; init; } = "";
            public string CanonicalName { get; init; } = "";
        }

        private readonly List<PickerEntry> _allEntries;
        private readonly bool _allowMultiple;

        /// <param name="enabledIds">Property ids already enabled as dynamic columns (hidden from the list).</param>
        /// <param name="allowMultiple">False for the Sort By Other... single-pick mode.</param>
        public PropertyPickerDialog(IReadOnlyList<uint> enabledIds, bool allowMultiple = true)
        {
            InitializeComponent();
            _allowMultiple = allowMultiple;
            PropertyList.SelectionMode = allowMultiple ? SelectionMode.Multiple : SelectionMode.Single;

            _allEntries = EverythingBuiltInProperties
                .All.Where(property =>
                    property.Id != DynamicPropertyColumnState.NamePropertyId
                    && property.Id != DynamicPropertyColumnState.PathPropertyId
                    && !enabledIds.Contains(property.Id)
                )
                .OrderBy(property => property.DisplayName, StringComparer.CurrentCultureIgnoreCase)
                .Select(property => new PickerEntry
                {
                    Id = property.Id,
                    DisplayName = property.DisplayName,
                    CanonicalName = property.CanonicalName,
                })
                .ToList();
            PropertyList.ItemsSource = _allEntries;
            OkButton.IsEnabled = false;

            Loaded += (_, _) => FilterBox.Focus();
        }

        /// <summary>Property ids the user confirmed; empty when nothing was selected.</summary>
        public IReadOnlyList<uint> SelectedIds =>
            PropertyList.SelectedItems.Cast<PickerEntry>().Select(entry => entry.Id).ToList();

        private void OnFilterTextChanged(object sender, TextChangedEventArgs e)
        {
            var filter = FilterBox.Text.Trim();
            var selectedIds = PropertyList.SelectedItems.Cast<PickerEntry>().Select(entry => entry.Id).ToHashSet();

            PropertyList.ItemsSource = string.IsNullOrEmpty(filter)
                ? _allEntries
                : _allEntries
                    .Where(entry =>
                        entry.DisplayName.Contains(filter, StringComparison.CurrentCultureIgnoreCase)
                        || entry.CanonicalName.Contains(filter, StringComparison.CurrentCultureIgnoreCase)
                    )
                    .ToList();

            foreach (var entry in PropertyList.Items.Cast<PickerEntry>().Where(entry => selectedIds.Contains(entry.Id)))
                PropertyList.SelectedItems.Add(entry);

            OkButton.IsEnabled = PropertyList.SelectedItems.Count > 0;
        }

        private void OnPropertyListSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OkButton.IsEnabled = PropertyList.SelectedItems.Count > 0;
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            if (SelectedIds.Count == 0)
                return;

            DialogResult = true;
        }
    }
}
