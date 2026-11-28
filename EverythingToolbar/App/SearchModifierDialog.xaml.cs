using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace EverythingToolbar.App
{
    /// <summary>
    /// Searchable catalogue of every documented Everything 1.5 search modifier (SEARCH-037).
    /// Filtering matches the modifier name, its description or its example; the confirmed
    /// selection is inserted into the search box at the caret by the caller. Written without
    /// LINQ on purpose: the Release build's IDE0005 pass misreports the System.Linq using in
    /// generated-WPF contexts while the extension methods are genuinely needed.
    /// </summary>
    public partial class SearchModifierDialog : Window
    {
        private sealed class ModifierEntry
        {
            public string Name { get; init; } = "";
            public string NameWithColon => Name + ":";
            public string Description { get; init; } = "";
            public string Example { get; init; } = "";
        }

        private readonly List<ModifierEntry> _allEntries;

        public SearchModifierDialog()
        {
            InitializeComponent();

            _allEntries = new List<ModifierEntry>(SearchModifierCatalog.All.Count);
            foreach (var modifier in SearchModifierCatalog.All)
            {
                _allEntries.Add(
                    new ModifierEntry
                    {
                        Name = modifier.Name,
                        Description = modifier.Description,
                        Example = modifier.Example,
                    }
                );
            }

            ModifierList.ItemsSource = _allEntries;

            Loaded += (_, _) => FilterBox.Focus();
        }

        /// <summary>The confirmed modifier; null when nothing is selected.</summary>
        public SearchModifierCatalog.SearchModifier? SelectedModifier
        {
            get
            {
                if (ModifierList.SelectedItems.Count == 0)
                    return null;

                var entry = (ModifierEntry)ModifierList.SelectedItems[0]!;
                foreach (var modifier in SearchModifierCatalog.All)
                    if (modifier.Name == entry.Name)
                        return modifier;

                return null;
            }
        }

        private void OnFilterTextChanged(object sender, TextChangedEventArgs e)
        {
            var filter = FilterBox.Text.Trim();
            var selectedName = (ModifierList.SelectedItem as ModifierEntry)?.Name;

            List<ModifierEntry> filtered;
            if (string.IsNullOrEmpty(filter))
            {
                filtered = _allEntries;
            }
            else
            {
                filtered = new List<ModifierEntry>();
                foreach (var entry in _allEntries)
                {
                    if (
                        entry.Name.Contains(filter, StringComparison.CurrentCultureIgnoreCase)
                        || entry.Description.Contains(filter, StringComparison.CurrentCultureIgnoreCase)
                        || entry.Example.Contains(filter, StringComparison.CurrentCultureIgnoreCase)
                    )
                        filtered.Add(entry);
                }
            }

            ModifierList.ItemsSource = filtered;

            if (selectedName is not null)
            {
                foreach (var entry in ModifierList.Items)
                {
                    if (entry is ModifierEntry { Name: { } name } && name == selectedName)
                    {
                        ModifierList.SelectedItem = entry;
                        break;
                    }
                }
            }

            InsertButton.IsEnabled = ModifierList.SelectedItems.Count > 0;
        }

        private void OnModifierListSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            InsertButton.IsEnabled = ModifierList.SelectedItems.Count > 0;
        }

        private void OnInsertClick(object sender, RoutedEventArgs e)
        {
            if (SelectedModifier is null)
                return;

            DialogResult = true;
        }
    }
}
