using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using EverythingToolbar.Converters;
using EverythingToolbar.Markup;
using EverythingToolbar.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EverythingToolbar.Controls
{
    public partial class SearchBox
    {
        public static readonly DependencyProperty CornerRadiusRatioProperty = DependencyProperty.RegisterAttached(
            "CornerRadiusRatio",
            typeof(double),
            typeof(SearchBox),
            new PropertyMetadata(0.0, OnCornerRadiusRatioChanged)
        );

        public static double GetCornerRadiusRatio(DependencyObject element) =>
            (double)element.GetValue(CornerRadiusRatioProperty);

        public static void SetCornerRadiusRatio(DependencyObject element, double value) =>
            element.SetValue(CornerRadiusRatioProperty, value);

        private static void OnCornerRadiusRatioChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Border border)
                return;

            if (e.NewValue is double ratio && ratio > 0)
            {
                border.SetBinding(
                    Border.CornerRadiusProperty,
                    new Binding(nameof(Border.ActualHeight))
                    {
                        Source = border,
                        Converter = CornerRadiusFromHeightConverter.Instance,
                        ConverterParameter = ratio,
                    }
                );
            }
            else
            {
                BindingOperations.ClearBinding(border, Border.CornerRadiusProperty);
                border.SetResourceReference(Border.CornerRadiusProperty, "TextBoxCornerRadius");
            }
        }

        public static readonly DependencyProperty LeadingContentProperty = DependencyProperty.RegisterAttached(
            "LeadingContent",
            typeof(object),
            typeof(SearchBox),
            new PropertyMetadata(null)
        );

        public static object? GetLeadingContent(DependencyObject element) => element.GetValue(LeadingContentProperty);

        public static void SetLeadingContent(DependencyObject element, object? value) =>
            element.SetValue(LeadingContentProperty, value);

        public static readonly DependencyProperty TrailingContentProperty = DependencyProperty.RegisterAttached(
            "TrailingContent",
            typeof(object),
            typeof(SearchBox),
            new PropertyMetadata(null)
        );

        public static object? GetTrailingContent(DependencyObject element) => element.GetValue(TrailingContentProperty);

        public static void SetTrailingContent(DependencyObject element, object? value) =>
            element.SetValue(TrailingContentProperty, value);

        public static readonly DependencyProperty SearchTermProperty = DependencyProperty.Register(
            nameof(SearchTerm),
            typeof(string),
            typeof(SearchBox),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnSearchTermPropertyChanged
            )
        );

        public string SearchTerm
        {
            get => (string)GetValue(SearchTermProperty);
            set => SetValue(SearchTermProperty, value);
        }

        private static void OnSearchTermPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SearchBox searchBox && e.NewValue is string newValue)
            {
                if (searchBox.TextBox.Text == newValue)
                    return;

                searchBox._isInternalTextChange = true;
                try
                {
                    searchBox.TextBox.Text = newValue;
                    searchBox.TextBox.CaretIndex = searchBox.TextBox.Text.Length;
                }
                finally
                {
                    searchBox._isInternalTextChange = false;
                }
            }
        }

        private bool _isInternalTextChange;
        private SearchBoxViewModel _viewModel = null!;
        private bool _hasViewModel;

        public SearchBox()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;

            InputMethod.SetPreferredImeState(this, InputMethodState.DoNotCare);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!_hasViewModel)
            {
                _viewModel = WindowServiceContext.GetRequiredProvider(this).GetRequiredService<SearchBoxViewModel>();
                DataContext = _viewModel;
                _hasViewModel = true;
            }

            _viewModel.Settings.PropertyChanged -= OnSettingsChanged;
            _viewModel.Settings.PropertyChanged += OnSettingsChanged;
            UpdateQuickTogglesVisibility();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_hasViewModel)
                _viewModel.Settings.PropertyChanged -= OnSettingsChanged;
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isInternalTextChange)
                return;

            if (_hasViewModel && _viewModel.Settings.IsSearchAsYouType)
            {
                SearchTerm = TextBox.Text;
            }
        }

        private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
        {
            if (!_hasViewModel)
                return;

            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.Up)
            {
                UpdateSearchTerm(_viewModel.PreviousHistoryTerm());
                e.Handled = true;
                return;
            }
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.Down)
            {
                UpdateSearchTerm(_viewModel.NextHistoryTerm());
                e.Handled = true;
                return;
            }
            if (
                Keyboard.Modifiers == ModifierKeys.None
                && e.Key == Key.Enter
                && !_viewModel.Settings.IsSearchAsYouType
                && SearchTerm != TextBox.Text
            )
            {
                SearchTerm = TextBox.Text;
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Escape)
            {
                Keyboard.ClearFocus();
                _viewModel.Dismiss();
                e.Handled = true;
                return;
            }

            if (_viewModel.TryHandleResultsGesture(e.Key, e.SystemKey, Keyboard.Modifiers))
                e.Handled = true;
        }

        private void UpdateSearchTerm(string newSearchTerm)
        {
            _isInternalTextChange = true;
            TextBox.Text = newSearchTerm;
            TextBox.CaretIndex = TextBox.Text.Length;
            SearchTerm = newSearchTerm;
            _isInternalTextChange = false;
        }

        private void OnClearClicked(object sender, RoutedEventArgs e)
        {
            UpdateSearchTerm(string.Empty);
            TextBox.Focus();
            e.Handled = true;
        }

        /// <summary>
        /// Drag and drop onto the search box (UI-044): dropping a file searches for its exact
        /// file name (Everything parity); a text drop searches for the text itself.
        /// </summary>
        private void OnDrop(object sender, DragEventArgs e)
        {
            string? term = null;
            if (
                e.Data.GetDataPresent(DataFormats.FileDrop)
                && e.Data.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } paths
            )
                term = System.IO.Path.GetFileName(paths[0].TrimEnd('\\'));
            else if (e.Data.GetDataPresent(DataFormats.UnicodeText))
                term = e.Data.GetData(DataFormats.UnicodeText) as string;

            if (string.IsNullOrEmpty(term))
                return;

            UpdateSearchTerm(term);
            TextBox.Focus();
            TextBox.CaretIndex = TextBox.Text.Length;
            e.Handled = true;
        }

        private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ISettings.IsShowQuickToggles))
                UpdateQuickTogglesVisibility();
        }

        private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
        {
            UpdateQuickTogglesVisibility();
        }

        private void UpdateQuickTogglesVisibility()
        {
            if (_hasViewModel)
                QuickToggleButtons.Visibility =
                    _viewModel.Settings.IsShowQuickToggles && ActualWidth > 200
                        ? Visibility.Visible
                        : Visibility.Collapsed;
        }

        public new void Focus()
        {
            if (PresentationSource.FromVisual(TextBox) is HwndSource hwnd)
            {
                NativeMethods.ForciblySetForegroundWindow(hwnd.Handle);
            }

            TextBox.Focus();
            Keyboard.Focus(TextBox);
        }

        private void OnGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            TextBox.SelectAll();
            if (_hasViewModel)
                _viewModel.NotifySearchBoxFocused();
        }

        private void OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (_hasViewModel && e.NewFocus == null) // New focus outside application
            {
                _viewModel.NotifyFocusLostToOutside();
            }
        }

        private void SelectivelyIgnoreMouseButton(object sender, MouseButtonEventArgs e)
        {
            if (sender is TextBox { IsKeyboardFocusWithin: false } textBox)
            {
                e.Handled = true;
                textBox.Focus();
            }
        }

        private void OnPasteClicked(object sender, RoutedEventArgs args)
        {
            TextBox.Paste();
        }

        /// <summary>Paste and Search (UI-026): replaces the search term with the clipboard text.</summary>
        private void OnPasteAndSearchClicked(object sender, RoutedEventArgs args)
        {
            if (System.Windows.Clipboard.ContainsText())
                UpdateSearchTerm(System.Windows.Clipboard.GetText());

            TextBox.Focus();
            TextBox.CaretIndex = TextBox.Text.Length;
            args.Handled = true;
        }

        /// <summary>
        /// Insert Function (SEARCH-047): opens the catalogue dialog and inserts the
        /// chosen function with its colon at the caret, so the user only types the
        /// value. Focus returns to the box either way.
        /// </summary>
        private void OnInsertFunctionClicked(object sender, RoutedEventArgs args)
        {
            var dialog = new SearchFunctionDialog { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true && dialog.SelectedFunction is { } function)
            {
                var (text, caret) = SearchTextInsertion.InsertAtCaret(
                    TextBox.Text,
                    TextBox.CaretIndex,
                    function.Name + ":"
                );
                _isInternalTextChange = true;
                TextBox.Text = text;
                TextBox.CaretIndex = caret;
                SearchTerm = text;
                _isInternalTextChange = false;
            }

            TextBox.Focus();
            args.Handled = true;
        }

        /// <summary>
        /// Insert Modifier (SEARCH-037): opens the modifier reference catalogue and inserts
        /// the chosen modifier with its colon at the caret. Focus returns to the box either way.
        /// </summary>
        private void OnInsertModifierClicked(object sender, RoutedEventArgs args)
        {
            var dialog = new SearchModifierDialog { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true && dialog.SelectedModifier is { } modifier)
            {
                var (text, caret) = SearchTextInsertion.InsertAtCaret(
                    TextBox.Text,
                    TextBox.CaretIndex,
                    modifier.Name + ":"
                );
                _isInternalTextChange = true;
                TextBox.Text = text;
                TextBox.CaretIndex = caret;
                SearchTerm = text;
                _isInternalTextChange = false;
            }

            TextBox.Focus();
            args.Handled = true;
        }

        private void OnCopyClicked(object sender, RoutedEventArgs args)
        {
            TextBox.Copy();
        }

        private void OnCutClicked(object sender, RoutedEventArgs args)
        {
            TextBox.Cut();
        }
    }
}
