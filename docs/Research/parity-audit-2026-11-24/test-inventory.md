# Test inventory (deterministic)

Generated 2026-11-24 by scanning tracked test sources. `asserts` counts assertion-like calls between a test's first line and the next test's first line; read the test before judging it.

Test methods: 534 (theories 40) in 64 files. Zero-assert tests: 11. Tests using a fake or stub: 62. Live-gated tests: 8. WPF-dependent tests: 28.

| Test file | Area (by name) | Tests | Asserts | Zero-assert | Fake/stub | Live-gated | WPF |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| AdvancedSearchDialogPersistenceTests.cs | SEARCH advanced search | 2 | 13 | 0 | 1 | 0 | 2 |
| AdvancedSearchQueryTests.cs | SEARCH advanced search | 29 | 40 | 0 | 0 | 0 | 0 |
| AliasStoreTests.cs | EXTRA typo search | 8 | 12 | 0 | 0 | 0 | 0 |
| BatchRenameApplyTests.cs | ACTION rename | 7 | 9 | 0 | 0 | 0 | 0 |
| BatchRenameEngineTests.cs | ACTION rename | 51 | 72 | 0 | 0 | 0 | 0 |
| BookmarkBarInfoTests.cs | BOOKMARK | 5 | 5 | 0 | 0 | 0 | 0 |
| ColumnLayoutPersistenceTests.cs | RESULTS columns | 5 | 9 | 0 | 0 | 0 | 0 |
| ColumnLayoutSettingsPersistenceTests.cs | RESULTS columns | 1 | 4 | 0 | 0 | 0 | 0 |
| ColumnLayoutViewLifecycleTests.cs | RESULTS columns | 1 | 26 | 0 | 0 | 0 | 1 |
| ColumnVisibilityStateTests.cs | RESULTS columns | 11 | 23 | 0 | 0 | 0 | 0 |
| DefaultToWindowModeSettingsPersistenceTests.cs | SETTINGS | 2 | 3 | 0 | 0 | 0 | 0 |
| DetailsSelectionThemeTests.cs | UI themes | 2 | 22 | 0 | 0 | 0 | 2 |
| DragSelectionBuilderTests.cs | RESULTS selection | 5 | 7 | 0 | 0 | 0 | 0 |
| EditOperationPlannerTests.cs | ACTION | 21 | 34 | 0 | 0 | 0 | 0 |
| EverythingBookmarkImportTests.cs | BOOKMARK import | 12 | 118 | 0 | 0 | 0 | 0 |
| EverythingImporterTests.cs | BOOKMARK import | 12 | 62 | 0 | 4 | 0 | 0 |
| EverythingItemsProviderTests.cs | RESULTS pipeline | 5 | 12 | 0 | 5 | 0 | 0 |
| EverythingLauncherArgumentsTests.cs | SDK launch | 8 | 10 | 0 | 0 | 0 | 0 |
| EverythingLegacyLiveIntegrationTests.cs | SDK live | 1 | 24 | 0 | 0 | 1 | 0 |
| EverythingLiveIntegrationTests.cs | SDK live | 2 | 24 | 0 | 1 | 2 | 0 |
| EverythingLiveRangeDiagnostics.cs | SDK live | 2 | 13 | 0 | 0 | 2 | 0 |
| ExtendedResultPropertyTests.cs | PROPERTY | 2 | 11 | 0 | 0 | 0 | 0 |
| FallbackQueryPlannerTests.cs | STABILITY/EXTRA typo search | 15 | 30 | 0 | 9 | 0 | 0 |
| FileOperationOutcomeTests.cs | ACTION | 13 | 68 | 0 | 0 | 0 | 0 |
| FilenameTokenizerTests.cs | EXTRA typo search | 4 | 13 | 0 | 0 | 0 | 0 |
| FolderQueryFactoryTests.cs | UI folder sidebar | 6 | 12 | 0 | 1 | 0 | 0 |
| HighContrastResourceTests.cs | UI themes | 1 | 20 | 0 | 0 | 0 | 1 |
| LaunchRequestTests.cs | EXTRA window mode | 5 | 9 | 0 | 0 | 0 | 0 |
| LongWordDistanceCorrectionTests.cs | EXTRA typo search | 10 | 25 | 0 | 0 | 0 | 0 |
| MultiSortTests.cs | RESULTS sorting | 13 | 27 | 0 | 1 | 0 | 0 |
| PagedExtensionGroupingTests.cs | EXTRA grouping | 13 | 60 | 0 | 12 | 0 | 0 |
| PerformanceBenchmarks.cs | STABILITY performance | 10 | 3 | 9 | 4 | 1 | 0 |
| PipePropertyValueMappingTests.cs | SDK properties | 12 | 12 | 0 | 0 | 0 | 0 |
| RegisteredPreviewHostTests.cs | RESULTS preview | 2 | 5 | 0 | 0 | 1 | 1 |
| ResultIconLifecycleTests.cs | RESULTS icons | 1 | 2 | 0 | 0 | 0 | 1 |
| ResultsExportTests.cs | RESULTS export | 16 | 50 | 0 | 3 | 0 | 0 |
| SafeLiteralClassifierTests.cs | SEARCH syntax protection | 6 | 19 | 0 | 0 | 0 | 0 |
| SearchBookmarkStoreTests.cs | BOOKMARK | 22 | 153 | 0 | 1 | 0 | 0 |
| SearchHistoryMenuTests.cs | BOOKMARK history | 6 | 48 | 0 | 1 | 0 | 6 |
| SearchResultHumanSizeTests.cs | PROPERTY size | 3 | 3 | 0 | 0 | 0 | 0 |
| SearchSessionTests.cs | SEARCH/UI pipeline | 16 | 42 | 0 | 1 | 0 | 0 |
| SearchTabTests.cs | UI tabs | 23 | 81 | 0 | 1 | 0 | 0 |
| SearchWindowActivationResolverTests.cs | EXTRA window mode | 5 | 8 | 0 | 0 | 0 | 0 |
| SettingsPersistenceTests.cs | SETTINGS | 13 | 28 | 0 | 0 | 0 | 0 |
| SettingsSearchFilterTests.cs | EXTRA settings search | 15 | 27 | 0 | 0 | 0 | 0 |
| ShellContextMenuSelectionTests.cs | ACTION context menu | 7 | 7 | 0 | 0 | 0 | 0 |
| ShellFileOperationInteropTests.cs | ACTION | 3 | 9 | 0 | 0 | 0 | 0 |
| ShellFileOperationsLiveTests.cs | ACTION live | 1 | 1 | 0 | 0 | 1 | 0 |
| SortCycleTests.cs | RESULTS sorting | 5 | 7 | 0 | 0 | 0 | 0 |
| SortMenuItemsTests.cs | RESULTS sorting | 4 | 8 | 0 | 0 | 0 | 0 |
| StatusBarTextTests.cs | RESULTS status | 1 | 1 | 0 | 0 | 0 | 0 |
| SymSpellCandidateProviderConcurrencyTests.cs | EXTRA typo search | 1 | 6 | 0 | 0 | 0 | 0 |
| SymSpellCandidateProviderTests.cs | EXTRA typo search | 15 | 52 | 0 | 0 | 0 | 0 |
| ThemeServiceCustomLayerPathTests.cs | UI themes | 6 | 12 | 0 | 0 | 0 | 0 |
| ThemeServiceNavigationViewTransitionTests.cs | UI themes | 1 | 0 | 1 | 0 | 0 | 1 |
| ThumbnailPresentationTests.cs | RESULTS thumbnails/preview | 4 | 13 | 1 | 0 | 0 | 1 |
| ThumbnailProviderTests.cs | RESULTS thumbnails/preview | 9 | 24 | 0 | 0 | 0 | 0 |
| TokenVocabularyTests.cs | EXTRA typo search | 5 | 13 | 0 | 0 | 0 | 0 |
| TypoFallbackClientTests.cs | STABILITY/EXTRA typo search | 8 | 21 | 0 | 8 | 0 | 0 |
| VocabularyRefresherTests.cs | EXTRA typo search | 10 | 46 | 0 | 3 | 0 | 0 |
| WindowPlacementStoreTests.cs | UI windows | 10 | 23 | 0 | 0 | 0 | 7 |
| WindowScopeTests.cs | UI windows | 2 | 64 | 0 | 2 | 0 | 2 |
| WindowShutdownRaceTests.cs | STABILITY | 4 | 44 | 0 | 4 | 0 | 3 |
| WindowsPathValidatorTests.cs | ACTION rename | 14 | 23 | 0 | 0 | 0 | 0 |

## Zero-assert test methods (verify by reading)

- `PerformanceBenchmarks.cs:200` BenchmarkA_CandidateLookup
- `PerformanceBenchmarks.cs:267` BenchmarkA_RequiredTypoCases
- `PerformanceBenchmarks.cs:298` BenchmarkB_PlannerLatency
- `PerformanceBenchmarks.cs:321` BenchmarkC_FastPathOverhead
- `PerformanceBenchmarks.cs:363` BenchmarkD_ZeroResultCorrectionPath
- `PerformanceBenchmarks.cs:423` BenchmarkE_BootstrapAndCache
- `PerformanceBenchmarks.cs:500` BenchmarkG_DictionaryDistanceTwoVersusThree
- `PerformanceBenchmarks.cs:583` BenchmarkH_DistanceSweepOneToSeven
- `PerformanceBenchmarks.cs:788` BenchmarkF_LiveEverything
- `ThemeServiceNavigationViewTransitionTests.cs:33` ReapplyingAppWindowThemeDuringFluentWindowNavigationViewTransitionsDoesNotRaiseDispatcherError
- `ThumbnailPresentationTests.cs:129` DetailsAndListViewsRenderVisibleHeadersOnlyAtGroupBoundaries

## Live-gated test methods (need a real Everything or shell)

- `EverythingLegacyLiveIntegrationTests.cs:32` LiveLegacyClient_CountRangeSortAndQueryFlags
- `EverythingLiveIntegrationTests.cs:39` LiveEverything_TypoFallbackAndSyntaxSafety
- `EverythingLiveIntegrationTests.cs:133` LiveEverything_DistanceSweepOneToSeven_EndToEnd
- `EverythingLiveRangeDiagnostics.cs:38` Probe_RangeViewportBehaviour
- `EverythingLiveRangeDiagnostics.cs:102` Probe_ExtensionSortKeepsAsciiCaseVariantsTogetherAndReturnsRawKeys
- `PerformanceBenchmarks.cs:788` BenchmarkF_LiveEverything
- `RegisteredPreviewHostTests.cs:39` RegisteredTxtAndRtf_RenderResizeSwitchAndReleaseFixture
- `ShellFileOperationsLiveTests.cs:24` ShellCopyMoveAndRenameOperationsChangeOnlyTheFixtureFiles
