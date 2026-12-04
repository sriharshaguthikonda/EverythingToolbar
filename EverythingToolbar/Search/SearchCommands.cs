using System;
using System.Windows.Input;
using EverythingToolbar.Core.Data;

namespace EverythingToolbar.Search
{
    public sealed class SearchCommands
    {
        private readonly SearchSession _session;
        private readonly SearchResultActions _actions;
        private readonly CustomActionService _customActions;
        private readonly SearchWindowController _controller;
        private readonly ISettings _settings;
        private readonly SearchState _searchState;

        public SearchCommands(
            SearchSession session,
            SearchResultActions actions,
            CustomActionService customActions,
            SearchWindowController controller,
            ISettings settings,
            SearchState searchState
        )
        {
            _session = session;
            _actions = actions;
            _customActions = customActions;
            _controller = controller;
            _settings = settings;
            _searchState = searchState;
        }

        public bool TranslateResultsGesture(Key key, Key systemKey, ModifierKeys modifiers, bool fromSearchBox)
        {
            if (key == Key.F5 && modifiers == ModifierKeys.None)
            {
                _session.Refresh();
                return true;
            }
            if (key == Key.Enter && modifiers == ModifierKeys.None)
            {
                if (_session.SelectedResult == null)
                {
                    _session.MoveDown();
                    SyncFocusToSelection();
                }
                else
                {
                    OpenSelected();
                }
                return true;
            }
            if (key == Key.Enter && modifiers == ModifierKeys.Control)
            {
                OpenSelectedPath();
                return true;
            }
            if (key == Key.Enter && modifiers == ModifierKeys.Shift)
            {
                ShowSelectedInEverything();
                return true;
            }
            if (key == Key.Enter && modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
            {
                RunSelectedAsAdmin();
                return true;
            }
            if ((key == Key.Enter || systemKey == Key.Enter) && modifiers == ModifierKeys.Alt)
            {
                ShowSelectedProperties();
                return true;
            }

            if (modifiers == ModifierKeys.Control && key == Key.I)
            {
                _searchState.IsMatchCase = !_searchState.IsMatchCase;
                return true;
            }
            if (modifiers == ModifierKeys.Control && key == Key.B)
            {
                _searchState.IsMatchWholeWord = !_searchState.IsMatchWholeWord;
                return true;
            }
            if (modifiers == ModifierKeys.Control && key == Key.U)
            {
                _searchState.IsMatchPath = !_searchState.IsMatchPath;
                return true;
            }
            if (modifiers == ModifierKeys.Control && key == Key.R)
            {
                _searchState.IsRegExEnabled = !_searchState.IsRegExEnabled;
                return true;
            }

            if (modifiers == ModifierKeys.Control && key is >= Key.D0 and <= Key.D9)
            {
                var index = key == Key.D0 ? 9 : key - Key.D1;
                _searchState.SelectFilterFromIndex(index);
                return true;
            }

            if (key == Key.Tab && modifiers is ModifierKeys.None or ModifierKeys.Shift)
            {
                _searchState.CycleFilters(modifiers == ModifierKeys.Shift ? -1 : 1);
                return true;
            }

            switch (key)
            {
                case Key.Up when CanArrowNavigate(modifiers, fromSearchBox):
                    _session.MoveUp();
                    break;
                case Key.Down when CanArrowNavigate(modifiers, fromSearchBox):
                    _session.MoveDown();
                    break;
                case Key.PageUp when CanArrowNavigate(modifiers, fromSearchBox):
                    _session.PageUp();
                    break;
                case Key.PageDown when CanArrowNavigate(modifiers, fromSearchBox):
                    _session.PageDown();
                    break;
                case Key.Home when CanHomeEndNavigate(modifiers, fromSearchBox):
                    _session.SelectFirst();
                    break;
                case Key.End when CanHomeEndNavigate(modifiers, fromSearchBox):
                    _session.SelectLast();
                    break;
                default:
                    return false;
            }

            SyncFocusToSelection();
            return true;
        }

        private static bool CanArrowNavigate(ModifierKeys modifiers, bool fromSearchBox) =>
            !fromSearchBox || modifiers == ModifierKeys.None;

        private bool CanHomeEndNavigate(ModifierKeys modifiers, bool fromSearchBox) =>
            !fromSearchBox || (modifiers != ModifierKeys.Shift && _settings.IsHomeEndNavigateResults);

        private void SyncFocusToSelection()
        {
            if (_session.KeepSearchBoxFocused)
                return;

            if (_session.SelectedIndex < 0)
                _controller.FocusSearchBox();
            else
                _controller.FocusSelectedResult();
        }

        public void OpenSelected(SearchResult? target = null) =>
            Act(target, RunOrOpen, hide: true, clearSelection: true);

        public void OpenSelectedPath(SearchResult? target = null) =>
            Act(target, _actions.OpenPath, hide: true, clearSelection: true);

        public void RunSelectedAsAdmin(SearchResult? target = null) =>
            Act(target, _actions.RunAsAdmin, hide: true, clearSelection: true);

        public void PlaySelected(SearchResult? target = null) =>
            Act(target, item => _actions.RunVerb(item, "play"), hide: true, clearSelection: false);

        public void PrintSelected(SearchResult? target = null) =>
            Act(target, item => _actions.RunVerb(item, "print"), hide: true, clearSelection: false);

        public void ShowSelectedProperties(SearchResult? target = null) =>
            Act(target, _actions.ShowProperties, hide: true, clearSelection: true);

        public void OpenSelectedWith(SearchResult? target = null) =>
            Act(target, _actions.OpenWith, hide: true, clearSelection: true);

        public void ShowSelectedInEverything(SearchResult? target = null) =>
            Act(target, _actions.ShowInEverything, hide: true, clearSelection: true);

        public void CopySelected(SearchResult? target = null) =>
            Act(target, _actions.CopyToClipboard, hide: false, clearSelection: false);

        public void CopySelectedPath(SearchResult? target = null) =>
            Act(target, _actions.CopyPathToClipboard, hide: false, clearSelection: false);

        public void CopySelectedFileName(SearchResult? target = null) =>
            Act(target, _actions.CopyFileNameToClipboard, hide: false, clearSelection: false);

        public void ShowSelectedWindowsContextMenu(SearchResult? target = null) =>
            Act(target, _actions.ShowWindowsContextMenu, hide: false, clearSelection: false);

        public void PreviewSelected(SearchResult? target = null) =>
            Act(target, _actions.Preview, hide: false, clearSelection: false);

        private void RunOrOpen(SearchResult item)
        {
            if (!_customActions.TryRun(item))
                _actions.Open(item);
        }

        private void Act(SearchResult? target, Action<SearchResult> action, bool hide, bool clearSelection)
        {
            var item = target ?? _session.SelectedResult;
            if (item != null)
                action(item);
            var shouldClose = App.Search.ResultClickPolicy.ShouldCloseAfterExecute(
                hide,
                _settings.IsCloseWindowOnExecute
            );
            if (shouldClose)
                _controller.Hide();
            if (clearSelection && shouldClose)
                _session.ClearSelection();
        }

        public void ExpandWindow() => _controller.ShowExpanded();

        private ICommand? _expandWindowCommand;
        public ICommand ExpandWindowCommand => _expandWindowCommand ??= new SimpleCommand(ExpandWindow);

        private sealed class SimpleCommand(Action execute) : ICommand
        {
            public event EventHandler? CanExecuteChanged;

            public bool CanExecute(object? parameter) => true;

            public void Execute(object? parameter) => execute();
        }
    }
}
