# Everything 1.5 command inventory reconciliation

Generated from the official Command IDs list (forum/t14491): 604 commands after collapsing numbered, show/hide, enable/disable, new-window/new-tab and per-property variants of 1287 command IDs. They are compared with the 89 leaf menu items the toolbar defines in XAML, the key gestures handled in code and the supervisor decisions in [tooling/command_rules.py](tooling/command_rules.py).

| Class | Meaning | Commands |
| --- | --- | ---: |
| `present` | a toolbar command, menu item or key gesture does this (or the toolbar's own equivalent) | 173 |
| `delegated` | the toolbar hands the step to Everything or the Windows shell | 7 |
| `name match` | a toolbar menu item has the same or nearly the same name; reviewed in the matrix through the owning feature | 0 |
| `see-feature` | covered by the registry feature named in the decision; its status is the verdict | 140 |
| `absent` | no toolbar counterpart | 169 |
| `variant` | numbered, positional or per-property variant of a command counted elsewhere | 36 |
| `surface` | a named part of the Everything window (pane, divider, scrollbar), not a command | 41 |
| `backend` | Everything-internal command (index maintenance, cancellations, service debugging) | 38 |
| `not found by name` | automatic comparison found nothing and no decision was recorded | 0 |

**Not found by name** is a lead for review, not proof that a command is absent. **Name match** and **see-feature** commands are judged through the registry feature that owns them; that feature's status in the parity matrix is the verdict.

| Everything menu | Commands | Command IDs | Present | Delegated | Name match | See feature | Absent | Variant | Surface | Backend | Not found | Owning registry feature | Feature status |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- | --- |
| result list | 134 | 625 | 74 | 0 | 0 | 21 | 22 | 16 | 1 | 0 | 0 | UI-027 Result list keyboard navigation | PARTIAL |
| file | 77 | 127 | 22 | 1 | 0 | 14 | 30 | 7 | 0 | 3 | 0 | UI-016 File menu commands | PARTIAL |
| search box | 63 | 64 | 32 | 5 | 0 | 2 | 24 | 0 | 0 | 0 | 0 | UI-026 Search edit commands | PARTIAL |
| view | 50 | 98 | 11 | 0 | 0 | 10 | 27 | 0 | 0 | 2 | 0 | UI-018 View menu commands | PARTIAL |
| tools | 44 | 44 | 1 | 0 | 0 | 24 | 7 | 0 | 0 | 12 | 0 | UI-023 Tools menu commands | PARTIAL |
| search | 38 | 66 | 22 | 0 | 0 | 6 | 10 | 0 | 0 | 0 | 0 | UI-019 Search menu commands | PARTIAL |
| other | 37 | 38 | 1 | 0 | 0 | 5 | 0 | 6 | 17 | 8 | 0 | UI-015 Menu bar and menus | PARTIAL |
| folders | 29 | 35 | 0 | 0 | 0 | 27 | 1 | 0 | 1 | 0 | 0 | UI-034 Folder sidebar (treeview) | PARTIAL |
| edit | 26 | 26 | 4 | 0 | 0 | 0 | 18 | 4 | 0 | 0 | 0 | UI-017 Edit menu commands | PARTIAL |
| index | 19 | 28 | 0 | 0 | 0 | 6 | 0 | 1 | 0 | 12 | 0 | UI-020 Index menu commands | MISSING |
| bookmarks | 16 | 18 | 0 | 0 | 0 | 16 | 0 | 0 | 0 | 0 | 0 | UI-022 Bookmarks menu commands | PARTIAL |
| history | 14 | 60 | 1 | 0 | 0 | 5 | 6 | 2 | 0 | 0 | 0 | UI-021 History menu commands | PARTIAL |
| help | 12 | 12 | 1 | 0 | 0 | 0 | 11 | 0 | 0 | 0 | 0 | UI-025 Help menu commands | PARTIAL |
| tabcontrol | 10 | 10 | 0 | 0 | 0 | 0 | 10 | 0 | 0 | 0 | 0 | UI-003 Tabs | FULL |
| status | 9 | 9 | 0 | 0 | 0 | 0 | 0 | 0 | 9 | 0 | 0 | UI-031 Status bar | PARTIAL |
| findbar | 8 | 8 | 0 | 0 | 0 | 0 | 0 | 0 | 8 | 0 | 0 | SEARCH-048 Findbar | MISSING |
| tray | 7 | 8 | 4 | 1 | 0 | 0 | 1 | 0 | 0 | 1 | 0 | UI-046 System tray icon and background run | PARTIAL |
| filters | 6 | 6 | 0 | 0 | 0 | 3 | 0 | 0 | 3 | 0 | 0 | UI-035 Filter sidebar | FULL |
| preview | 3 | 3 | 0 | 0 | 0 | 1 | 0 | 0 | 2 | 0 | 0 | UI-037 Preview pane | FULL |
| window | 2 | 2 | 0 | 0 | 0 | 0 | 2 | 0 | 0 | 0 | 0 | UI-024 Window menu commands | MISSING |
| **Total** | **604** | **1287** | **173** | **7** | **0** | **140** | **169** | **36** | **41** | **38** | **0** | | |

## Commands per Everything menu

### result list

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| focus window | `surface` | - | - | UI-001 | - |
| remove column by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| size column to fit by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| sort column by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| sort by property start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| toggle property column start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| size property column to fit start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| find column duplicates by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| search column by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| find column not distinct by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| find column distinct by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| find column unique by pos start | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| focus | `see-feature` | - | - | UI-027 | - |
| autofit columns | `absent` | - | - | RESULTS-004 | - |
| down | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| up | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| page up | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| page down | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| start | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| end | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| down extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| up extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| page up extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| page down extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| start extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| end extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus down | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus up | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus page up | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus page down | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus start | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus end | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll left | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll right | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll page left | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll page right | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| select focus | `absent` | - | - | RESULTS-016 | Space toggles the preview instead of the selection. |
| toggle focus selection | `absent` | - | - | RESULTS-016 | - |
| focus down extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus up extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus page up extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus page down extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus start extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus end extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| autofit columns to window | `absent` | - | - | RESULTS-004 | - |
| left extend | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| right extend | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus left extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus right extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus most run | `absent` | - | - | RESULTS-018 | - |
| focus last run | `absent` | - | - | RESULTS-018 | - |
| add column | `absent` | - | - | RESULTS-003 | - |
| organize columns | `absent` | - | - | RESULTS-003 | - |
| focus next column | `absent` | - | - | RESULTS-016 | - |
| focus prev column | `absent` | - | - | RESULTS-016 | - |
| toggle last removed column | `absent` | - | - | RESULTS-003 | - |
| focus prev item | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus next item | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| prev item extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| next item extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus prev item extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| focus next item extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| scroll up | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll down | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll page up | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll page down | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| focus prev selected | `absent` | - | - | RESULTS-027 | - |
| focus next selected | `absent` | - | - | RESULTS-027 | - |
| copy column value | `absent` | - | - | RESULTS-030 | - |
| copy json | `absent` | - | - | RESULTS-028 | - |
| reset columns | `present` | Reset Columns in the column header context menu (SearchResultsDataView.xaml.cs:296-317) | expanded | RESULTS-003 | - |
| scroll top | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| scroll bottom | `present` | Arrow, Page, Home and End keys (SearchCommands.cs:108) (keyboard gesture) | both | UI-027 | - |
| select focus extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| toggle focus selection extend | `present` | Shift plus the navigation keys; SelectionMode=Extended (keyboard gesture) | expanded | UI-027 | Extended selection exists in the expanded window; the compact popup selects one item. |
| select random | `absent` | - | - | RESULTS-018 | - |
| hot item toggle select | `see-feature` | - | - | RESULTS-016 | Mouse click selects; Ctrl+click toggles in the expanded window (WPF ListView extended selection). |
| hot item select | `see-feature` | - | - | RESULTS-016 | - |
| hot item deselect | `see-feature` | - | - | RESULTS-016 | - |
| hot item copy hot column value | `absent` | - | - | RESULTS-030 | - |
| hot item open | `present` | Enter; Open (SearchResultsView.xaml) | both | ACTION-001 | Same command applied to the item under the mouse or its parent folder. |
| hot item open path | `present` | Ctrl+Enter; Open Path (SearchResultsView.xaml) | both | ACTION-002 | Same command applied to the item under the mouse or its parent folder. |
| hot item explore | `see-feature` | - | - | ACTION-002 | A folder opens in Explorer through Open. Same command applied to the item under the mouse or its parent folder. |
| hot item explore path | `present` | Ctrl+Enter; Open Path (SearchResultsView.xaml) | both | ACTION-002 | Same command applied to the item under the mouse or its parent folder. |
| hot item copy name | `present` | Edit > Copy Name [Ctrl+Shift+N] (ExpandedSearchWindow.xaml); Ctrl+Shift+N | both | ACTION-005 | Same command applied to the item under the mouse or its parent folder. |
| hot item copy parent path | `absent` | - | - | ACTION-006 | - |
| hot item copy full path and name | `present` | Copy Full Name to Clipboard (SearchResultsView.xaml) | compact | ACTION-006 | Same command applied to the item under the mouse or its parent folder. |
| hot item omit | `see-feature` | - | - | SEARCH-053 | Same command applied to the item under the mouse or its parent folder. |
| hot item omit extension | `see-feature` | - | - | SEARCH-053 | Same command applied to the item under the mouse or its parent folder. |
| hot item cut | `present` | Edit > Cut [Ctrl+X] (ExpandedSearchWindow.xaml); Ctrl+X on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| hot item copy | `present` | Edit > Copy [Ctrl+C] (ExpandedSearchWindow.xaml); Ctrl+C on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| hot item paste | `present` | Edit > Paste [Ctrl+V] (ExpandedSearchWindow.xaml); Ctrl+V on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| hot item delete | `present` | Edit > Delete [Del] (ExpandedSearchWindow.xaml); Delete key | both | ACTION-008 | Same command applied to the item under the mouse or its parent folder. |
| hot item rename | `present` | F2 (EverythingToolbar.Platform/Shell/EditOperationPlanner.cs:107-129) (keyboard gesture) | expanded | ACTION-010 | Same command applied to the item under the mouse or its parent folder. |
| hot item properties | `present` | Alt+Enter; Properties (SearchResultsView.xaml) | both | ACTION-004 | Same command applied to the item under the mouse or its parent folder. |
| hot item copy parent path with quotes | `absent` | - | - | ACTION-006 | - |
| hot item copy full path and name with quotes | `see-feature` | - | - | ACTION-006 | Same command applied to the item under the mouse or its parent folder. |
| hot item explore in everything | `see-feature` | - | - | ACTION-028 | Same command applied to the item under the mouse or its parent folder. |
| hot item explore path in everything | `see-feature` | - | - | ACTION-028 | Same command applied to the item under the mouse or its parent folder. |
| hot item temporarily omit | `see-feature` | - | - | SEARCH-054 | Same command applied to the item under the mouse or its parent folder. |
| hot item search in everything | `present` | Show in Everything (SearchResultsView.xaml) (compact); Tools > Everything (ExpandedSearchWindow.xaml) (expanded) | both | ACTION-028 | Opens Everything with the toolbar's search. Same command applied to the item under the mouse or its parent folder. |
| hot item temporarily omit extension | `see-feature` | - | - | SEARCH-054 | Same command applied to the item under the mouse or its parent folder. |
| hot item search property | `absent` | - | - | SEARCH-063 | - |
| hot item parent folder open | `present` | Enter; Open (SearchResultsView.xaml) | both | ACTION-001 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder omit | `see-feature` | - | - | SEARCH-053 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder cut | `present` | Edit > Cut [Ctrl+X] (ExpandedSearchWindow.xaml); Ctrl+X on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder copy | `present` | Edit > Copy [Ctrl+C] (ExpandedSearchWindow.xaml); Ctrl+C on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder paste | `present` | Edit > Paste [Ctrl+V] (ExpandedSearchWindow.xaml); Ctrl+V on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder delete | `present` | Edit > Delete [Del] (ExpandedSearchWindow.xaml); Delete key | both | ACTION-008 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder rename | `present` | F2 (EverythingToolbar.Platform/Shell/EditOperationPlanner.cs:107-129) (keyboard gesture) | expanded | ACTION-010 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder properties | `present` | Alt+Enter; Properties (SearchResultsView.xaml) | both | ACTION-004 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder explore in everything | `see-feature` | - | - | ACTION-028 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder temporarily omit | `see-feature` | - | - | SEARCH-054 | Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder search in everything | `present` | Show in Everything (SearchResultsView.xaml) (compact); Tools > Everything (ExpandedSearchWindow.xaml) (expanded) | both | ACTION-028 | Opens Everything with the toolbar's search. Same command applied to the item under the mouse or its parent folder. |
| hot item parent folder copy full path | `see-feature` | - | - | ACTION-006 | Copy the parent folder's full path; see ACTION-006. |
| parent folder open | `present` | Enter; Open (SearchResultsView.xaml) | both | ACTION-001 | Same command applied to the item under the mouse or its parent folder. |
| parent folder omit | `see-feature` | - | - | SEARCH-053 | - |
| parent folder cut | `present` | Edit > Cut [Ctrl+X] (ExpandedSearchWindow.xaml); Ctrl+X on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| parent folder copy | `present` | Edit > Copy [Ctrl+C] (ExpandedSearchWindow.xaml); Ctrl+C on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| parent folder paste | `present` | Edit > Paste [Ctrl+V] (ExpandedSearchWindow.xaml); Ctrl+V on the result list | expanded | ACTION-007 | Same command applied to the item under the mouse or its parent folder. |
| parent folder delete | `present` | Edit > Delete [Del] (ExpandedSearchWindow.xaml); Delete key | both | ACTION-008 | Same command applied to the item under the mouse or its parent folder. |
| parent folder rename | `see-feature` | - | - | ACTION-010 | - |
| parent folder properties | `present` | Alt+Enter; Properties (SearchResultsView.xaml) | both | ACTION-004 | Same command applied to the item under the mouse or its parent folder. |
| parent folder explore in everything | `see-feature` | - | - | ACTION-028 | - |
| parent folder search in everything | `absent` | - | - | ACTION-028 | - |
| parent folder temporarily omit | `see-feature` | - | - | SEARCH-054 | - |
| parent folder copy full path | `see-feature` | - | - | ACTION-006 | Copy the parent folder's full path; see ACTION-006. |
| sort by <property> | `present` | Column header click (SearchResultsDataView.xaml.cs:271-289) | expanded | RESULTS-005 | - |
| toggle <property> column | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| size <property> column to fit | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| restore recently removed column | `absent` | - | - | RESULTS-003 | - |
| toggle indexed property column first | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| sort indexed property first | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |
| toggle user property column first | `variant` | - | - | RESULTS-030 | Positional or per-property variant of a column command. |

### file

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| new window | `present` | File > New Window [Ctrl+N] (ExpandedSearchWindow.xaml) | expanded | UI-002 | - |
| export | `present` | File > Export… [Ctrl+S] (ExpandedSearchWindow.xaml) | expanded | RESULTS-028 | - |
| exit | `present` | Quit (EverythingToolbar.Launcher/TrayIcon.cs:36-37) | tray | UI-046 | No File > Exit item in the expanded window menu; quitting is on the tray icon menu. |
| open filelist | `delegated` | Tools > Open File List in Everything… (ExpandedSearchWindow.xaml) | expanded | ACTION-019 | File list is opened in Everything itself. |
| close filelist | `absent` | - | - | ACTION-019 | - |
| new tab | `present` | File > New Tab [Ctrl+T] (ExpandedSearchWindow.xaml) | expanded | UI-003 | - |
| close tab | `present` | File > Close Tab [Ctrl+W] (ExpandedSearchWindow.xaml) | expanded | UI-003 | - |
| next tab | `present` | Ctrl+Tab (keyboard gesture) | expanded | UI-003 | Gesture only; no menu item. |
| prev tab | `present` | Ctrl+Shift+Tab (keyboard gesture) | expanded | UI-003 | Gesture only; no menu item. |
| next window | `absent` | - | - | UI-002 | - |
| prev window | `absent` | - | - | UI-002 | - |
| tab | `variant` | - | - | UI-003 | Root of the numbered tab commands. |
| open custom open command start | `variant` | - | - | ACTION-015 | - |
| copy column value start | `variant` | - | - | RESULTS-030 | - |
| open | `present` | Enter; Open (SearchResultsView.xaml) | both | ACTION-001 | - |
| open new | `absent` | - | - | ACTION-001 | Exact meaning of this command in Everything 1.5 is not documented; to confirm live. |
| open with | `present` | Open with... (SearchResultsView.xaml); Open with... > Choose app (SearchResultsView.xaml) (compact). Expanded window: Windows shell context menu | compact | ACTION-003 | - |
| edit | `absent` | - | - | UI-016 | Everything opens the file in a text editor; the toolbar has no Edit command for files (the Edit menu holds clipboard commands). |
| play | `absent` | - | - | ACTION-027 | - |
| print | `absent` | - | - | ACTION-027 | - |
| preview | `present` | Space toggles the preview of the selected item (SearchResultsView.xaml.cs:269-276); View > Toggle Preview [Ctrl+P] (ExpandedSearchWindow.xaml) | both | UI-037 | - |
| print to | `absent` | - | - | ACTION-027 | - |
| run as | `present` | Run as admin (SearchResultsView.xaml) | compact | ACTION-027 | Compact popup only; the expanded window has the Windows shell context menu. |
| open with default verb | `variant` | - | - | ACTION-001 | - |
| open and close | `present` | The window always closes after opening an item (SearchCommands.cs:187-195) (keyboard gesture) | both | RESULTS-022 | Always on; not a separate command. |
| explore path | `present` | Ctrl+Enter; Open Path (SearchResultsView.xaml) | both | ACTION-002 | - |
| open path | `present` | Ctrl+Enter; Open Path (SearchResultsView.xaml) | both | ACTION-002 | - |
| delete | `present` | Edit > Delete [Del] (ExpandedSearchWindow.xaml); Delete key | both | ACTION-008 | - |
| permanently delete | `absent` | - | - | ACTION-008 | Shift+Delete is not mapped. |
| rename | `present` | F2 (EverythingToolbar.Platform/Shell/EditOperationPlanner.cs:107-129) (keyboard gesture) | expanded | ACTION-010 | - |
| copy full path and name | `present` | Copy Full Name to Clipboard (SearchResultsView.xaml) | compact | ACTION-006 | - |
| copy path | `present` | Edit > Copy Path [Ctrl+Shift+P] (ExpandedSearchWindow.xaml); Ctrl+Shift+P | expanded | ACTION-006 | - |
| properties | `present` | Alt+Enter; Properties (SearchResultsView.xaml) | both | ACTION-004 | - |
| read extended information | `absent` | - | - | RESULTS-020 | - |
| create shortcut | `absent` | - | - | ACTION-026 | Available only through the Windows shell context menu in the expanded window. |
| set run count | `absent` | - | - | ACTION-018 | - |
| copy name | `present` | Edit > Copy Name [Ctrl+Shift+N] (ExpandedSearchWindow.xaml); Ctrl+Shift+N | both | ACTION-005 | - |
| open and do not close | `absent` | - | - | RESULTS-022 | - |
| open most run | `absent` | - | - | ACTION-028 | - |
| open last run | `absent` | - | - | ACTION-028 | - |
| open top result | `absent` | - | - | RESULTS-018 | - |
| open bottom result | `absent` | - | - | RESULTS-018 | - |
| omit | `see-feature` | - | - | SEARCH-053 | - |
| omit extension | `see-feature` | - | - | SEARCH-053 | - |
| unomit | `see-feature` | - | - | SEARCH-053 | - |
| copy mouseover column value | `absent` | - | - | RESULTS-030 | - |
| copy path with quotes | `see-feature` | - | - | ACTION-006 | - |
| copy full path and name with quotes | `see-feature` | - | - | ACTION-006 | - |
| search in everything | `present` | Show in Everything (SearchResultsView.xaml) (compact); Tools > Everything (ExpandedSearchWindow.xaml) (expanded) | both | ACTION-028 | Opens Everything with the toolbar's search. |
| search path in everything | `absent` | - | - | ACTION-028 | - |
| copy full path and name with forward slashes | `absent` | - | - | ACTION-006 | - |
| increment run count | `see-feature` | - | - | ACTION-018 | Run count is incremented by Everything when an item is opened. |
| decrement run count | `absent` | - | - | ACTION-018 | - |
| clear run count | `absent` | - | - | ACTION-018 | - |
| explore in everything | `see-feature` | - | - | ACTION-028 | - |
| explore path in everything | `see-feature` | - | - | ACTION-028 | - |
| temporarily omit | `see-feature` | - | - | SEARCH-054 | - |
| open with open verb | `variant` | - | - | ACTION-003 | - |
| temporarily omit extension | `see-feature` | - | - | SEARCH-054 | - |
| set file list slot | `see-feature` | - | - | SEARCH-058 | - |
| reindex properties | `backend` | - | - | PROPERTY-017 | - |
| move to recycle bin | `present` | Edit > Delete [Del] (ExpandedSearchWindow.xaml); Delete key | expanded | ACTION-008 | - |
| clear recent file lists | `absent` | - | - | ACTION-019 | - |
| search mouseover column value | `absent` | - | - | SEARCH-063 | - |
| remove selection from index no prompt | `backend` | - | - | SETTINGS-042 | - |
| remove selection from index | `backend` | - | - | SETTINGS-042 | - |
| explore | `see-feature` | - | - | ACTION-002 | A folder opens in Explorer through Open. |
| copy csv | `absent` | - | - | RESULTS-028 | - |
| list copy tsv | `absent` | - | - | RESULTS-028 | - |
| copy tsv no header | `absent` | - | - | RESULTS-028 | - |
| copy tsv with header | `absent` | - | - | RESULTS-028 | - |
| copy csv no header | `absent` | - | - | RESULTS-028 | - |
| copy csv with header | `absent` | - | - | RESULTS-028 | - |
| custom verb | `see-feature` | - | - | ACTION-015 | - |
| custom open command | `see-feature` | - | - | UI-048 | - |
| filelist history first | `variant` | - | - | ACTION-019 | - |
| filelist history allow mod first | `variant` | - | - | ACTION-019 | - |

### search box

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| focus | `present` | Ctrl+F (ExpandedSearchWindow.xaml.cs:214-221); the search box is focused when the window opens (keyboard gesture) | both | UI-026 | - |
| word delete to start | `absent` | - | - | UI-026 | - |
| auto complete | `see-feature` | - | - | SEARCH-045 | - |
| toggle search history | `present` | Search > History (ExpandedSearchWindow.xaml); Ctrl+Up and Ctrl+Down | both | BOOKMARK-011 | - |
| toggle all search history | `present` | Search > History (ExpandedSearchWindow.xaml) | expanded | BOOKMARK-011 | - |
| paste without punctuation | `absent` | - | - | UI-026 | - |
| paste or newlines | `absent` | - | - | UI-026 | - |
| paste literal space | `absent` | - | - | UI-026 | - |
| clear | `absent` | - | - | UI-043 | - |
| word delete to end | `absent` | - | - | UI-026 | - |
| add search for name | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for path | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for size | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for extension | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for type | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for date modified | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for date created | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for attributes | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for file list filename | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for run count | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for date recently changed | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for date accessed | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for date run | `absent` | - | - | SEARCH-033 | No command appends a property function to the search; the Advanced Search dialog covers size and dates only. |
| add search for content | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| undo | `absent` | - | - | UI-026 | No undo command; the text box's built-in Ctrl+Z was not verified. |
| cut | `present` | Cut (SearchBox.xaml context menu); Ctrl+X | both | UI-026 | - |
| copy | `present` | Copy (SearchBox.xaml context menu); Ctrl+C | both | UI-026 | - |
| paste | `present` | Paste (SearchBox.xaml context menu); Ctrl+V | both | UI-026 | - |
| paste and go | `absent` | - | - | UI-026 | - |
| delete | `see-feature` | - | - | UI-026 | - |
| select all | `present` | Select-all on focus (SearchBox.xaml.cs:238-243); Ctrl+A is the text box default | both | UI-045 | - |
| search function content search | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| search function located in | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| search function modified before | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| search function modified after | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| search function smaller than | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| search function larger than | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| search function property search | `absent` | - | - | SEARCH-063 | No property picker; a property function can only be typed. |
| search modifier match case | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier match diacritics | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier match whole words | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier match path | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier match prefix | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier match suffix | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier ignore punctuation | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier ignore whitespace | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search modifier regex | `present` | Typed modifier; SearchBox context menu toggle | both | SEARCH-037 | - |
| search operator and | `delegated` | Typed operator passed to Everything | both | SEARCH-001 | - |
| search operator or | `delegated` | Typed operator passed to Everything | both | SEARCH-002 | - |
| search operator not | `delegated` | Typed operator passed to Everything | both | SEARCH-003 | - |
| search operator group | `delegated` | Typed operator passed to Everything | both | SEARCH-004 | - |
| search operator quote | `delegated` | Typed operator passed to Everything | both | SEARCH-005 | - |
| complete word | `absent` | - | - | UI-056 | - |
| search modifier no match case | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no match diacritics | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no match whole words | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no match path | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no match prefix | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no match suffix | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no ignore punctuation | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no ignore whitespace | `present` | Typed modifier | both | SEARCH-037 | - |
| search modifier no regex | `present` | Typed modifier | both | SEARCH-037 | - |
| edit term | `absent` | - | - | UI-026 | - |

### view

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| zoom in | `absent` | - | - | UI-007 | - |
| zoom out | `absent` | - | - | UI-007 | - |
| zoom reset | `absent` | - | - | UI-007 | - |
| toggle fullscreen | `absent` | - | - | UI-009 | - |
| auto fit | `absent` | - | - | UI-006 | - |
| auto size | `absent` | - | - | RESULTS-004 | - |
| refresh | `absent` | - | - | RESULTS-025 | - |
| sort by ascending | `present` | View > Sort By > Ascending (ExpandedSearchWindow.xaml) | expanded | RESULTS-005 | - |
| sort by descending | `present` | View > Sort By > Descending (ExpandedSearchWindow.xaml) | expanded | RESULTS-005 | - |
| ontop never | `absent` | - | - | UI-010 | - |
| ontop always | `absent` | - | - | UI-010 | - |
| ontop while searching | `absent` | - | - | UI-010 | - |
| toggle ltr rtl | `absent` | - | - | UI-001 | - |
| increase thumbnail size | `absent` | - | - | RESULTS-002 | - |
| decrease thumbnail size | `absent` | - | - | RESULTS-002 | - |
| toggle filters | `present` | Filters tab of the navigation sidebar (ExpandedSearchWindow.xaml:429-482) | expanded | UI-035 | - |
| toggle preview | `present` | View > Toggle Preview [Ctrl+P] (ExpandedSearchWindow.xaml) | expanded | UI-037 | - |
| toggle status bar | `present` | View > Toggle Status Bar (ExpandedSearchWindow.xaml) | expanded | UI-031 | - |
| details | `present` | View > Details (ExpandedSearchWindow.xaml) | expanded | RESULTS-001 | - |
| medium icons | `absent` | - | - | RESULTS-036 | - |
| large icons | `present` | View > Large icons (ExpandedSearchWindow.xaml) | expanded | RESULTS-036 | - |
| extra large icons | `absent` | - | - | RESULTS-036 | - |
| sort by randomize | `absent` | - | - | RESULTS-008 | - |
| sort by advanced sort | `absent` | - | - | RESULTS-007 | - |
| theme default | `see-feature` | - | - | UI-038 | - |
| theme standard | `see-feature` | - | - | UI-038 | - |
| theme dark | `see-feature` | - | - | UI-038 | - |
| sort by other | `absent` | - | - | RESULTS-006 | - |
| sort by mix toggle | `absent` | - | - | RESULTS-008 | - |
| window frame caption and border | `absent` | - | - | UI-011 | - |
| window frame thick border | `absent` | - | - | UI-011 | - |
| window frame thin border | `absent` | - | - | UI-011 | - |
| window frame no border | `absent` | - | - | UI-011 | - |
| window frame get mode | `backend` | - | - | UI-011 | - |
| filter toolbar on right | `see-feature` | - | - | UI-033 | - |
| filter toolbar on left | `see-feature` | - | - | UI-033 | - |
| toggle folders sidebar | `present` | Ctrl+B toggles the navigation sidebar; Folders tab (ExpandedSearchWindow.xaml:429-482) | expanded | UI-034 | - |
| toggle filters sidebar | `present` | Ctrl+B; Filters tab (ExpandedSearchWindow.xaml:429-482) | expanded | UI-035 | - |
| toggle property request visible column only | `backend` | - | - | SETTINGS-025 | - |
| find <property> duplicates | `see-feature` | - | - | SEARCH-052 | - |
| find <property> distinct | `see-feature` | - | - | PROPERTY-015 | - |
| find <property> unique | `see-feature` | - | - | PROPERTY-015 | - |
| close pane | `absent` | - | - | UI-035 | - |
| header toggle | `absent` | - | - | RESULTS-035 | - |
| header show | `absent` | - | - | RESULTS-035 | - |
| header hide | `absent` | - | - | RESULTS-035 | - |
| clear find duplicates | `see-feature` | - | - | SEARCH-052 | - |
| toggle bookmarks sidebar | `present` | Bookmarks tab of the navigation sidebar (ExpandedSearchWindow.xaml:429-482) | expanded | UI-036 | - |
| sort by toggle ascending | `present` | View > Sort By > Ascending / Descending (ExpandedSearchWindow.xaml) | expanded | RESULTS-005 | - |
| toggle filter bar | `see-feature` | - | - | UI-033 | - |

### tools

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| statistics | `backend` | - | - | SETTINGS-060 | - |
| connect to etp server | `backend` | - | - | SETTINGS-054 | - |
| disconnect from etp server | `backend` | - | - | SETTINGS-054 | - |
| options | `present` | Preferences (SettingsControl.xaml context menu); tray icon menu; toolbar menu | both | SETTINGS-001 | Opens the toolbar's own settings window. |
| console | `absent` | - | - | UI-049 | - |
| editor | `absent` | - | - | UI-049 | - |
| compare file lists | `absent` | - | - | ACTION-021 | - |
| import and export settings | `see-feature` | - | - | SETTINGS-023 | - |
| debug verbose | `absent` | - | - | UI-049 | - |
| start debug logging | `absent` | - | - | UI-049 | - |
| stop debug logging | `absent` | - | - | UI-049 | - |
| debug config | `absent` | - | - | UI-049 | - |
| options general | `see-feature` | - | - | SETTINGS-001 | - |
| options ui | `see-feature` | - | - | SETTINGS-002 | - |
| options home | `see-feature` | - | - | SETTINGS-003 | - |
| options search | `see-feature` | - | - | SETTINGS-004 | - |
| options results | `see-feature` | - | - | SETTINGS-005 | - |
| options view | `see-feature` | - | - | SETTINGS-006 | - |
| options fonts and colors | `see-feature` | - | - | SETTINGS-008 | - |
| options keyboard | `see-feature` | - | - | SETTINGS-009 | - |
| options history | `see-feature` | - | - | SETTINGS-010 | - |
| options indexes | `see-feature` | - | - | SETTINGS-011 | - |
| options fat | `see-feature` | - | - | SETTINGS-012 | - |
| options ntfs | `see-feature` | - | - | SETTINGS-013 | - |
| options refs | `see-feature` | - | - | SETTINGS-014 | - |
| options remote | `see-feature` | - | - | SETTINGS-015 | - |
| options folders | `see-feature` | - | - | SETTINGS-016 | - |
| options filelists | `see-feature` | - | - | SETTINGS-017 | - |
| options network index | `see-feature` | - | - | SETTINGS-018 | - |
| options properties | `see-feature` | - | - | SETTINGS-019 | - |
| options content | `see-feature` | - | - | SETTINGS-041 | - |
| options exclude | `see-feature` | - | - | SETTINGS-020 | - |
| options plugins | `see-feature` | - | - | SETTINGS-021 | - |
| toggle service debug verbose | `backend` | - | - | UI-049 | - |
| start service debug logging | `backend` | - | - | UI-049 | - |
| stop service debug logging | `backend` | - | - | UI-049 | - |
| options advanced | `see-feature` | - | - | SETTINGS-022 | - |
| reload bookmarks | `backend` | - | - | UI-023 | - |
| reload config | `backend` | - | - | UI-023 | - |
| reload filters | `backend` | - | - | UI-023 | - |
| reload macros | `backend` | - | - | UI-023 | - |
| reload omit results | `backend` | - | - | UI-023 | - |
| reload property user values | `backend` | - | - | UI-023 | - |
| organize run history | `see-feature` | - | - | BOOKMARK-016 | - |

### search

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| close button | `absent` | - | - | UI-043 | - |
| toggle match case | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| toggle match whole word | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| toggle match path | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| toggle regex | `present` | Regular Expressions (SearchBox.xaml); Search > Regex [Ctrl+Shift+R] (ExpandedSearchWindow.xaml) | both | SEARCH-008 | - |
| toggle match diacritics | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| filter add | `see-feature` | - | - | SEARCH-056 | - |
| filter organize | `see-feature` | - | - | SEARCH-056 | - |
| advanced search | `present` | Search > Advanced Search… [Ctrl+Shift+A] (ExpandedSearchWindow.xaml) | expanded | SEARCH-046 | - |
| insert function | `absent` | - | - | SEARCH-047 | - |
| filter everything | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| filter audio | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| filter compressed | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| filter document | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| filter executable | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| filter folder | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| filter picture | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| filter video | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |
| search as you type toggle | `see-feature` | - | - | SEARCH-044 | - |
| filter select | `present` | Ctrl+D0 to Ctrl+D9; FilterSelector (keyboard gesture) | both | SEARCH-056 | - |
| filter next | `present` | Tab (SearchCommands.cs:97) (keyboard gesture) | both | BOOKMARK-008 | - |
| filter prev | `present` | Shift+Tab (SearchCommands.cs:97) (keyboard gesture) | both | BOOKMARK-008 | - |
| toggle match prefix | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| toggle match suffix | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| toggle ignore punctuation | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| toggle ignore whitespace | `present` | Toggle in the SearchBox context menu (SearchBox.xaml) | both | SEARCH-037 | - |
| name | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| path | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| size | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| extension | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| type | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| date modified | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| date created | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| attributes | `absent` | - | - | SEARCH-033 | No command appends a property function to the search. |
| filter edit | `see-feature` | - | - | SEARCH-056 | - |
| filter copy | `see-feature` | - | - | SEARCH-056 | - |
| filter delete | `see-feature` | - | - | SEARCH-056 | - |
| filter image | `present` | Ctrl+D0 to Ctrl+D9, FilterSelector and the imported Everything filters (SearchCommands.cs:90-96) | both | SEARCH-056 | - |

### other

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| toolbar | `surface` | - | - | UI-033 | - |
| filter | `surface` | - | - | UI-035 | - |
| results header | `surface` | - | - | RESULTS-003 | - |
| menubar | `surface` | - | - | UI-015 | - |
| treeview | `surface` | - | - | UI-034 | - |
| treeview subfolders checkbox | `surface` | - | - | UI-034 | - |
| left sidebar divider | `surface` | - | - | UI-035 | - |
| right sidebar divider | `surface` | - | - | UI-035 | - |
| vert scrollbar | `surface` | - | - | UI-001 | - |
| horz scrollbar | `surface` | - | - | UI-001 | - |
| scrollbar corner | `surface` | - | - | UI-001 | - |
| treeview pane | `surface` | - | - | UI-034 | - |
| treeview panebar | `surface` | - | - | UI-034 | - |
| pane close button | `surface` | - | - | UI-035 | - |
| tab | `variant` | - | - | UI-003 | - |
| tab left button | `surface` | - | - | UI-003 | - |
| complete word border | `surface` | - | - | UI-056 | - |
| complete word listbox | `surface` | - | - | UI-056 | - |
| bookmark add | `present` | Bookmarks > Add Bookmark… [Ctrl+D] (ExpandedSearchWindow.xaml) | expanded | BOOKMARK-001 | - |
| bookmark organize | `see-feature` | - | - | BOOKMARK-003 | - |
| bookmark select | `see-feature` | - | - | BOOKMARK-002 | - |
| bookmark next | `see-feature` | - | - | BOOKMARK-002 | - |
| bookmark prev | `see-feature` | - | - | BOOKMARK-002 | - |
| bookmark context menu command | `see-feature` | - | - | BOOKMARK-002 | - |
| bookmark start | `variant` | - | - | BOOKMARK-002 | - |
| shell context menu start | `variant` | - | - | ACTION-015 | - |
| filter start | `variant` | - | - | SEARCH-056 | - |
| filter allow mod toggle start | `variant` | - | - | SEARCH-056 | - |
| tab start | `variant` | - | - | UI-003 | - |
| cancel action | `backend` | - | - | UI-001 | - |
| cancel index | `backend` | - | - | SETTINGS-046 | - |
| cancel content request | `backend` | - | - | SEARCH-050 | - |
| cancel property request | `backend` | - | - | PROPERTY-016 | - |
| cancel sort | `backend` | - | - | RESULTS-009 | - |
| cancel fd request | `backend` | - | - | SETTINGS-046 | - |
| cancel read extended info | `backend` | - | - | RESULTS-020 | - |
| cancel rescan | `backend` | - | - | SETTINGS-035 | - |

### folders

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| sidebar divider | `surface` | - | - | UI-034 | - |
| sidebar toggle expand | `see-feature` | - | - | UI-034 | - |
| sidebar expand | `see-feature` | - | - | UI-034 | - |
| sidebar collapse | `see-feature` | - | - | UI-034 | - |
| sidebar cut | `see-feature` | - | - | UI-034 | - |
| sidebar copy | `see-feature` | - | - | UI-034 | - |
| sidebar paste | `see-feature` | - | - | UI-034 | - |
| sidebar delete | `see-feature` | - | - | UI-034 | - |
| sidebar rename | `see-feature` | - | - | UI-034 | - |
| sidebar new folder | `see-feature` | - | - | UI-034 | - |
| sidebar toggle subfolders | `see-feature` | - | - | UI-034 | - |
| sidebar enable subfolders | `see-feature` | - | - | UI-034 | - |
| sidebar disable subfolders | `see-feature` | - | - | UI-034 | - |
| sidebar explore path from clipboard | `absent` | - | - | UI-034 | - |
| sidebar properties | `see-feature` | - | - | UI-034 | - |
| sidebar expand all | `see-feature` | - | - | UI-034 | - |
| sidebar collapse all | `see-feature` | - | - | UI-034 | - |
| sidebar up one dir | `see-feature` | - | - | UI-034 | - |
| sidebar clear selection | `see-feature` | - | - | UI-034 | - |
| sidebar open | `see-feature` | - | - | UI-034 | - |
| sidebar search in everything | `see-feature` | - | - | UI-034 | - |
| sidebar explore in everything | `see-feature` | - | - | UI-034 | - |
| sidebar copy full path | `see-feature` | - | - | UI-034 | - |
| sidebar delete recycle | `see-feature` | - | - | UI-034 | - |
| sidebar delete permanently | `see-feature` | - | - | UI-034 | - |
| sidebar root expand all | `see-feature` | - | - | UI-034 | - |
| sidebar root collapse all | `see-feature` | - | - | UI-034 | - |
| sidebar root expand | `see-feature` | - | - | UI-034 | - |
| sidebar root collapse | `see-feature` | - | - | UI-034 | - |

### edit

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| cut | `present` | Edit > Cut [Ctrl+X] (ExpandedSearchWindow.xaml); Ctrl+X on the result list | expanded | ACTION-007 | - |
| copy | `present` | Edit > Copy [Ctrl+C] (ExpandedSearchWindow.xaml); Ctrl+C on the result list | expanded | ACTION-007 | - |
| paste | `present` | Edit > Paste [Ctrl+V] (ExpandedSearchWindow.xaml); Ctrl+V on the result list | expanded | ACTION-007 | - |
| select all | `absent` | - | - | RESULTS-016 | - |
| invert selection | `absent` | - | - | RESULTS-016 | - |
| copy to | `absent` | - | - | ACTION-009 | - |
| move to | `absent` | - | - | ACTION-009 | - |
| advanced copy to | `absent` | - | - | ACTION-009 | - |
| advanced move to | `absent` | - | - | ACTION-009 | - |
| go to | `absent` | - | - | RESULTS-026 | - |
| advanced set file time | `absent` | - | - | ACTION-013 | - |
| undo | `absent` | - | - | ACTION-012 | - |
| redo | `absent` | - | - | ACTION-012 | - |
| undo history | `absent` | - | - | ACTION-012 | - |
| find prev | `absent` | - | - | SEARCH-048 | - |
| find next | `absent` | - | - | SEARCH-048 | - |
| advanced rename | `present` | Tools > Advanced Rename… (ExpandedSearchWindow.xaml) | expanded | ACTION-011 | - |
| appcommand copy | `variant` | - | - | ACTION-007 | - |
| appcommand cut | `variant` | - | - | ACTION-007 | - |
| appcommand paste | `variant` | - | - | ACTION-007 | - |
| appcommand delete | `variant` | - | - | ACTION-008 | - |
| quick find | `absent` | - | - | SEARCH-048 | - |
| find and select | `absent` | - | - | RESULTS-017 | - |
| toggle findbar | `absent` | - | - | SEARCH-048 | - |
| close findbar | `absent` | - | - | SEARCH-048 | - |
| deselect all | `absent` | - | - | RESULTS-016 | - |

### index

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| update all folders now | `backend` | - | - | SETTINGS-037 | - |
| force rebuild | `backend` | - | - | SETTINGS-043 | - |
| journal | `backend` | - | - | SETTINGS-044 | - |
| monitor changes | `backend` | - | - | SETTINGS-046 | - |
| pause monitors | `backend` | - | - | SETTINGS-046 | - |
| stop monitors | `backend` | - | - | SETTINGS-046 | - |
| get monitor state | `backend` | - | - | SETTINGS-046 | - |
| update property indexes | `backend` | - | - | PROPERTY-017 | - |
| pause property index | `backend` | - | - | PROPERTY-016 | - |
| is property index paused | `backend` | - | - | PROPERTY-016 | - |
| clear temp result omissions | `see-feature` | - | - | SEARCH-054 | - |
| toggle result omissions | `see-feature` | - | - | SEARCH-053 | - |
| is result omissions enabled | `backend` | - | - | SEARCH-053 | - |
| clear result omissions | `see-feature` | - | - | SEARCH-053 | - |
| clear result omissions no prompt | `see-feature` | - | - | SEARCH-053 | - |
| organize result omissions | `see-feature` | - | - | SEARCH-055 | - |
| toggle temp result omissions | `see-feature` | - | - | SEARCH-054 | - |
| is temp result omissions enabled | `backend` | - | - | SEARCH-054 | - |
| rescan first | `variant` | - | - | SETTINGS-035 | - |

### bookmarks

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| sidebar divider | `see-feature` | - | - | UI-036 | - |
| sidebar pane | `see-feature` | - | - | UI-036 | - |
| sidebar panebar | `see-feature` | - | - | UI-036 | - |
| sidebar search edit | `see-feature` | - | - | UI-036 | - |
| sidebar treeview | `see-feature` | - | - | UI-036 | - |
| sidebar open | `see-feature` | - | - | UI-036 | - |
| sidebar edit | `see-feature` | - | - | UI-036 | - |
| sidebar append | `see-feature` | - | - | UI-036 | - |
| sidebar copy | `see-feature` | - | - | UI-036 | - |
| sidebar delete | `see-feature` | - | - | UI-036 | - |
| sidebar new | `see-feature` | - | - | UI-036 | - |
| sidebar toggle expand | `see-feature` | - | - | UI-036 | - |
| sidebar expand | `see-feature` | - | - | UI-036 | - |
| sidebar collapse | `see-feature` | - | - | UI-036 | - |
| sidebar expand all | `see-feature` | - | - | UI-036 | - |
| sidebar collapse all | `see-feature` | - | - | UI-036 | - |

### history

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| recently closed tabs | `absent` | - | - | UI-003 | - |
| recently closed windows | `absent` | - | - | UI-002 | - |
| back | `see-feature` | - | - | BOOKMARK-012 | - |
| forward | `see-feature` | - | - | BOOKMARK-012 | - |
| home | `see-feature` | - | - | SEARCH-057 | - |
| item start | `variant` | - | - | BOOKMARK-010 | - |
| item allow mod start | `variant` | - | - | BOOKMARK-010 | - |
| recently closed tab | `absent` | - | - | UI-003 | - |
| recently closed window | `absent` | - | - | UI-002 | - |
| organize search history | `see-feature` | - | - | BOOKMARK-014 | - |
| select search history | `present` | Search > History (ExpandedSearchWindow.xaml); Ctrl+Up and Ctrl+Down | both | BOOKMARK-011 | - |
| restore previous session | `see-feature` | - | - | BOOKMARK-018 | - |
| reopen all tabs | `absent` | - | - | UI-003 | - |
| reopen all windows | `absent` | - | - | UI-002 | - |

### help

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| view help topics | `absent` | - | - | UI-050 | - |
| open everything website | `absent` | - | - | UI-050 | - |
| check for updates | `absent` | - | - | UI-050 | - |
| about everything | `present` | Help > About (ExpandedSearchWindow.xaml) | expanded | UI-050 | The toolbar's own About box. |
| search syntax | `absent` | - | - | UI-050 | - |
| command line options | `absent` | - | - | UI-050 | - |
| regex syntax | `absent` | - | - | UI-050 | - |
| donate | `absent` | - | - | UI-050 | - |
| search commands | `absent` | - | - | UI-050 | - |
| search preprocessor | `absent` | - | - | UI-050 | - |
| troubleshooting information | `absent` | - | - | UI-025 | - |
| bug report | `absent` | - | - | UI-050 | - |

### tabcontrol

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| context menu close | `absent` | - | - | UI-003 | - |
| context menu new | `absent` | - | - | UI-003 | - |
| context menu dupe | `absent` | - | - | UI-003 | - |
| context menu close other tabs | `absent` | - | - | UI-003 | - |
| context menu close tabs to left | `absent` | - | - | UI-003 | - |
| context menu close tabs to right | `absent` | - | - | UI-003 | - |
| duplicate tab | `absent` | - | - | UI-003 | - |
| close other tabs | `absent` | - | - | UI-003 | - |
| close tabs to left | `absent` | - | - | UI-003 | - |
| close tabs to right | `absent` | - | - | UI-003 | - |

### status

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| index progress | `surface` | - | - | UI-031 | - |
| content match progress | `surface` | - | - | UI-031 | - |
| property request progress | `surface` | - | - | UI-031 | - |
| sort progress | `surface` | - | - | UI-031 | - |
| index property progress | `surface` | - | - | UI-031 | - |
| index property paused progress | `surface` | - | - | UI-031 | - |
| fd request progress | `surface` | - | - | UI-031 | - |
| read extended info progress | `surface` | - | - | UI-031 | - |
| busy progress | `surface` | - | - | UI-031 | - |

### findbar

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| search edit | `surface` | - | - | SEARCH-048 | - |
| prev button | `surface` | - | - | SEARCH-048 | - |
| next button | `surface` | - | - | SEARCH-048 | - |
| highlight all checkbox | `surface` | - | - | SEARCH-048 | - |
| match case checkbox | `surface` | - | - | SEARCH-048 | - |
| match diacritics checkbox | `surface` | - | - | SEARCH-048 | - |
| match wholewords checkbox | `surface` | - | - | SEARCH-048 | - |
| close button | `surface` | - | - | SEARCH-048 | - |

### tray

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| new search window | `present` | Open search window (EverythingToolbar.Launcher/TrayIcon.cs:14) | tray | UI-030 | - |
| connect to etp server | `backend` | - | - | SETTINGS-054 | - |
| options | `present` | Settings (EverythingToolbar.Launcher/TrayIcon.cs:14-37) | tray | SETTINGS-001 | - |
| exit | `present` | Quit (EverythingToolbar.Launcher/TrayIcon.cs:36-37) | tray | UI-046 | - |
| toggle search window | `present` | Open search window (EverythingToolbar.Launcher/TrayIcon.cs:14); global hotkey | tray | UI-030 | - |
| editor | `absent` | - | - | UI-049 | - |
| open filelist | `delegated` | Tools > Open File List in Everything… (ExpandedSearchWindow.xaml) | expanded | ACTION-019 | - |

### filters

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| sidebar | `surface` | - | - | UI-035 | - |
| sidebar divider | `surface` | - | - | UI-035 | - |
| sidebar pane | `surface` | - | - | UI-035 | - |
| sidebar edit | `see-feature` | - | - | SEARCH-056 | - |
| sidebar copy | `see-feature` | - | - | SEARCH-056 | - |
| sidebar delete | `see-feature` | - | - | SEARCH-056 | - |

### preview

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| divider | `surface` | - | - | UI-037 | - |
| pane | `surface` | - | - | UI-037 | - |
| focus | `see-feature` | - | - | UI-037 | - |

### window

| Command | Class | Toolbar counterpart | Surface | Registry feature | Decision |
| --- | --- | --- | --- | --- | --- |
| next frame | `absent` | - | - | UI-052 | - |
| prev frame | `absent` | - | - | UI-052 | - |

