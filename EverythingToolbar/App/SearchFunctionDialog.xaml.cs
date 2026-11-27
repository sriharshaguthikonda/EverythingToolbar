using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using EverythingToolbar.App.Search;

namespace EverythingToolbar.App
{
    /// <summary>
    /// Searchable catalogue of every documented Everything 1.5 search function (SEARCH-047).
    /// Filtering matches the function name, its description or its example; the confirmed
    /// selection is inserted into the search box at the caret by the caller. Written without
    /// LINQ on purpose: the Release build's IDE0005 pass misreports the System.Linq using in
    /// generated-WPF contexts while the extension methods are genuinely needed.
    /// </summary>
    public partial class SearchFunctionDialog : Window
    {
        private sealed class FunctionEntry
        {
            public string Name { get; init; } = "";
            public string NameWithColon => Name + ":";
            public string Description { get; init; } = "";
            public string Example { get; init; } = "";
        }

        private readonly List<FunctionEntry> _allEntries;

        public SearchFunctionDialog()
        {
            InitializeComponent();

            _allEntries = new List<FunctionEntry>(SearchFunctionCatalog.All.Count);
            foreach (var function in SearchFunctionCatalog.All)
            {
                _allEntries.Add(
                    new FunctionEntry
                    {
                        Name = function.Name,
                        Description = function.Description,
                        Example = function.Example,
                    }
                );
            }

            FunctionList.ItemsSource = _allEntries;

            Loaded += (_, _) => FilterBox.Focus();
        }

        /// <summary>The confirmed function; null when nothing is selected.</summary>
        public SearchFunctionCatalog.SearchFunction? SelectedFunction
        {
            get
            {
                if (FunctionList.SelectedItems.Count == 0)
                    return null;

                var entry = (FunctionEntry)FunctionList.SelectedItems[0]!;
                foreach (var function in SearchFunctionCatalog.All)
                    if (function.Name == entry.Name)
                        return function;

                return null;
            }
        }

        private void OnFilterTextChanged(object sender, TextChangedEventArgs e)
        {
            var filter = FilterBox.Text.Trim();
            var selectedName = (FunctionList.SelectedItem as FunctionEntry)?.Name;

            List<FunctionEntry> filtered;
            if (string.IsNullOrEmpty(filter))
            {
                filtered = _allEntries;
            }
            else
            {
                filtered = new List<FunctionEntry>();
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

            FunctionList.ItemsSource = filtered;

            if (selectedName is not null)
            {
                foreach (var entry in FunctionList.Items)
                {
                    if (entry is FunctionEntry { Name: { } name } && name == selectedName)
                    {
                        FunctionList.SelectedItem = entry;
                        break;
                    }
                }
            }

            InsertButton.IsEnabled = FunctionList.SelectedItems.Count > 0;
        }

        private void OnFunctionListSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            InsertButton.IsEnabled = FunctionList.SelectedItems.Count > 0;
        }

        private void OnInsertClick(object sender, RoutedEventArgs e)
        {
            if (SelectedFunction is null)
                return;

            DialogResult = true;
        }
    }
}
