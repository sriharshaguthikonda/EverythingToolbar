using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;

namespace EverythingToolbar.App
{
    /// <summary>
    /// Form-based Advanced Search dialog (v1, English-only strings). Composes an Everything
    /// 1.5 query string via <see cref="AdvancedSearchQuery.Compose"/> and assigns it to
    /// SearchState.SearchTerm, which rebuilds the search session in whichever window is
    /// active (self-contained syntax, works in the popup and the expanded window alike).
    /// Validates size units and range order before searching. Clear empties all fields;
    /// Esc (IsCancel) closes without searching.
    /// </summary>
    public partial class AdvancedSearchDialog : Window
    {
        private const int CurrentFormStateVersion = 1;
        private const int SizeUnitCount = 4;
        private static readonly JsonSerializerOptions FormStateJsonOptions = new()
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        };

        private readonly SearchState _searchState;
        private readonly ISettings _settings;
        private bool _initialized;
        private bool _draftChanged;

        public AdvancedSearchDialog(SearchState searchState, ISettings settings)
        {
            InitializeComponent();
            _searchState = searchState;
            _settings = settings;
            RestoreFormState();
            _initialized = true;
            Closed += OnDialogClosed;
            UpdateSearchEnabled();
        }

        /// <summary>The fields as currently entered (empty/whitespace text becomes null).</summary>
        public AdvancedSearchFields CollectFields()
        {
            return new AdvancedSearchFields(
                Filename: NullIfEmpty(FilenameBox.Text),
                PathContains: NullIfEmpty(PathBox.Text),
                Extension: NullIfEmpty(ExtensionBox.Text),
                SizeMinBytes: ParseBytes(SizeMinBox.Text, SizeMinUnit.SelectedIndex),
                SizeMaxBytes: ParseBytes(SizeMaxBox.Text, SizeMaxUnit.SelectedIndex),
                DateModifiedFrom: DateModifiedFromPicker.SelectedDate,
                DateModifiedTo: DateModifiedToPicker.SelectedDate,
                DateCreatedFrom: DateCreatedFromPicker.SelectedDate,
                DateCreatedTo: DateCreatedToPicker.SelectedDate,
                Attributes: NullIfEmpty(AttributesBox.Text)
            );
        }

        private void OnFieldTextChanged(object sender, TextChangedEventArgs e)
        {
            MarkDraftChanged();
            UpdateSearchEnabled();
        }

        private void OnFieldDateChanged(object? sender, SelectionChangedEventArgs e)
        {
            MarkDraftChanged();
            UpdateSearchEnabled();
        }

        private void OnSizeUnitChanged(object sender, SelectionChangedEventArgs e)
        {
            MarkDraftChanged();
            UpdateSearchEnabled();
        }

        private void MarkDraftChanged()
        {
            if (_initialized)
                _draftChanged = true;
        }

        private void UpdateSearchEnabled()
        {
            if (!_initialized)
                return;
            var error = ValidateFields();
            ValidationMessage.Text = error ?? "";
            SearchButton.IsEnabled = error is null && AdvancedSearchQuery.Compose(CollectFields()) is not null;
        }

        private string? ValidateFields()
        {
            if (!AdvancedSearchQuery.TryParseSize(SizeMinBox.Text, UnitMultiplier(SizeMinUnit.SelectedIndex), out _))
                return "Minimum size must be non-negative, fit in 64-bit bytes, and resolve to whole bytes.";
            if (!AdvancedSearchQuery.TryParseSize(SizeMaxBox.Text, UnitMultiplier(SizeMaxUnit.SelectedIndex), out _))
                return "Maximum size must be non-negative, fit in 64-bit bytes, and resolve to whole bytes.";
            return AdvancedSearchQuery.GetValidationError(CollectFields());
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            UpdateSearchEnabled();
            if (!SearchButton.IsEnabled)
                return;
            var query = AdvancedSearchQuery.Compose(CollectFields());
            System.Diagnostics.Debug.Assert(query is not null, "Search is disabled while all fields are empty.");
            if (query is null)
                return;

            _searchState.SearchTerm = query;
            DialogResult = true;
        }

        private void OnClearClick(object sender, RoutedEventArgs e)
        {
            // Clear is an explicit user action, including when the fields are already empty.
            // This lets the user replace an unsupported or malformed saved draft with a clean one.
            MarkDraftChanged();
            FilenameBox.Text = "";
            PathBox.Text = "";
            ExtensionBox.Text = "";
            SizeMinBox.Text = "";
            SizeMaxBox.Text = "";
            SizeMinUnit.SelectedIndex = 0;
            SizeMaxUnit.SelectedIndex = 0;
            AttributesBox.Text = "";
            DateModifiedFromPicker.SelectedDate = null;
            DateModifiedToPicker.SelectedDate = null;
            DateCreatedFromPicker.SelectedDate = null;
            DateCreatedToPicker.SelectedDate = null;

            UpdateSearchEnabled();
        }

        private void RestoreFormState()
        {
            var serialized = _settings.LastAdvancedSearchFormState;
            if (string.IsNullOrWhiteSpace(serialized))
                return;

            PersistedFormState? state;
            try
            {
                state = JsonSerializer.Deserialize<PersistedFormState>(serialized, FormStateJsonOptions);
            }
            catch (JsonException)
            {
                // Leave the stored value alone. A later user edit can replace it deliberately.
                return;
            }
            catch (NotSupportedException)
            {
                // Leave the stored value alone. A later user edit can replace it deliberately.
                return;
            }

            if (
                state is null
                || state.Version != CurrentFormStateVersion
                || !IsValidUnitIndex(state.SizeMinUnitIndex)
                || !IsValidUnitIndex(state.SizeMaxUnitIndex)
            )
            {
                // Unsupported versions, unknown members, and invalid units are preserved until
                // the user edits or clears the form.
                return;
            }

            FilenameBox.Text = state.Filename ?? "";
            PathBox.Text = state.PathContains ?? "";
            ExtensionBox.Text = state.Extension ?? "";
            SizeMinBox.Text = state.SizeMin ?? "";
            SizeMaxBox.Text = state.SizeMax ?? "";
            SizeMinUnit.SelectedIndex = state.SizeMinUnitIndex;
            SizeMaxUnit.SelectedIndex = state.SizeMaxUnitIndex;
            DateModifiedFromPicker.SelectedDate = state.DateModifiedFrom;
            DateModifiedToPicker.SelectedDate = state.DateModifiedTo;
            DateCreatedFromPicker.SelectedDate = state.DateCreatedFrom;
            DateCreatedToPicker.SelectedDate = state.DateCreatedTo;
            AttributesBox.Text = state.Attributes ?? "";
        }

        private void OnDialogClosed(object? sender, EventArgs e)
        {
            if (_draftChanged)
            {
                _settings.LastAdvancedSearchFormState = JsonSerializer.Serialize(
                    new PersistedFormState
                    {
                        Version = CurrentFormStateVersion,
                        Filename = FilenameBox.Text,
                        PathContains = PathBox.Text,
                        Extension = ExtensionBox.Text,
                        SizeMin = SizeMinBox.Text,
                        SizeMinUnitIndex = SizeMinUnit.SelectedIndex,
                        SizeMax = SizeMaxBox.Text,
                        SizeMaxUnitIndex = SizeMaxUnit.SelectedIndex,
                        DateModifiedFrom = DateModifiedFromPicker.SelectedDate,
                        DateModifiedTo = DateModifiedToPicker.SelectedDate,
                        DateCreatedFrom = DateCreatedFromPicker.SelectedDate,
                        DateCreatedTo = DateCreatedToPicker.SelectedDate,
                        Attributes = AttributesBox.Text,
                    },
                    FormStateJsonOptions
                );
            }
        }

        private static bool IsValidUnitIndex(int index) => index >= 0 && index < SizeUnitCount;

        private sealed class PersistedFormState
        {
            public int Version { get; init; }
            public string? Filename { get; init; }
            public string? PathContains { get; init; }
            public string? Extension { get; init; }
            public string? SizeMin { get; init; }
            public int SizeMinUnitIndex { get; init; }
            public string? SizeMax { get; init; }
            public int SizeMaxUnitIndex { get; init; }
            public DateTime? DateModifiedFrom { get; init; }
            public DateTime? DateModifiedTo { get; init; }
            public DateTime? DateCreatedFrom { get; init; }
            public DateTime? DateCreatedTo { get; init; }
            public string? Attributes { get; init; }
        }

        private static string? NullIfEmpty(string text)
        {
            var trimmed = text.Trim();
            return trimmed.Length == 0 ? null : trimmed;
        }

        private static long UnitMultiplier(int selectedIndex) =>
            selectedIndex switch
            {
                1 => 1024L,
                2 => 1024L * 1024,
                3 => 1024L * 1024 * 1024,
                _ => 1L,
            };

        private static long? ParseBytes(string text, int unitIndex) =>
            AdvancedSearchQuery.TryParseSize(text, UnitMultiplier(unitIndex), out var bytes) ? bytes : null;
    }
}
