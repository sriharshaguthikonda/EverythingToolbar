using System.Windows;

namespace EverythingToolbar.App
{
    /// <summary>
    /// Small modal dialog for Find and Select (RESULTS-017). Enter (IsDefault) confirms,
    /// Esc (IsCancel) cancels; OK stays disabled while the trimmed query is empty. Reuses
    /// the expanded window's theme via the AppWindow surface.
    /// </summary>
    public partial class FindDialog : Window
    {
        public FindDialog()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {
                QueryBox.Focus();
                QueryBox.SelectAll();
            };
        }

        /// <summary>The trimmed search text entered by the user.</summary>
        public string QueryText => QueryBox.Text.Trim();

        private void OnQueryTextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            OkButton.IsEnabled = QueryText.Length > 0;
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            if (QueryText.Length == 0)
                return;

            DialogResult = true;
        }
    }
}
