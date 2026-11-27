# Official documentation coverage ledger

Generated 2026-11-26 from the local snapshot taken 2026-11-24. 211 official documents (forum topics authored by the voidtools developer and voidtools.com support pages); 202 audited, 0 pending. 389 community threads with developer replies are indexed for clarification lookups and are not counted as documentation.

Status values:

- `feature-rows-extracted`: feature rows extracted and mapped to registry features
- `item-table`: every definition, option or entry of the page parsed into a registry item table
- `sdk-reference`: SDK reference; every declared function is a registry item (sdk2_functions / sdk3_functions)
- `changelog`: release notes used for version facts only
- `reference-table`: lookup table without a user feature (IDs, codes, names)
- `landing`: product or download page used for version facts only
- `support-notes`: procedural or support content with no toolbar counterpart feature
- `pending`: fetched but not yet audited
- `indexed-only`: community thread with developer replies; consulted on demand, not audited line by line

A page shows `feature-rows-extracted` when its documented behaviours were extracted as rows and mapped to registry features. `Row mapping` gives the confidence of that mapping: exact (anchor, override or single-feature page), strong (lexical or distinctive item name), weak (default assignment; reviewed by document, not row by row). A page without rows is `item-table` when every definition or option was parsed into a registry item table.

Totals: changelog 8, feature-rows-extracted 117, indexed-only 389, landing 3, reference-table 3, sdk-reference 77, support-notes 3

| doc_id | Page title | Version | Accessed | Status | Feature IDs | Item tables | Rows | Row mapping | Note |
| --- | --- | --- | --- | --- | --- | --- | ---: | --- | --- |
| forum/t10091 | Search Commands | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-005, SEARCH-039 | search_commands_15 | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t10099 | Search Preprocessor | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-041 | preprocessor | 249 | exact 249 | 249 feature rows extracted and mapped |
| forum/t10173 | Localization String IDs | 1.5 | 2026-11-24 | reference-table | - | - | 0 | - | translator string-id table |
| forum/t10176 | Search Functions | 1.5 | 2026-11-24 | reference-table | - | - | 0 | - | superseded: moved to support/everything-search_functions |
| forum/t10425 | Show folder sizes from a command prompt | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 5 | strong 5 | 5 feature rows extracted and mapped to registry features outside the page |
| forum/t10479 | Command-line Options | 1.5 | 2026-11-24 | feature-rows-extracted | SDK-012, SDK-013, SDK-014, SDK-015, SDK-016, SDK-017, SDK-018, SDK-019, SDK-020 | cli_everything_options | 432 | exact 371 strong 61 | 432 feature rows extracted and mapped |
| forum/t10538 | Crash on Ctrl + mouse wheel | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 1 | exact 1 | 1 feature rows extracted and mapped to registry features outside the page |
| forum/t10590 | Landscape widescreen 16:9 thumbnails | 1.5 | 2026-11-24 | feature-rows-extracted | RESULTS-033 | - | 1 | exact 1 | 1 feature rows extracted and mapped |
| forum/t10628 | Keyboard Shortcuts | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-006, ACTION-007, ACTION-008, ACTION-010, BOOKMARK-001, BOOKMARK-002, BOOKMARK-008, BOOKMARK-012, BOOKMARK-016, RESULTS-001, RESULTS-020, RESULTS-025, RESULTS-026, RESULTS-027, RESULTS-036, UI-006, UI-007, UI-009, UI-015, UI-016, UI-017, UI-018, UI-019, UI-020, UI-021, UI-022, UI-023, UI-024, UI-025, UI-026, UI-027, UI-052 | keyboard_shortcuts_15 | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t10633 | File List Slots | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-058 | - | 22 | exact 22 | 22 feature rows extracted and mapped |
| forum/t10671 | Status Bar Format | 1.5 | 2026-11-24 | feature-rows-extracted | UI-032 | - | 137 | exact 137 | 137 feature rows extracted and mapped |
| forum/t10860 | Search Modifiers | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-037 | search_modifiers | 62 | exact 62 | 62 feature rows extracted and mapped |
| forum/t11294 | Window Title Format | 1.5 | 2026-11-24 | feature-rows-extracted | UI-004, UI-005 | - | 35 | strong 15 weak 20 | 35 feature rows extracted and mapped |
| forum/t11300 | Folders Sidebar / Treeview | 1.5 | 2026-11-24 | feature-rows-extracted | UI-034 | - | 34 | exact 34 | 34 feature rows extracted and mapped |
| forum/t11375 | Omit Results | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-053 | - | 48 | exact 48 | 48 feature rows extracted and mapped |
| forum/t11399 | Context Menu Commands | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-015, UI-047, UI-048 | - | 28 | strong 11 weak 17 | 28 feature rows extracted and mapped |
| forum/t11948 | Everything Group Policy | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-032 | - | 32 | exact 32 | 32 feature rows extracted and mapped |
| forum/t11949 | Formulas | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-064 | - | 265 | exact 265 | 265 feature rows extracted and mapped |
| forum/t11996 | Everything update suspected of being hijacked | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-061 | - | 1 | exact 1 | 1 feature rows extracted and mapped |
| forum/t12024 | Run indexing process as administrator | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-047 | - | 20 | exact 20 | 20 feature rows extracted and mapped |
| forum/t12073 | Pinyin search modifier | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-061 | - | 10 | exact 10 | 10 feature rows extracted and mapped |
| forum/t12257 | Windows 11-like Appearance | 1.5 | 2026-11-24 | feature-rows-extracted | UI-038, UI-040 | - | 18 | strong 15 weak 3 | 18 feature rows extracted and mapped |
| forum/t12266 | Advanced Rename | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-011 | - | 44 | exact 44 | 44 feature rows extracted and mapped |
| forum/t12482 | Findbar | 1.5 | 2026-11-24 | feature-rows-extracted | RESULTS-026, SEARCH-048 | - | 33 | strong 28 weak 5 | 33 feature rows extracted and mapped |
| forum/t12483 | Troubleshooting Information | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 3 | exact 3 | 3 feature rows extracted and mapped to registry features outside the page |
| forum/t12666 | Everything 1.5 Help | 1.5 | 2026-11-24 | changelog | SETTINGS-064 | - | 84 | exact 84 | help index topic; links to the other official topics |
| forum/t12700 | es: URL Protocol | 1.5 | 2026-11-24 | feature-rows-extracted | SDK-022 | - | 12 | exact 12 | 12 feature rows extracted and mapped |
| forum/t12733 | Find Duplicates | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-051 | - | 25 | exact 25 | 25 feature rows extracted and mapped |
| forum/t12823 | Find and Select | 1.5 | 2026-11-24 | feature-rows-extracted | RESULTS-017 | - | 9 | exact 9 | 9 feature rows extracted and mapped |
| forum/t13227 | Tagging without modifying files | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-024 | - | 14 | exact 14 | 14 feature rows extracted and mapped |
| forum/t13243 | Advanced Settings | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-022 | - | 10 | exact 10 | 10 feature rows extracted and mapped |
| forum/t13251 | EFU files and scheme names (URLs, HTTP, HTTPS, FTP) | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 8 | strong 8 | 8 feature rows extracted and mapped to registry features outside the page |
| forum/t13373 | Themes | 1.5 | 2026-11-24 | feature-rows-extracted | UI-038 | - | 8 | exact 8 | 8 feature rows extracted and mapped |
| forum/t13719 | Bookmarks Sidebar | 1.5 | 2026-11-24 | feature-rows-extracted | UI-036 | - | 12 | exact 12 | 12 feature rows extracted and mapped |
| forum/t13720 | Custom Open Commands | 1.5 | 2026-11-24 | feature-rows-extracted | UI-048 | - | 19 | exact 19 | 19 feature rows extracted and mapped |
| forum/t13781 | Search grouping issue with 1354 and earlier | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 1 | exact 1 | 1 feature rows extracted and mapped to registry features outside the page |
| forum/t13987 | Tabs | 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-018, BOOKMARK-019, BOOKMARK-020, UI-003 | - | 45 | strong 31 weak 14 | 45 feature rows extracted and mapped |
| forum/t14095 | Everything 1.4 feature changes in Everything 1.5 | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-062 | - | 31 | exact 31 | 31 feature rows extracted and mapped |
| forum/t14326 | Settings and Data Backup | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-028 | - | 11 | exact 11 | 11 feature rows extracted and mapped |
| forum/t14491 | Command IDs | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-026, ACTION-027, ACTION-028, SDK-021, UI-010, UI-011 | command_ids | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t14590 | Status Bar Parts | 1.5 | 2026-11-24 | feature-rows-extracted | UI-031 | - | 8 | exact 8 | 8 feature rows extracted and mapped |
| forum/t14702 | 1368/1369 Stuck in indexing loop | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 1 | exact 1 | 1 feature rows extracted and mapped to registry features outside the page |
| forum/t14711 | Property system values not displaying correctly in 1368, 1369 and 1370 | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 1 | strong 1 | 1 feature rows extracted and mapped to registry features outside the page |
| forum/t14770 | Character Entities | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-010 | - | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t14903 | Sessions | 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-017 | - | 30 | exact 30 | 30 feature rows extracted and mapped |
| forum/t15853 | Everything 1.5 SDK | 1.5 | 2026-11-24 | feature-rows-extracted | SDK-001, SDK-003, SDK-004, SDK-005 | - | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t15854 | Complete Word | 1.5 | 2026-11-24 | feature-rows-extracted | UI-056 | - | 3 | exact 3 | 3 feature rows extracted and mapped |
| forum/t15855 | Fast Sort File Lists | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-051 | - | 4 | exact 4 | 4 feature rows extracted and mapped |
| forum/t15880 | Everything 1.5.0.1385a ImDisk and other virtual drives missing | 1.5 | 2026-11-24 | feature-rows-extracted | - | - | 1 | exact 1 | 1 feature rows extracted and mapped to registry features outside the page |
| forum/t16535 | Everything 1.5 Plugin SDK | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-058 | - | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t16866 | .metadata.efu Specification | 1.5 | 2026-11-24 | feature-rows-extracted | PROPERTY-025 | - | 25 | exact 25 | 25 feature rows extracted and mapped |
| forum/t16867 | Icon Customization | 1.5 | 2026-11-24 | feature-rows-extracted | UI-041 | - | 4 | exact 4 | 4 feature rows extracted and mapped |
| forum/t16868 | Current User Installation | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-059 | - | 6 | exact 6 | 6 feature rows extracted and mapped |
| forum/t16869 | Windows 11 Round Corner Preference | 1.5 | 2026-11-24 | feature-rows-extracted | RESULTS-032, UI-040 | - | 3 | exact 3 | 3 feature rows extracted and mapped |
| forum/t16870 | User.ini | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-031 | - | 4 | exact 4 | 4 feature rows extracted and mapped |
| forum/t16895 | Search Syntax | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-001 | - | 24 | exact 24 | 24 feature rows extracted and mapped |
| forum/t17178 | Column Context Menu Customization | 1.5 | 2026-11-24 | feature-rows-extracted | RESULTS-030, UI-047 | - | 3 | strong 3 | 3 feature rows extracted and mapped |
| forum/t17183 | Windows Key shortcut to open Everything | 1.5 | 2026-11-24 | feature-rows-extracted | UI-030 | - | 6 | exact 6 | 6 feature rows extracted and mapped |
| forum/t17448 | Translating Everything 1.5 | 1.5 | 2026-11-24 | feature-rows-extracted | UI-042 | - | 38 | exact 38 | 38 feature rows extracted and mapped |
| forum/t17449 | Monitoring File Changes with Multiple Methods | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-046 | - | 1 | exact 1 | 1 feature rows extracted and mapped |
| forum/t17450 | Multiple Searches in a Single Bookmark | 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-005 | - | 6 | exact 6 | 6 feature rows extracted and mapped |
| forum/t17497 | Remember Bookmark Settings | 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-004 | - | 3 | exact 3 | 3 feature rows extracted and mapped |
| forum/t17498 | Synonym Lists | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-059 | - | 9 | exact 9 | 9 feature rows extracted and mapped |
| forum/t17663 | Everything 1.5a Alpha - Upgrade Guide | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-059 | - | 34 | exact 34 | 34 feature rows extracted and mapped |
| forum/t17882 | Combining multiple searches | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-060 | - | 7 | exact 7 | 7 feature rows extracted and mapped |
| forum/t5673 | Install options and deployment | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-059 | - | 36 | exact 36 | 36 feature rows extracted and mapped |
| forum/t5718 | Everything 1.4.1 Beta Nightly Builds | 1.5 | 2026-11-24 | changelog | - | - | 0 | - | 1.4.1 nightly build notes |
| forum/t5762 | ES - The command line interface for Everything | 1.5 | 2026-11-24 | feature-rows-extracted | SDK-006, SDK-007, SDK-008, SDK-009, SDK-010, SDK-011, SDK-023 | cli_es_options | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t5817 | / search commands | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-040, UI-050 | search_commands_14 | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| forum/t9787 | Everything 1.5 Beta | 1.5 | 2026-11-24 | changelog | - | - | 0 | - | 1.5 release thread (changelog) |
| forum/t9788 | Properties | 1.5 | 2026-11-24 | feature-rows-extracted | PROPERTY-012, PROPERTY-028, RESULTS-002, RESULTS-003, RESULTS-004, RESULTS-005, RESULTS-030, SEARCH-063 | property_catalogue | 429 | exact 415 strong 12 weak 2 | 429 feature rows extracted and mapped |
| forum/t9789 | Dark Mode | 1.5 | 2026-11-24 | feature-rows-extracted | UI-038 | - | 20 | exact 20 | 20 feature rows extracted and mapped |
| forum/t9790 | Update in background | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-045 | - | 5 | exact 5 | 5 feature rows extracted and mapped |
| forum/t9791 | Sorting | 1.5 | 2026-11-24 | feature-rows-extracted | RESULTS-006, RESULTS-007, RESULTS-008, RESULTS-009 | - | 11 | exact 11 | 11 feature rows extracted and mapped |
| forum/t9792 | Index Journal | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-044 | - | 17 | exact 17 | 17 feature rows extracted and mapped |
| forum/t9793 | Content Indexing | 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-050, SETTINGS-041 | - | 11 | strong 11 | 11 feature rows extracted and mapped |
| forum/t9794 | Everything Server | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-056 | - | 17 | exact 17 | 17 feature rows extracted and mapped |
| forum/t9795 | Searching | 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-001, BOOKMARK-003, BOOKMARK-004, BOOKMARK-007, BOOKMARK-021, SEARCH-007, SEARCH-009, SEARCH-010, SEARCH-011, SEARCH-012, SEARCH-014, SEARCH-015, SEARCH-019, SEARCH-020, SEARCH-021, SEARCH-022, SEARCH-023, SEARCH-029, SEARCH-038, SEARCH-042, SEARCH-043, SEARCH-047, SEARCH-049, SEARCH-052, SEARCH-056, SEARCH-062, UI-043, UI-044 | - | 67 | exact 44 strong 16 weak 7 | 67 feature rows extracted and mapped |
| forum/t9796 | Indexing | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-063, SETTINGS-064 | - | 15 | exact 2 strong 9 weak 4 | 15 feature rows extracted and mapped |
| forum/t9797 | Undo System | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-012, ACTION-025 | - | 7 | strong 7 | 7 feature rows extracted and mapped |
| forum/t9798 | UI | 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-013, ACTION-014, UI-002, UI-008, UI-013, UI-014, UI-034, UI-035, UI-036, UI-055 | - | 17 | strong 16 weak 1 | 17 feature rows extracted and mapped |
| forum/t9799 | Plug-ins | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-057 | - | 20 | exact 20 | 20 feature rows extracted and mapped |
| forum/t9800 | Settings | 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-006, BOOKMARK-009, BOOKMARK-014, BOOKMARK-016, SETTINGS-023, SETTINGS-027 | - | 14 | exact 8 strong 6 | 14 feature rows extracted and mapped |
| forum/t9801 | Debugging | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-027, UI-049 | - | 7 | strong 6 weak 1 | 7 feature rows extracted and mapped |
| forum/t9841 | File types known to Everything | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-041 | - | 13 | exact 13 | 13 feature rows extracted and mapped |
| forum/t9847 | text/plain file types | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-041 | - | 6 | exact 6 | 6 feature rows extracted and mapped |
| forum/t9875 | TODO | 1.5 | 2026-11-24 | changelog | - | - | 257 | exact 257 | Everything 1.5 TODO list (planned and rejected items; consulted for scope, not a feature source) |
| forum/t9994 | INI Settings | 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-025, SETTINGS-026 | ini_keys | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| support/downloads | Downloads | 1.4 and 1.5 | 2026-11-24 | landing | - | - | 0 | - | download page; download/landing page, used for version facts only |
| support/everything | Everything | 1.4 and 1.5 | 2026-11-24 | landing | - | - | 0 | - | product page; download/landing page, used for version facts only |
| support/everything-1.5 | Everything 1.5 | 1.4 and 1.5 | 2026-11-24 | landing | - | - | 0 | - | 1.5 download page; download/landing page, used for version facts only |
| support/everything-command_line_interface | Command Line Interface | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-009, SDK-006, SDK-007, SDK-008, SDK-009, SDK-010, SDK-011 | cli_es_options | 135 | exact 47 strong 82 weak 6 | 135 feature rows extracted and mapped |
| support/everything-command_line_options | Command Line Options | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-009, ACTION-023, BOOKMARK-018, RESULTS-001, RESULTS-018, RESULTS-036, SDK-012, SDK-013, SDK-014, SDK-015, SDK-016, SDK-017, SDK-018, SDK-019, SDK-020, UI-012, UI-033 | cli_everything_options | 257 | exact 81 strong 165 weak 11 | 257 feature rows extracted and mapped |
| support/everything-customizing | Customizing | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-016, RESULTS-003, RESULTS-004, RESULTS-034, RESULTS-035, UI-053 | - | 29 | exact 4 strong 22 weak 3 | 29 feature rows extracted and mapped |
| support/everything-db | DB | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-060 | - | 7 | exact 7 | 7 feature rows extracted and mapped |
| support/everything-etp | ETP | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-054 | - | 45 | exact 45 | 45 feature rows extracted and mapped |
| support/everything-everything_server | Everything Server | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-056 | - | 24 | exact 24 | 24 feature rows extracted and mapped |
| support/everything-everything_service | Everything Service | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-047 | - | 14 | exact 14 | 14 feature rows extracted and mapped |
| support/everything-file_lists | File Lists | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-019, ACTION-020, ACTION-021, ACTION-022, RESULTS-028, RESULTS-031 | - | 41 | exact 9 strong 31 weak 1 | 41 feature rows extracted and mapped |
| support/everything-find_duplicates | Find Duplicates | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-051 | - | 21 | exact 21 | 21 feature rows extracted and mapped |
| support/everything-folder_indexing | Folder Indexing | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-037 | - | 22 | exact 22 | 22 feature rows extracted and mapped |
| support/everything-http | HTTP | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-055 | - | 61 | exact 61 | 61 feature rows extracted and mapped |
| support/everything-index_journal | Index Journal | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-044 | - | 14 | exact 14 | 14 feature rows extracted and mapped |
| support/everything-indexes | Indexes | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | PROPERTY-005, SETTINGS-033, SETTINGS-034, SETTINGS-035, SETTINGS-036, SETTINGS-037, SETTINGS-038, SETTINGS-039, SETTINGS-040, SETTINGS-042, SETTINGS-043, SETTINGS-048, SETTINGS-049, SETTINGS-050, SETTINGS-051, SETTINGS-052 | - | 96 | exact 30 strong 66 | 96 feature rows extracted and mapped |
| support/everything-ini | INI | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-024, SETTINGS-028, SETTINGS-029, SETTINGS-030 | ini_keys | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| support/everything-installing_everything | Installing Everything | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-059 | - | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| support/everything-keyboard_shortcuts | Keyboard Shortcuts | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-001, ACTION-002, ACTION-004, SEARCH-045, UI-027, UI-028, UI-029, UI-030, UI-054 | - | 96 | exact 95 strong 1 | 96 feature rows extracted and mapped |
| support/everything-language_ids | Language IDs | 1.4 and 1.5 | 2026-11-24 | reference-table | - | - | 0 | - | language-id table |
| support/everything-makevoidtools | makevoidtools | 1.4 and 1.5 | 2026-11-24 | changelog | - | - | 0 | - | site build tooling |
| support/everything-multiple_instances | Multiple Instances | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-053 | - | 9 | exact 9 | 9 feature rows extracted and mapped |
| support/everything-options | Options | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-003, ACTION-006, ACTION-015, ACTION-017, BOOKMARK-013, RESULTS-010, RESULTS-011, RESULTS-012, RESULTS-013, RESULTS-014, RESULTS-015, RESULTS-016, RESULTS-019, RESULTS-022, RESULTS-023, RESULTS-024, RESULTS-029, SEARCH-043, SEARCH-044, SETTINGS-001, SETTINGS-002, SETTINGS-003, SETTINGS-004, SETTINGS-005, SETTINGS-006, SETTINGS-007, SETTINGS-008, SETTINGS-009, SETTINGS-010, SETTINGS-011, SETTINGS-012, SETTINGS-013, SETTINGS-014, SETTINGS-015, SETTINGS-016, SETTINGS-017, SETTINGS-018, SETTINGS-019, SETTINGS-020, SETTINGS-021, SETTINGS-022, SETTINGS-023, UI-008, UI-039, UI-042, UI-045, UI-046, UI-047, UI-055 | options_controls | 203 | exact 166 strong 37 | 203 feature rows extracted and mapped |
| support/everything-plugins | Plugins | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SETTINGS-057 | - | 12 | exact 12 | 12 feature rows extracted and mapped |
| support/everything-previous_versions | Previous Versions | 1.4 and 1.5 | 2026-11-24 | changelog | - | - | 0 | - | 1.4 version history |
| support/everything-properties | Properties | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | PROPERTY-001, PROPERTY-002, PROPERTY-003, PROPERTY-004, PROPERTY-005, PROPERTY-006, PROPERTY-007, PROPERTY-008, PROPERTY-009, PROPERTY-011, PROPERTY-012, PROPERTY-013, PROPERTY-014, PROPERTY-015, PROPERTY-016, PROPERTY-017, PROPERTY-018, PROPERTY-019, PROPERTY-020, PROPERTY-021, PROPERTY-022, PROPERTY-023, PROPERTY-024, PROPERTY-025 | - | 27 | exact 25 strong 2 | 27 feature rows extracted and mapped |
| support/everything-recent_changes | Recent Changes | 1.4 and 1.5 | 2026-11-24 | changelog | - | - | 0 | - | 1.4 recent changes |
| support/everything-result_omissions | Result Omissions | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-053, SEARCH-054, SEARCH-055 | - | 17 | exact 10 strong 7 | 17 feature rows extracted and mapped |
| support/everything-results | Results | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-011, RESULTS-002, RESULTS-016, RESULTS-021, RESULTS-028, UI-037, UI-051 | - | 15 | exact 9 strong 5 weak 1 | 15 feature rows extracted and mapped |
| support/everything-run_history | Run History | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | ACTION-018, ACTION-028, BOOKMARK-015, PROPERTY-010 | - | 9 | exact 1 strong 8 | 9 feature rows extracted and mapped |
| support/everything-sdk | SDK | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SDK-002 | - | 14 | exact 14 | 14 feature rows extracted and mapped |
| support/everything-sdk-c | C | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-clarion | Clarion | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-csharp | CSharp | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SDK-002 | - | 8 | exact 8 | 8 feature rows extracted and mapped |
| support/everything-sdk-everything_cleanup | Everything_CleanUp | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_deleterunhistory | Everything_DeleteRunHistory | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_exit | Everything_Exit | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getbuildnumber | Everything_GetBuildNumber | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getlasterror | Everything_GetLastError | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getmajorversion | Everything_GetMajorVersion | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getmatchcase | Everything_GetMatchCase | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getmatchpath | Everything_GetMatchPath | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getmatchwholeword | Everything_GetMatchWholeWord | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getmax | Everything_GetMax | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getminorversion | Everything_GetMinorVersion | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getnumfileresults | Everything_GetNumFileResults | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getnumfolderresults | Everything_GetNumFolderResults | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getnumresults | Everything_GetNumResults | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getoffset | Everything_GetOffset | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getregex | Everything_GetRegex | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getreplyid | Everything_GetReplyID | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getreplywindow | Everything_GetReplyWindow | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getrequestflags | Everything_GetRequestFlags | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultattributes | Everything_GetResultAttributes | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultdateaccessed | Everything_GetResultDateAccessed | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultdatecreated | Everything_GetResultDateCreated | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultdatemodified | Everything_GetResultDateModified | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultdaterecentlychanged | Everything_GetResultDateRecentlyChanged | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultdaterun | Everything_GetResultDateRun | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultextension | Everything_GetResultExtension | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultfilelistfilename | Everything_GetResultFileListFileName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultfilename | Everything_GetResultFileName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultfullpathname | Everything_GetResultFullPathName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresulthighlightedfilename | Everything_GetResultHighlightedFileName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresulthighlightedfullpathandfilename | Everything_GetResultHighlightedFullPathAndFileName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresulthighlightedpath | Everything_GetResultHighlightedPath | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultlistrequestflags | Everything_GetResultListRequestFlags | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultlistsort | Everything_GetResultListSort | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultpath | Everything_GetResultPath | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultruncount | Everything_GetResultRunCount | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getresultsize | Everything_GetResultSize | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getrevision | Everything_GetRevision | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getruncountfromfilename | Everything_GetRunCountFromFileName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getsearch | Everything_GetSearch | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_getsort | Everything_GetSort | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_gettargetmachine | Everything_GetTargetMachine | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_gettotfileresults | Everything_GetTotFileResults | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_gettotfolderresults | Everything_GetTotFolderResults | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_gettotresults | Everything_GetTotResults | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_incruncountfromfilename | Everything_IncRunCountFromFileName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isadmin | Everything_IsAdmin | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isappdata | Everything_IsAppData | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isdbloaded | Everything_IsDBLoaded | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isfastsort | Everything_IsFastSort | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isfileinfoindexed | Everything_IsFileInfoIndexed | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isfileresult | Everything_IsFileResult | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isfolderresult | Everything_IsFolderResult | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isqueryreply | Everything_IsQueryReply | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_isvolumeresult | Everything_IsVolumeResult | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_query | Everything_Query | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SDK-002 | - | 7 | exact 7 | 7 feature rows extracted and mapped |
| support/everything-sdk-everything_rebuilddb | Everything_RebuildDB | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_reset | Everything_Reset | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_savedb | Everything_SaveDB | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_saverunhistory | Everything_SaveRunHistory | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setmatchcase | Everything_SetMatchCase | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setmatchpath | Everything_SetMatchPath | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setmatchwholeword | Everything_SetMatchWholeWord | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setmax | Everything_SetMax | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setoffset | Everything_SetOffset | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setregex | Everything_SetRegex | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setreplyid | Everything_SetReplyID | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setreplywindow | Everything_SetReplyWindow | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setrequestflags | Everything_SetRequestFlags | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setruncountfromfilename | Everything_SetRunCountFromFileName | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setsearch | Everything_SetSearch | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_setsort | Everything_SetSort | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_sortresultsbypath | Everything_SortResultsByPath | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-everything_updateallfolderindexes | Everything_UpdateAllFolderIndexes | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-ipc | IPC | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SDK-002 | - | 3 | exact 3 | 3 feature rows extracted and mapped |
| support/everything-sdk-ipc_c_example | IPC C Example | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SDK-002 | - | 5 | exact 5 | 5 feature rows extracted and mapped |
| support/everything-sdk-python | Python | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-sdk-visual_basic | Visual Basic | 1.4 and 1.5 | 2026-11-24 | sdk-reference | - | - | 0 | - | SDK 1.4 function reference (functions are registry items in sdk2_functions) |
| support/everything-search_functions | Search Functions | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | PROPERTY-026, SEARCH-002, SEARCH-003, SEARCH-004, SEARCH-005, SEARCH-007, SEARCH-024, SEARCH-025, SEARCH-026, SEARCH-027, SEARCH-028, SEARCH-029, SEARCH-030, SEARCH-031, SEARCH-032, SEARCH-033, SEARCH-034, SEARCH-035, SEARCH-036 | search_syntax | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| support/everything-search_history | Search History | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | BOOKMARK-010, BOOKMARK-011, BOOKMARK-012, SEARCH-045 | - | 11 | exact 6 strong 5 | 11 feature rows extracted and mapped |
| support/everything-search_modifiers | Search Modifiers | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-008, SEARCH-037 | search_modifiers | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| support/everything-search_syntax | Search Syntax | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | SEARCH-001, SEARCH-006, SEARCH-013 | - | 35 | exact 22 strong 5 weak 8 | 35 feature rows extracted and mapped |
| support/everything-searching | Searching | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | PROPERTY-027, SEARCH-001, SEARCH-008, SEARCH-009, SEARCH-016, SEARCH-017, SEARCH-018, SEARCH-019, SEARCH-020, SEARCH-021, SEARCH-022, SEARCH-023, SEARCH-046, SEARCH-050, SEARCH-056, SEARCH-057 | - | 87 | exact 43 strong 34 weak 10 | 87 feature rows extracted and mapped |
| support/everything-supported_languages | Supported Languages | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | UI-042 | - | 0 | - | no separate feature rows; the registry feature for this page was audited from the page text |
| support/everything-translating | Translating | 1.4 and 1.5 | 2026-11-24 | support-notes | - | - | 0 | - | instructions for translators; no toolbar counterpart |
| support/everything-troubleshooting | Troubleshooting | 1.4 and 1.5 | 2026-11-24 | support-notes | - | - | 0 | - | troubleshooting guide for the Everything service and client; UI-025 covers the Troubleshooting Information dialog |
| support/everything-uninstalling_everything | Uninstalling Everything | 1.4 and 1.5 | 2026-11-24 | support-notes | - | - | 0 | - | uninstalling Everything itself; no toolbar counterpart |
| support/everything-using_everything | Using Everything | 1.4 and 1.5 | 2026-11-24 | feature-rows-extracted | UI-001, UI-002, UI-031, UI-037 | - | 37 | exact 6 strong 22 weak 9 | 37 feature rows extracted and mapped |
| support/everything-whats_new | What's New | 1.4 and 1.5 | 2026-11-24 | changelog | - | - | 0 | - | 1.4 what's new |

Community threads with developer replies (not documentation, indexed for clarification lookup): 389.
