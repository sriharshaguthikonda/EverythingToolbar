# SDK capability matrix

Generated from the vendored headers (`EverythingSDK3/include/Everything3.h` for Everything 1.5 and `EverythingSDK/include/Everything.h` for Everything 1.4) and a scan of tracked C# at commit `403d6c92bd4f`. A function is **used** when its identifier appears in non-test code of the toolbar. `Header line` points at the declaration in the vendored header.

The router prefers the SDK3 named-pipe client and falls back to the SDK2 window-message client when the pipe client cannot connect or when the legacy SDK is forced (`EverythingToolbar.Platform/Search/EverythingClientRouter.cs:49-70`, setting `IsForceLegacySdk`). Nothing in this table was invented: only functions declared in the two headers are listed.

## Everything 1.5 SDK (named pipe): 171 functions declared, 39 used, 132 unused

| Group | Declared | Used |
| --- | --- | --- |
| Set Search Functions | 26 | 13 |
| General Functions | 12 | 6 |
| (ungrouped) | 2 | 0 |
| Run History Functions | 9 | 1 |
| Folder Size Functions | 3 | 0 |
| System Replacement Functions | 10 | 0 |
| Property Information Functions | 15 | 1 |
| Get Search Functions | 25 | 0 |
| Search Functions | 6 | 3 |
| Result Functions | 59 | 15 |
| Journal Functions | 4 | 0 |

## Everything 1.4 SDK (window messages): 87 functions declared, 24 used, 63 unused

| Group | Declared | Used |
| --- | --- | --- |
| (ungrouped) | 87 | 24 |

## Capabilities the SDK offers and the toolbar does not use yet

Each row names the registry features that would use the calls and the recommended change. Rows marked as deliberately unused are backend-owned maintenance that stays in Everything.

| SDK | Functions | Group | What it offers | Registry features (status) | Recommendation |
| --- | --- | --- | --- | --- | --- |
| SDK3 | `Everything3_SetSearchSortMix, Everything3_SetSearchFoldersFirst` | Set Search Functions | Per-query mix of files and folders and folders-first ordering | RESULTS-008 MISSING | Call both from the pipe client when the user picks the matching Sort By entry; the SDK2 path has no equivalent, so hide the entries there. |
| SDK3 | `Everything3_AddSearchPropertyRequestFormatted, GetResultPropertyTextFormattedW` | Set Search / Result Functions | Property values already formatted for display by Everything | PROPERTY-021 PARTIAL, PROPERTY-012 MISSING, RESULTS-029 PARTIAL, RESULTS-034 PARTIAL | Use for any new property column so dates, sizes and types render as in Everything instead of adding a formatter per property in the toolbar. |
| SDK3 | `Everything3_GetResultPropertyTextW, GetResultPropertyBYTE .. GetResultPropertyPropVariant` | Result Functions | Typed readers for every property value type | PROPERTY-012 MISSING, PROPERTY-026 BACKEND_SUPPORTED, PROPERTY-027 BACKEND_SUPPORTED | Required for dynamic columns: read each requested property with the reader that matches its value type. |
| SDK3 | `Everything3_FindPropertyW, GetPropertyNameW, GetPropertyType, IsPropertyIndexed, IsPropertyRightAligned, IsPropertySortDescending, GetPropertyDefaultWidth` | Property Information Functions | Property discovery: name, type, index state, alignment, default sort direction and width | SDK-003 BACKEND_SUPPORTED, PROPERTY-012 MISSING, RESULTS-030 PARTIAL | Build the property picker from these calls instead of a hard-coded list; use the default width and alignment for new columns. |
| SDK3 | `Everything3_SetSearchRequestTotalSize, GetResultListTotalSize` | Set Search / Result Functions | Total size of the whole result set | RESULTS-019 PARTIAL | Request the total size and show it in the status bar; it replaces summing pages in the toolbar. |
| SDK3 | `Everything3_GetResultListFolderCount, GetResultListFileCount` | Result Functions | Folder and file counts of the result set | RESULTS-019 PARTIAL, UI-032 MISSING | Feed the status bar format parts (files and folders) without a second query. |
| SDK3 | `Everything3_IsResultListChange, WaitForResultListChange, Everything3_Sort` | Search Functions | Wait for the result list to change instead of polling | SDK-004 BACKEND_SUPPORTED, STABILITY-001 PARTIAL, STABILITY-006 FULL | Use in the reconnect and stale-result guards: block on WaitForResultListChange instead of timed retries; keep the existing cancellation tokens. |
| SDK3 | `Everything3_GetRunCountFromFilenameW, Everything3_SetRunCountFromFilenameW` | Run History Functions | Read and set the run count of an item | ACTION-018 PARTIAL, ACTION-028 PARTIAL, RESULTS-018 MISSING | Set Run Count dialog and open most-run: sort by Run Count descending and open the first result. |
| SDK3 | `Everything3_GetFolderSizeFromFilenameW` | Folder Size Functions | Folder size for one path | PROPERTY-005 FULL | Show the size of a folder that is not in the current result page (for example in the status bar or the preview pane). |
| SDK3 | `Everything3_GetFileAttributesExW, FindFirstFileW, FindNextFileW, FindClose` | System Replacement Functions | GetFileAttributesEx, FindFirstFile, FindNextFile and FindClose with the Win32 signatures, answered by Everything | RESULTS-020 MISSING, STABILITY-002 FULL | Evaluate as the SDK route for reading size, dates and attributes of a selected item on demand; confirm in a live run whether they read from disk when the index holds no value before relying on them. |
| SDK3 | `Everything3_GetJournalInfo, Everything3_ReadJournalW` | Journal Functions | Recent file system changes recorded by Everything | SETTINGS-044 BACKEND_SUPPORTED, BOOKMARK-012 PARTIAL | Not needed for parity now; a later recent-changes view can read the journal instead of rescanning. |
| SDK3 | `Everything3_IsDBLoaded, Everything3_GetIPCPipeVersion, Everything3_GetBuildNumber` | General Functions | Backend state and version facts | STABILITY-006 FULL, STABILITY-008 FULL | Report these in the troubleshooting information dialog so a user can see why no results arrive. |
| SDK3 | `Everything3_ShutdownClient` | General Functions | Cancel all pending requests at once | STABILITY-013 FULL | Call on shutdown so pending searches do not outlive the process; confirm against the existing shutdown ordering first. |
| SDK2 | `Everything_GetResultDateCreated, GetResultDateAccessed, GetResultAttributes, GetResultExtensionW, GetResultHighlightedPathW` | Result functions | Properties the SDK2 client does not read | PROPERTY-003 FULL, PROPERTY-004 FULL, PROPERTY-007 FULL, PROPERTY-008 FULL, PROPERTY-009 FULL | The Everything 1.4 fallback shows size and date modified only. Reading these five calls gives the 1.4 path the same columns as the 1.5 path. |
| SDK2 | `Everything_GetResultRunCount, GetResultDateRun, GetResultDateRecentlyChanged` | Result functions | Run history columns on the 1.4 path | PROPERTY-010 FULL | Same columns as SDK3; cheap to add for users who force the legacy SDK. |
| SDK2 | `Everything_SetRunCountFromFileNameW, Everything_GetRunCountFromFileNameW, Everything_IncRunCountFromFileNameW` | Run history functions | Run count maintenance on the 1.4 path | ACTION-018 PARTIAL | The IPC client already increments run counts through its own declaration Everything_IncRunCountFromFileName (EverythingToolbar.Platform/Search/EverythingIpcClient.cs:456-459), which the vendored header does not declare (it declares only the W and A variants). Add get and set for the Set Run Count dialog. |
| SDK2 | `Everything_IsDBLoaded, Everything_GetTargetMachine, Everything_IsAdmin` | General functions | Backend state | STABILITY-006 FULL | Use for the backend-state line in troubleshooting information on the legacy path. |
| SDK2 | `Everything_RebuildDB, UpdateAllFolderIndexes, SaveDB, Exit` | Database and control functions | Control of the Everything database from a client | SDK-016 NOT_APPLICABLE, UI-020 MISSING | Deliberately unused: index maintenance stays in Everything's own window and service (see NOT_APPLICABLE SDK-016). |

Note on match options: the search box menu offers Match Diacritics, Match Prefix, Match Suffix, Ignore Punctuation and Ignore Whitespace. The toolbar applies them by wrapping the search text with the matching modifiers (`EverythingToolbar.App/Search/SearchState.cs:350-445`) and does not call the SDK3 setters `SetSearchMatchDiacritics`, `SetSearchMatchPrefix`, `SetSearchMatchSuffix`, `SetSearchIgnorePunctuation` or `SetSearchWhitespace`; those five setters therefore show as unused.

## Function detail: Everything 1.5 SDK

| Function | Group | Used | Files | Header line | Description from the header |
| --- | --- | --- | --- | --- | --- |
| `Everything3_GetResultListPropertyRequestOffset` | (ungrouped) | - | - | 1037 |  |
| `Everything_GetTargetMachine` | (ungrouped) | - | - | 919 |  |
| `Everything3_GetFolderSizeFromFilenameA` | Folder Size Functions | - | - | 932 |  |
| `Everything3_GetFolderSizeFromFilenameUTF8` | Folder Size Functions | - | - | 930 |  |
| `Everything3_GetFolderSizeFromFilenameW` | Folder Size Functions | - | - | 931 |  |
| `Everything3_ConnectA` | General Functions | - | - | 901 |  |
| `Everything3_ConnectUTF8` | General Functions | - | - | 899 | Connect to Everything instance name can be NULL or an empty string to connect to the main unnamed instance. |
| `Everything3_ConnectW` | General Functions | used | EverythingPipeClient.cs | 900 |  |
| `Everything3_DestroyClient` | General Functions | used | EverythingPipeClient.cs | 911 | Destroy an Everything client. disconnects from everything and frees any resources back to the system. |
| `Everything3_GetBuildNumber` | General Functions | - | - | 918 |  |
| `Everything3_GetIPCPipeVersion` | General Functions | - | - | 914 | general |
| `Everything3_GetLastError` | General Functions | used | EverythingPipeClient.cs | 895 | retrieve the last error for the current thread. can return EVERYTHING3_OK or one of the EVERYTHING3_ERROR_* ty… |
| `Everything3_GetMajorVersion` | General Functions | used | EverythingPipeClient.cs | 915 |  |
| `Everything3_GetMinorVersion` | General Functions | used | EverythingPipeClient.cs | 916 |  |
| `Everything3_GetRevision` | General Functions | used | EverythingPipeClient.cs | 917 |  |
| `Everything3_IsDBLoaded` | General Functions | - | - | 920 |  |
| `Everything3_ShutdownClient` | General Functions | - | - | 907 | cancels all pending requests. causes any blocking calls to return immediately. no more commands can be issued … |
| `Everything3_GetSearchFoldersFirst` | Get Search Functions | - | - | 999 |  |
| `Everything3_GetSearchHideResultOmissions` | Get Search Functions | - | - | 1001 |  |
| `Everything3_GetSearchIgnorePunctuation` | Get Search Functions | - | - | 996 |  |
| `Everything3_GetSearchMatchCase` | Get Search Functions | - | - | 990 | Get the search state. |
| `Everything3_GetSearchMatchDiacritics` | Get Search Functions | - | - | 991 |  |
| `Everything3_GetSearchMatchPath` | Get Search Functions | - | - | 993 |  |
| `Everything3_GetSearchMatchPrefix` | Get Search Functions | - | - | 994 |  |
| `Everything3_GetSearchMatchSuffix` | Get Search Functions | - | - | 995 |  |
| `Everything3_GetSearchMatchWholeWords` | Get Search Functions | - | - | 992 |  |
| `Everything3_GetSearchPropertyRequestCount` | Get Search Functions | - | - | 1009 |  |
| `Everything3_GetSearchPropertyRequestFormat` | Get Search Functions | - | - | 1012 |  |
| `Everything3_GetSearchPropertyRequestHighlight` | Get Search Functions | - | - | 1011 |  |
| `Everything3_GetSearchPropertyRequestPropertyId` | Get Search Functions | - | - | 1010 |  |
| `Everything3_GetSearchRegex` | Get Search Functions | - | - | 998 |  |
| `Everything3_GetSearchRequestTotalSize` | Get Search Functions | - | - | 1000 |  |
| `Everything3_GetSearchSortAscending` | Get Search Functions | - | - | 1008 |  |
| `Everything3_GetSearchSortCount` | Get Search Functions | - | - | 1006 |  |
| `Everything3_GetSearchSortMix` | Get Search Functions | - | - | 1002 |  |
| `Everything3_GetSearchSortPropertyId` | Get Search Functions | - | - | 1007 |  |
| `Everything3_GetSearchTextA` | Get Search Functions | - | - | 1005 |  |
| `Everything3_GetSearchTextUTF8` | Get Search Functions | - | - | 1003 |  |
| `Everything3_GetSearchTextW` | Get Search Functions | - | - | 1004 |  |
| `Everything3_GetSearchViewportCount` | Get Search Functions | - | - | 1014 |  |
| `Everything3_GetSearchViewportOffset` | Get Search Functions | - | - | 1013 |  |
| `Everything3_GetSearchWhitespace` | Get Search Functions | - | - | 997 |  |
| `Everything3_GetJournalInfo` | Journal Functions | - | - | 1087 | Journal |
| `Everything3_ReadJournalA` | Journal Functions | - | - | 1090 |  |
| `Everything3_ReadJournalUTF8` | Journal Functions | - | - | 1088 |  |
| `Everything3_ReadJournalW` | Journal Functions | - | - | 1089 |  |
| `Everything3_FindPropertyA` | Property Information Functions | - | - | 947 |  |
| `Everything3_FindPropertyUTF8` | Property Information Functions | - | - | 945 | Find Properties and get property information |
| `Everything3_FindPropertyW` | Property Information Functions | - | - | 946 |  |
| `Everything3_GetPropertyCanonicalNameA` | Property Information Functions | - | - | 953 |  |
| `Everything3_GetPropertyCanonicalNameUTF8` | Property Information Functions | - | - | 951 |  |
| `Everything3_GetPropertyCanonicalNameW` | Property Information Functions | - | - | 952 |  |
| `Everything3_GetPropertyDefaultWidth` | Property Information Functions | - | - | 959 |  |
| `Everything3_GetPropertyNameA` | Property Information Functions | - | - | 950 |  |
| `Everything3_GetPropertyNameUTF8` | Property Information Functions | - | - | 948 |  |
| `Everything3_GetPropertyNameW` | Property Information Functions | - | - | 949 |  |
| `Everything3_GetPropertyType` | Property Information Functions | - | - | 954 |  |
| `Everything3_IsPropertyFastSort` | Property Information Functions | used | EverythingPipeClient.cs | 956 |  |
| `Everything3_IsPropertyIndexed` | Property Information Functions | - | - | 955 |  |
| `Everything3_IsPropertyRightAligned` | Property Information Functions | - | - | 957 |  |
| `Everything3_IsPropertySortDescending` | Property Information Functions | - | - | 958 |  |
| `Everything3_GetResultAttributes` | Result Functions | used | EverythingPipeClient.cs | 1078 |  |
| `Everything3_GetResultDateAccessed` | Result Functions | used | EverythingPipeClient.cs | 1077 |  |
| `Everything3_GetResultDateCreated` | Result Functions | used | EverythingPipeClient.cs | 1076 |  |
| `Everything3_GetResultDateModified` | Result Functions | used | EverythingPipeClient.cs | 1075 |  |
| `Everything3_GetResultDateRecentlyChanged` | Result Functions | used | EverythingPipeClient.cs | 1079 |  |
| `Everything3_GetResultDateRun` | Result Functions | used | EverythingPipeClient.cs | 1081 |  |
| `Everything3_GetResultExtensionA` | Result Functions | - | - | 1071 |  |
| `Everything3_GetResultExtensionUTF8` | Result Functions | - | - | 1069 |  |
| `Everything3_GetResultExtensionW` | Result Functions | used | EverythingPipeClient.cs | 1070 |  |
| `Everything3_GetResultFilelistFilenameA` | Result Functions | - | - | 1084 |  |
| `Everything3_GetResultFilelistFilenameUTF8` | Result Functions | - | - | 1082 |  |
| `Everything3_GetResultFilelistFilenameW` | Result Functions | - | - | 1083 |  |
| `Everything3_GetResultFullPathNameA` | Result Functions | - | - | 1067 |  |
| `Everything3_GetResultFullPathNameUTF8` | Result Functions | - | - | 1065 |  |
| `Everything3_GetResultFullPathNameW` | Result Functions | used | EverythingPipeClient.cs | 1066 |  |
| `Everything3_GetResultListCount` | Result Functions | used | EverythingPipeClient.cs | 1027 |  |
| `Everything3_GetResultListFileCount` | Result Functions | - | - | 1026 |  |
| `Everything3_GetResultListFolderCount` | Result Functions | - | - | 1025 | Result list. |
| `Everything3_GetResultListPropertyRequestCount` | Result Functions | - | - | 1034 |  |
| `Everything3_GetResultListPropertyRequestPropertyId` | Result Functions | - | - | 1035 |  |
| `Everything3_GetResultListPropertyRequestValueType` | Result Functions | - | - | 1036 |  |
| `Everything3_GetResultListSortAscending` | Result Functions | - | - | 1033 |  |
| `Everything3_GetResultListSortCount` | Result Functions | - | - | 1031 |  |
| `Everything3_GetResultListSortPropertyId` | Result Functions | - | - | 1032 |  |
| `Everything3_GetResultListTotalSize` | Result Functions | - | - | 1028 |  |
| `Everything3_GetResultListViewportCount` | Result Functions | used | EverythingPipeClient.cs | 1030 |  |
| `Everything3_GetResultListViewportOffset` | Result Functions | - | - | 1029 |  |
| `Everything3_GetResultNameA` | Result Functions | - | - | 1061 |  |
| `Everything3_GetResultNameUTF8` | Result Functions | - | - | 1059 |  |
| `Everything3_GetResultNameW` | Result Functions | - | - | 1060 |  |
| `Everything3_GetResultPathA` | Result Functions | - | - | 1064 |  |
| `Everything3_GetResultPathUTF8` | Result Functions | - | - | 1062 |  |
| `Everything3_GetResultPathW` | Result Functions | - | - | 1063 |  |
| `Everything3_GetResultPropertyBYTE` | Result Functions | - | - | 1049 |  |
| `Everything3_GetResultPropertyBlob` | Result Functions | - | - | 1057 |  |
| `Everything3_GetResultPropertyDIMENSIONS` | Result Functions | - | - | 1054 |  |
| `Everything3_GetResultPropertyDWORD` | Result Functions | - | - | 1051 |  |
| `Everything3_GetResultPropertyINT32` | Result Functions | - | - | 1056 |  |
| `Everything3_GetResultPropertyPropVariant` | Result Functions | - | - | 1058 |  |
| `Everything3_GetResultPropertySIZE_T` | Result Functions | - | - | 1055 |  |
| `Everything3_GetResultPropertyTextA` | Result Functions | - | - | 1042 |  |
| `Everything3_GetResultPropertyTextFormattedA` | Result Functions | - | - | 1045 |  |
| `Everything3_GetResultPropertyTextFormattedUTF8` | Result Functions | - | - | 1043 |  |
| `Everything3_GetResultPropertyTextFormattedW` | Result Functions | - | - | 1044 |  |
| `Everything3_GetResultPropertyTextHighlightedA` | Result Functions | - | - | 1048 |  |
| `Everything3_GetResultPropertyTextHighlightedUTF8` | Result Functions | - | - | 1046 |  |
| `Everything3_GetResultPropertyTextHighlightedW` | Result Functions | used | EverythingPipeClient.cs | 1047 |  |
| `Everything3_GetResultPropertyTextUTF8` | Result Functions | - | - | 1040 |  |
| `Everything3_GetResultPropertyTextW` | Result Functions | - | - | 1041 |  |
| `Everything3_GetResultPropertyUINT128` | Result Functions | - | - | 1053 |  |
| `Everything3_GetResultPropertyUINT64` | Result Functions | - | - | 1052 |  |
| `Everything3_GetResultPropertyWORD` | Result Functions | - | - | 1050 |  |
| `Everything3_GetResultRunCount` | Result Functions | used | EverythingPipeClient.cs | 1080 |  |
| `Everything3_GetResultSize` | Result Functions | used | EverythingPipeClient.cs | 1068 |  |
| `Everything3_GetResultTypeA` | Result Functions | - | - | 1074 |  |
| `Everything3_GetResultTypeUTF8` | Result Functions | - | - | 1072 |  |
| `Everything3_GetResultTypeW` | Result Functions | used | EverythingPipeClient.cs | 1073 |  |
| `Everything3_IsFolderResult` | Result Functions | used | EverythingPipeClient.cs | 1038 |  |
| `Everything3_IsRootResult` | Result Functions | - | - | 1039 |  |
| `Everything3_GetRunCountFromFilenameA` | Run History Functions | - | - | 923 |  |
| `Everything3_GetRunCountFromFilenameUTF8` | Run History Functions | - | - | 921 |  |
| `Everything3_GetRunCountFromFilenameW` | Run History Functions | - | - | 922 |  |
| `Everything3_IncRunCountFromFilenameA` | Run History Functions | - | - | 929 |  |
| `Everything3_IncRunCountFromFilenameUTF8` | Run History Functions | - | - | 927 |  |
| `Everything3_IncRunCountFromFilenameW` | Run History Functions | used | EverythingPipeClient.cs | 928 |  |
| `Everything3_SetRunCountFromFilenameA` | Run History Functions | - | - | 926 |  |
| `Everything3_SetRunCountFromFilenameUTF8` | Run History Functions | - | - | 924 |  |
| `Everything3_SetRunCountFromFilenameW` | Run History Functions | - | - | 925 |  |
| `Everything3_DestroyResultList` | Search Functions | used | EverythingPipeClient.cs | 1022 |  |
| `Everything3_GetResults` | Search Functions | used | EverythingPipeClient.cs | 1018 |  |
| `Everything3_IsResultListChange` | Search Functions | - | - | 1020 |  |
| `Everything3_Search` | Search Functions | used | EverythingPipeClient.cs | 1017 | execute a search |
| `Everything3_Sort` | Search Functions | - | - | 1019 |  |
| `Everything3_WaitForResultListChange` | Search Functions | - | - | 1021 |  |
| `Everything3_AddSearchPropertyRequest` | Set Search Functions | used | EverythingPipeClient.cs | 982 |  |
| `Everything3_AddSearchPropertyRequestFormatted` | Set Search Functions | - | - | 983 |  |
| `Everything3_AddSearchPropertyRequestHighlighted` | Set Search Functions | used | EverythingPipeClient.cs | 984 |  |
| `Everything3_AddSearchSort` | Set Search Functions | used | EverythingPipeClient.cs | 980 |  |
| `Everything3_ClearSearchPropertyRequests` | Set Search Functions | - | - | 985 |  |
| `Everything3_ClearSearchSorts` | Set Search Functions | - | - | 981 |  |
| `Everything3_CreateSearchState` | Set Search Functions | used | EverythingPipeClient.cs | 962 | Setup the search state. |
| `Everything3_DestroySearchState` | Set Search Functions | used | EverythingPipeClient.cs | 963 |  |
| `Everything3_SetSearchFoldersFirst` | Set Search Functions | - | - | 973 |  |
| `Everything3_SetSearchHideResultOmissions` | Set Search Functions | used | EverythingPipeClient.cs | 975 |  |
| `Everything3_SetSearchIgnorePunctuation` | Set Search Functions | - | - | 970 |  |
| `Everything3_SetSearchMatchCase` | Set Search Functions | used | EverythingPipeClient.cs | 964 |  |
| `Everything3_SetSearchMatchDiacritics` | Set Search Functions | - | - | 965 |  |
| `Everything3_SetSearchMatchPath` | Set Search Functions | used | EverythingPipeClient.cs | 967 |  |
| `Everything3_SetSearchMatchPrefix` | Set Search Functions | - | - | 968 |  |
| `Everything3_SetSearchMatchSuffix` | Set Search Functions | - | - | 969 |  |
| `Everything3_SetSearchMatchWholeWords` | Set Search Functions | used | EverythingPipeClient.cs | 966 |  |
| `Everything3_SetSearchRegex` | Set Search Functions | used | EverythingPipeClient.cs | 972 |  |
| `Everything3_SetSearchRequestTotalSize` | Set Search Functions | - | - | 974 |  |
| `Everything3_SetSearchSortMix` | Set Search Functions | - | - | 976 |  |
| `Everything3_SetSearchTextA` | Set Search Functions | - | - | 979 |  |
| `Everything3_SetSearchTextUTF8` | Set Search Functions | - | - | 977 |  |
| `Everything3_SetSearchTextW` | Set Search Functions | used | EverythingPipeClient.cs | 978 |  |
| `Everything3_SetSearchViewportCount` | Set Search Functions | used | EverythingPipeClient.cs | 987 |  |
| `Everything3_SetSearchViewportOffset` | Set Search Functions | used | EverythingPipeClient.cs | 986 |  |
| `Everything3_SetSearchWhitespace` | Set Search Functions | - | - | 971 |  |
| `Everything3_FindClose` | System Replacement Functions | - | - | 942 |  |
| `Everything3_FindFirstFileA` | System Replacement Functions | - | - | 939 |  |
| `Everything3_FindFirstFileW` | System Replacement Functions | - | - | 938 |  |
| `Everything3_FindNextFileA` | System Replacement Functions | - | - | 941 |  |
| `Everything3_FindNextFileW` | System Replacement Functions | - | - | 940 |  |
| `Everything3_GetFileAttributesA` | System Replacement Functions | - | - | 937 |  |
| `Everything3_GetFileAttributesExA` | System Replacement Functions | - | - | 934 |  |
| `Everything3_GetFileAttributesExW` | System Replacement Functions | - | - | 933 |  |
| `Everything3_GetFileAttributesUTF8` | System Replacement Functions | - | - | 935 |  |
| `Everything3_GetFileAttributesW` | System Replacement Functions | - | - | 936 |  |

## Function detail: Everything 1.4 SDK

| Function | Group | Used | Files | Header line | Description from the header |
| --- | --- | --- | --- | --- | --- |
| `Everything_CleanUp` | (ungrouped) | - | - | 183 |  |
| `Everything_DeleteRunHistory` | (ungrouped) | - | - | 199 |  |
| `Everything_Exit` | (ungrouped) | - | - | 191 |  |
| `Everything_GetBuildNumber` | (ungrouped) | - | - | 190 |  |
| `Everything_GetLastError` | (ungrouped) | used | EverythingIpcClient.cs | 128 |  |
| `Everything_GetMajorVersion` | (ungrouped) | used | EverythingIpcClient.cs | 187 |  |
| `Everything_GetMatchCase` | (ungrouped) | - | - | 121 |  |
| `Everything_GetMatchPath` | (ungrouped) | - | - | 120 | read search state |
| `Everything_GetMatchWholeWord` | (ungrouped) | - | - | 122 |  |
| `Everything_GetMax` | (ungrouped) | - | - | 124 |  |
| `Everything_GetMinorVersion` | (ungrouped) | used | EverythingIpcClient.cs | 188 |  |
| `Everything_GetNumFileResults` | (ungrouped) | - | - | 145 | read result state |
| `Everything_GetNumFolderResults` | (ungrouped) | - | - | 146 |  |
| `Everything_GetNumResults` | (ungrouped) | used | EverythingIpcClient.cs | 147 |  |
| `Everything_GetOffset` | (ungrouped) | - | - | 125 |  |
| `Everything_GetRegex` | (ungrouped) | - | - | 123 |  |
| `Everything_GetReplyID` | (ungrouped) | - | - | 130 |  |
| `Everything_GetReplyWindow` | (ungrouped) | - | - | 129 |  |
| `Everything_GetRequestFlags` | (ungrouped) | - | - | 132 |  |
| `Everything_GetResultAttributes` | (ungrouped) | - | - | 168 |  |
| `Everything_GetResultDateAccessed` | (ungrouped) | - | - | 167 |  |
| `Everything_GetResultDateCreated` | (ungrouped) | - | - | 165 |  |
| `Everything_GetResultDateModified` | (ungrouped) | used | EverythingIpcClient.cs | 166 |  |
| `Everything_GetResultDateRecentlyChanged` | (ungrouped) | - | - | 173 |  |
| `Everything_GetResultDateRun` | (ungrouped) | - | - | 172 |  |
| `Everything_GetResultExtensionA` | (ungrouped) | - | - | 163 |  |
| `Everything_GetResultExtensionW` | (ungrouped) | - | - | 162 |  |
| `Everything_GetResultFileListFileNameA` | (ungrouped) | - | - | 170 |  |
| `Everything_GetResultFileListFileNameW` | (ungrouped) | - | - | 169 |  |
| `Everything_GetResultFileNameA` | (ungrouped) | - | - | 155 |  |
| `Everything_GetResultFileNameW` | (ungrouped) | - | - | 154 |  |
| `Everything_GetResultFullPathNameA` | (ungrouped) | - | - | 158 |  |
| `Everything_GetResultFullPathNameW` | (ungrouped) | used | EverythingIpcClient.cs | 159 |  |
| `Everything_GetResultHighlightedFileNameA` | (ungrouped) | - | - | 175 |  |
| `Everything_GetResultHighlightedFileNameW` | (ungrouped) | - | - | 174 |  |
| `Everything_GetResultHighlightedFullPathAndFileNameA` | (ungrouped) | - | - | 179 |  |
| `Everything_GetResultHighlightedFullPathAndFileNameW` | (ungrouped) | - | - | 178 |  |
| `Everything_GetResultHighlightedPathA` | (ungrouped) | - | - | 177 |  |
| `Everything_GetResultHighlightedPathW` | (ungrouped) | - | - | 176 |  |
| `Everything_GetResultListRequestFlags` | (ungrouped) | - | - | 161 |  |
| `Everything_GetResultListSort` | (ungrouped) | - | - | 160 |  |
| `Everything_GetResultPathA` | (ungrouped) | - | - | 157 |  |
| `Everything_GetResultPathW` | (ungrouped) | - | - | 156 |  |
| `Everything_GetResultRunCount` | (ungrouped) | - | - | 171 |  |
| `Everything_GetResultSize` | (ungrouped) | used | EverythingIpcClient.cs | 164 |  |
| `Everything_GetRevision` | (ungrouped) | used | EverythingIpcClient.cs | 189 |  |
| `Everything_GetRunCountFromFileNameA` | (ungrouped) | - | - | 203 |  |
| `Everything_GetRunCountFromFileNameW` | (ungrouped) | - | - | 202 |  |
| `Everything_GetSearchA` | (ungrouped) | - | - | 126 |  |
| `Everything_GetSearchW` | (ungrouped) | - | - | 127 |  |
| `Everything_GetSort` | (ungrouped) | - | - | 131 |  |
| `Everything_GetTargetMachine` | (ungrouped) | - | - | 919 |  |
| `Everything_GetTotFileResults` | (ungrouped) | - | - | 148 |  |
| `Everything_GetTotFolderResults` | (ungrouped) | - | - | 149 |  |
| `Everything_GetTotResults` | (ungrouped) | used | EverythingIpcClient.cs | 150 |  |
| `Everything_IncRunCountFromFileNameA` | (ungrouped) | - | - | 207 |  |
| `Everything_IncRunCountFromFileNameW` | (ungrouped) | - | - | 206 |  |
| `Everything_IsAdmin` | (ungrouped) | - | - | 193 |  |
| `Everything_IsAppData` | (ungrouped) | - | - | 194 |  |
| `Everything_IsDBLoaded` | (ungrouped) | - | - | 192 |  |
| `Everything_IsFileResult` | (ungrouped) | used | EverythingIpcClient.cs | 153 |  |
| `Everything_IsFolderResult` | (ungrouped) | - | - | 152 |  |
| `Everything_IsQueryReply` | (ungrouped) | used | EverythingIpcClient.cs | 139 | query reply |
| `Everything_IsVolumeResult` | (ungrouped) | - | - | 151 |  |
| `Everything_QueryA` | (ungrouped) | - | - | 135 | execute query |
| `Everything_QueryW` | (ungrouped) | used | EverythingIpcClient.cs | 136 |  |
| `Everything_RebuildDB` | (ungrouped) | - | - | 195 |  |
| `Everything_Reset` | (ungrouped) | - | - | 182 | reset state and free any allocated memory |
| `Everything_SaveDB` | (ungrouped) | - | - | 197 |  |
| `Everything_SaveRunHistory` | (ungrouped) | - | - | 198 |  |
| `Everything_SetInstanceName` | (ungrouped) | used | EverythingIpcClient.cs | 185 |  |
| `Everything_SetMatchCase` | (ungrouped) | used | EverythingIpcClient.cs | 109 |  |
| `Everything_SetMatchPath` | (ungrouped) | used | EverythingIpcClient.cs | 108 |  |
| `Everything_SetMatchWholeWord` | (ungrouped) | used | EverythingIpcClient.cs | 110 |  |
| `Everything_SetMax` | (ungrouped) | used | EverythingIpcClient.cs | 112 |  |
| `Everything_SetOffset` | (ungrouped) | used | EverythingIpcClient.cs | 113 |  |
| `Everything_SetRegex` | (ungrouped) | used | EverythingIpcClient.cs | 111 |  |
| `Everything_SetReplyID` | (ungrouped) | used | EverythingIpcClient.cs | 115 |  |
| `Everything_SetReplyWindow` | (ungrouped) | used | EverythingIpcClient.cs | 114 |  |
| `Everything_SetRequestFlags` | (ungrouped) | used | EverythingIpcClient.cs | 117 |  |
| `Everything_SetRunCountFromFileNameA` | (ungrouped) | - | - | 205 |  |
| `Everything_SetRunCountFromFileNameW` | (ungrouped) | - | - | 204 |  |
| `Everything_SetSearchA` | (ungrouped) | - | - | 107 |  |
| `Everything_SetSearchW` | (ungrouped) | used | EverythingIpcClient.cs | 106 | write search state |
| `Everything_SetSort` | (ungrouped) | used | EverythingIpcClient.cs | 116 |  |
| `Everything_SortResultsByPath` | (ungrouped) | - | - | 142 | write result state |
| `Everything_UpdateAllFolderIndexes` | (ungrouped) | - | - | 196 |  |

