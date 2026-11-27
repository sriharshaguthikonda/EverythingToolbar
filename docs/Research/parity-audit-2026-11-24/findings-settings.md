# Workstream 6 findings: Settings, indexing and backend

Family `SETTINGS`: 64 features. Statuses: BACKEND_SUPPORTED 49, PARTIAL 6, MISSING 5, NOT_APPLICABLE 3, DELEGATED 1. Generated from the feature registry; every line below is backed by the registry entry with the same ID.

| ID | Feature | Ver | Status | Backend | Frontend | Owner | Surfaces expected -> implemented | Checks | Source evidence | Missing or limited | Phase |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| SETTINGS-001 | General options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` `AppServices.cs:257-259` | - | 7 |
| SETTINGS-002 | UI options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | compact,expanded -> - | doc, src, unit | `ToolbarSettings.cs:133` `ToolbarSettings.cs:7-251` | The toolbar exposes equivalents for a minority of the tab's options; see the owning feature IDs for the gaps. | 7 |
| SETTINGS-003 | Home options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | expanded -> - | doc, src, unit | `ToolbarSettings.cs:10` `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-004 | Search options tab | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | compact,expanded -> - | doc, src, unit | `ToolbarSettings.cs:142` `ToolbarSettings.cs:7-251` | Only search-as-you-type has a toolbar equivalent; see the owning feature IDs. | 7 |
| SETTINGS-005 | Results options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | compact,expanded -> - | doc, src, unit | `ToolbarSettings.cs:82` `ToolbarSettings.cs:7-251` | Only hide-empty-results has a toolbar equivalent; see the owning feature IDs. | 7 |
| SETTINGS-006 | View options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | expanded -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-007 | Context Menu options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | compact,expanded -> - | doc, src | `ToolbarSettings.cs:112` | - | 7 |
| SETTINGS-008 | Fonts and Colors options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | compact,expanded -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-009 | Keyboard options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | compact,expanded -> - | doc, src, unit | `Shortcuts.xaml` `ToolbarSettings.cs:7-251` | Toolbar shortcut page covers the window hotkey and a few gestures only; see UI-029. | 7 |
| SETTINGS-010 | History options tab | 1.5 | PARTIAL | N/A | PARTIAL | Frontend | compact,expanded -> - | doc, src, unit | `ToolbarSettings.cs:91` `ToolbarSettings.cs:7-251` | Only the enable toggle has a toolbar equivalent; see BOOKMARK-013 for the retention gaps. | 7 |
| SETTINGS-011 | Indexes options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-012 | FAT options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-013 | NTFS options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-014 | ReFS options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-015 | Network Drives options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-016 | Folders options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-017 | File Lists options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-018 | Network Indexes options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-019 | Properties options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-020 | Exclude options tab | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-021 | Plugins options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-022 | Advanced options tab | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `Advanced.xaml` `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-023 | Import and Export Settings wizard | 1.5 | MISSING | N/A | NONE | Frontend | - -> - | doc, src | `ToolbarSettings.cs:7-251` | Export, import and reset for the toolbar's own settings | 7 |
| SETTINGS-024 | INI settings reference (1.4 keys) | 1.4 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-025 | INI settings new in 1.5 | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-026 | Set a setting from the search box | 1.5 | DELEGATED | NATIVE | DELEGATED | Shared | - -> compact,expanded | doc, src | `EverythingSearchLauncher.cs:56` | Works only when typed; no toolbar UI lists or edits settings this way. | - |
| SETTINGS-027 | Edit all settings in Notepad with reload | 1.5 | MISSING | N/A | NONE | Frontend | - -> - | doc, src | `ToolbarSettings.cs:7-251` | Open settings in editor and reload on file change for the toolbar's settings | 7 |
| SETTINGS-028 | Settings and data backup | 1.5 | MISSING | N/A | NONE | Frontend | - -> - | doc, src | `ToolbarSettings.cs:7-251` | Backup and restore of the toolbar's settings and store files | 7 |
| SETTINGS-029 | Restore default settings | 1.4+1.5 | MISSING | N/A | NONE | Frontend | - -> - | doc, src | `ToolbarSettings.cs:7-251` | Reset the toolbar's settings to their defaults | 7 |
| SETTINGS-030 | Custom settings filename | 1.4+1.5 | MISSING | N/A | NONE | Frontend | - -> - | doc, src | `EverythingSearchLauncher.cs:23-59` | Custom settings filename or location for the toolbar | 7 |
| SETTINGS-031 | User.ini | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-032 | Group policies and Policy.ini | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-033 | NTFS volume indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-034 | ReFS volume indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-035 | FAT, FAT32 and exFAT indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-036 | Network drive indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-037 | Folder indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-038 | File list indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-039 | Remote Everything indexes | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-040 | Property indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-041 | Content indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-042 | Exclude files and folders from the index | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-043 | Database location, autosave and rebuild | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-044 | Index journal and recent changes | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-045 | Background index updates | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-046 | File change monitoring methods | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-047 | Everything service and indexing as administrator | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-048 | Offline volume handling | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-049 | Size, dates and attributes indexing | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-050 | Folder size indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-051 | Fast sorting | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-052 | Memory footprint optimization | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-053 | Multiple instances | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | PARTIAL | Shared | - -> - | doc, src, unit | `ToolbarSettings.cs:118` `EverythingSearchLauncher.cs:29-30` | - | 7 |
| SETTINGS-054 | ETP and FTP server | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `EverythingImporter.cs:337` `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-055 | HTTP server | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-056 | Everything Server | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-057 | Plugins | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-058 | Plugin SDK | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-059 | Installation and deployment | 1.4+1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | - |
| SETTINGS-060 | Database statistics | 1.4+1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |
| SETTINGS-061 | Update notification | 1.4+1.5 | PARTIAL | N/A | PARTIAL | Frontend | - -> compact,expanded | doc, src | `ToolbarSettings.cs:127` | Update check against the fork's own release feed; setting to disable the check | 7 |
| SETTINGS-062 | Everything 1.4 feature changes in 1.5 | 1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | - |
| SETTINGS-063 | Indexing engine overview | 1.5 | NOT_APPLICABLE | N/A | N/A | Frontend | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | - |
| SETTINGS-064 | Virtual folder indexing | 1.5 | BACKEND_SUPPORTED | NATIVE | NONE | Everything backe… | - -> - | doc, src | `ToolbarSettings.cs:7-251` | - | 7 |

Checks: `src` source read, `unit` a named unit test exists, `int` integration test, `live` live Windows run, `regr` regression test. Source evidence gives file and lines in commit `403d6c92bd4f`.

