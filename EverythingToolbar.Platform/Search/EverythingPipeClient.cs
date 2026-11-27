using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EverythingToolbar.Core.Data;
using NLog;
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;

namespace EverythingToolbar.Platform.Search
{
    public sealed class EverythingPipeClient : IEverythingClient
    {
        public int MaxSortCount => 3;
        public bool SupportsExtensionGrouping => true;

        private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

        private const int PathBufferLength = 4096;

        // Everything supports a primary plus two additional sorts; anything beyond is truncated.
        private const int MaxSecondarySorts = 2;

        private const string AlphaInstanceName = "1.5a";

        // How long a query waits for the gate before rechecking whether it has been superseded.
        private static readonly TimeSpan GateWaitSlice = TimeSpan.FromMilliseconds(50);

        private const uint PropertyIdName = 0;
        private const uint PropertyIdPath = 1;
        private const uint PropertyIdSize = 2;
        private const uint PropertyIdExtension = 3;
        private const uint PropertyIdTypeName = 4;
        private const uint PropertyIdDateModified = 5;
        private const uint PropertyIdDateCreated = 6;
        private const uint PropertyIdDateAccessed = 7;
        private const uint PropertyIdAttributes = 8;
        private const uint PropertyIdDateRecentlyChanged = 9;
        private const uint PropertyIdRunCount = 10;
        private const uint PropertyIdDateRun = 11;
        private const uint PropertyIdPathAndName = 240;

        // Property ids requested for every query and mapped to dedicated SearchResult
        // fields; anything else in the result list's property-request list is a dynamic
        // property column.
        private static readonly HashSet<uint> FixedPropertyRequestIds = new()
        {
            PropertyIdName,
            PropertyIdPath,
            PropertyIdSize,
            PropertyIdExtension,
            PropertyIdTypeName,
            PropertyIdDateModified,
            PropertyIdDateCreated,
            PropertyIdDateAccessed,
            PropertyIdAttributes,
            PropertyIdDateRecentlyChanged,
            PropertyIdRunCount,
            PropertyIdDateRun,
            PropertyIdPathAndName,
        };

        private readonly object _gate = new();
        private string _instanceName = string.Empty;
        private IntPtr _client;
        private IntPtr _resultList;

        private SearchQuery? _resultListQuery;
        private int _resultListOffset;

        public bool TryConnect()
        {
            // An established connection needs no lock. Taking _gate here would queue the caller
            // behind a running query, which holds it for the entire search.
            if (Volatile.Read(ref _client) != IntPtr.Zero)
                return true;

            lock (_gate)
            {
                return TryConnectLocked();
            }
        }

        private bool TryConnectLocked()
        {
            if (_client != IntPtr.Zero)
                return true;

            if (_instanceName.Length > 0)
            {
                _client = Everything3_ConnectW(_instanceName);
            }
            else
            {
                _client = Everything3_ConnectW(null);
                if (_client == IntPtr.Zero)
                    _client = Everything3_ConnectW(AlphaInstanceName);
            }

            return _client != IntPtr.Zero;
        }

        private void DisconnectLocked()
        {
            if (_resultList != IntPtr.Zero)
            {
                Everything3_DestroyResultList(_resultList);
                _resultList = IntPtr.Zero;
            }
            _resultListQuery = null;
            _resultListOffset = 0;

            if (_client != IntPtr.Zero)
            {
                Everything3_DestroyClient(_client);
                _client = IntPtr.Zero;
            }
        }

        public Task<int> QueryCountAsync(SearchQuery query, int pageSize, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled<int>(cancellationToken);

            return Task.Run(() => QueryCountSync(query, pageSize, cancellationToken), cancellationToken);
        }

        public int QueryCountSync(SearchQuery query, int pageSize, CancellationToken cancellationToken)
        {
            if (!TryEnterGate(cancellationToken))
                return 0;

            try
            {
                if (!ExecuteQueryLocked(query, pageSize, offset: 0))
                    return 0;

                return (int)Everything3_GetResultListCount(_resultList);
            }
            finally
            {
                Monitor.Exit(_gate);
            }
        }

        public Task<IList<SearchResult>> QueryRangeAsync(
            SearchQuery query,
            int startIndex,
            int pageSize,
            CancellationToken cancellationToken
        )
        {
            if (cancellationToken.IsCancellationRequested)
                return Task.FromCanceled<IList<SearchResult>>(cancellationToken);

            return Task.Run(() => QueryRangeSync(query, startIndex, pageSize, cancellationToken), cancellationToken);
        }

        public IList<SearchResult> QueryRangeSync(
            SearchQuery query,
            int startIndex,
            int pageSize,
            CancellationToken cancellationToken
        )
        {
            if (!TryEnterGate(cancellationToken))
                return Array.Empty<SearchResult>();

            try
            {
                if (query == _resultListQuery)
                {
                    if (startIndex == _resultListOffset)
                        return ReadResultsFromResultListLocked();

                    if (TryMoveViewportLocked(query, pageSize, (uint)startIndex))
                        return ReadResultsFromResultListLocked();
                }

                if (!ExecuteQueryLocked(query, pageSize, (uint)startIndex))
                    return new List<SearchResult>();

                return ReadResultsFromResultListLocked();
            }
            finally
            {
                Monitor.Exit(_gate);
            }
        }

        private bool TryEnterGate(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (!Monitor.TryEnter(_gate, GateWaitSlice))
                    continue;

                if (!cancellationToken.IsCancellationRequested)
                    return true;

                Monitor.Exit(_gate);
                break;
            }

            return false;
        }

        /// <summary>
        /// Drops the pipe client, any adopted result list, and the cached first-page state so the
        /// NEXT query reconnects from scratch. Used after system sleep/hibernate resume, where the
        /// named pipe may be dead or stale and cached results may predate the sleep. Idempotent and
        /// I/O free: it is exactly the <see cref="DisconnectLocked"/> reset under the existing gate.
        /// No reconnect delay is applied here — the client is fully synchronous on its query paths
        /// and must stay sleep-free per keystroke; the resume grace delay lives in the resume hook
        /// (EverythingToolbar.Services.ResumeRecoveryService), which reconnects and refreshes after
        /// Everything's own service has had time to wake up.
        /// </summary>
        public void InvalidateForResume()
        {
            lock (_gate)
            {
                DisconnectLocked();
            }
        }

        public bool TryReadCachedFirstPage(SearchQuery query, out IList<SearchResult> results)
        {
            if (!Monitor.TryEnter(_gate))
            {
                results = Array.Empty<SearchResult>();
                return false;
            }

            try
            {
                if (query != _resultListQuery || _resultListOffset != 0)
                {
                    results = Array.Empty<SearchResult>();
                    return false;
                }

                results = ReadResultsFromResultListLocked();
                return true;
            }
            finally
            {
                Monitor.Exit(_gate);
            }
        }

        private bool ExecuteQueryLocked(SearchQuery query, int pageSize, uint offset)
        {
            _resultListQuery = null;

            if (!TryConnectLocked())
                return false;

            var resultList = RunSearchLocked(query, pageSize, offset, reuseResultSet: false);

            if (resultList == IntPtr.Zero)
            {
                // The pipe may have broken since the last query (e.g. Everything restarted);
                // reconnect and retry once before giving up.
                Logger.Warn("Search failed with error 0x{error:X8}, reconnecting.", Everything3_GetLastError());
                DisconnectLocked();

                if (TryConnectLocked())
                    resultList = RunSearchLocked(query, pageSize, offset, reuseResultSet: false);

                if (resultList == IntPtr.Zero)
                {
                    Logger.Error("Search failed with error 0x{error:X8}.", Everything3_GetLastError());
                    DisconnectLocked();
                    return false;
                }
            }

            AdoptResultListLocked(resultList, query, (int)offset);
            return true;
        }

        private bool TryMoveViewportLocked(SearchQuery query, int pageSize, uint offset)
        {
            if (_client == IntPtr.Zero || query != _resultListQuery)
                return false;

            var resultList = RunSearchLocked(query, pageSize, offset, reuseResultSet: true);
            if (resultList == IntPtr.Zero)
            {
                // Everything no longer holds a result set for us; fall back to a full search.
                _resultListQuery = null;
                return false;
            }

            AdoptResultListLocked(resultList, query, (int)offset);
            return true;
        }

        private IntPtr RunSearchLocked(SearchQuery query, int pageSize, uint offset, bool reuseResultSet)
        {
            var searchState = Everything3_CreateSearchState();
            if (searchState == IntPtr.Zero)
            {
                Logger.Error("Failed to allocate the search state.");
                return IntPtr.Zero;
            }

            try
            {
                Everything3_SetSearchTextW(searchState, query.SearchText);
                Everything3_SetSearchMatchCase(searchState, query.MatchCase);
                Everything3_SetSearchMatchPath(searchState, query.MatchPath);
                Everything3_SetSearchMatchWholeWords(searchState, query is { MatchWholeWord: true, UseRegex: false });
                Everything3_SetSearchRegex(searchState, query.UseRegex);
                Everything3_SetSearchHideResultOmissions(searchState, query.HideResultOmissions);
                var sortPropertyId = query.SortPropertyIdOverride ?? ToPropertyId(query.SortBy);
                Everything3_AddSearchSort(searchState, sortPropertyId, !query.SortDescending);
                Everything3_SetSearchSortMix(searchState, query.SortMixFilesAndFolders);
                Everything3_SetSearchFoldersFirst(searchState, (uint)Math.Clamp(query.SortFoldersFirst, 0, 3));
                // Everything 1.5 supports up to three sorts (primary + secondary + tertiary);
                // the SDK3 API applies them in AddSearchSort call order. Truncate beyond two
                // secondary sorts rather than sending an unsupported deeper sort chain.
                if (query.SecondarySorts is { Count: > 0 } secondarySorts)
                {
                    var secondaryCount = Math.Min(secondarySorts.Count, MaxSecondarySorts);
                    for (var i = 0; i < secondaryCount; i++)
                    {
                        var (sortBy, descending) = secondarySorts[i];
                        Everything3_AddSearchSort(searchState, ToPropertyId(sortBy), !descending);
                    }
                }
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdPathAndName);
                Everything3_AddSearchPropertyRequestHighlighted(searchState, PropertyIdName);
                Everything3_AddSearchPropertyRequestHighlighted(searchState, PropertyIdPath);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdSize);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdDateModified);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdExtension);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdTypeName);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdDateCreated);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdAttributes);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdDateAccessed);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdDateRecentlyChanged);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdRunCount);
                Everything3_AddSearchPropertyRequest(searchState, PropertyIdDateRun);
                if (query.ExtraPropertyIds != null)
                {
                    foreach (var extraPropertyId in query.ExtraPropertyIds)
                        Everything3_AddSearchPropertyRequest(searchState, extraPropertyId);
                }
                Everything3_SetSearchViewportOffset(searchState, offset);
                Everything3_SetSearchViewportCount(searchState, (nuint)pageSize);

                return reuseResultSet
                    ? Everything3_GetResults(_client, searchState)
                    : Everything3_Search(_client, searchState);
            }
            finally
            {
                Everything3_DestroySearchState(searchState);
            }
        }

        private void AdoptResultListLocked(IntPtr resultList, SearchQuery query, int offset)
        {
            if (_resultList != IntPtr.Zero)
                Everything3_DestroyResultList(_resultList);

            _resultList = resultList;
            _resultListQuery = query;
            _resultListOffset = offset;
        }

        private unsafe IList<SearchResult> ReadResultsFromResultListLocked()
        {
            if (_resultList == IntPtr.Zero)
                return new List<SearchResult>();

            var count = (int)Everything3_GetResultListViewportCount(_resultList);
            var results = new List<SearchResult>(count);
            char* buffer = stackalloc char[PathBufferLength];

            for (nuint i = 0; (int)i < count; i++)
            {
                var highlightedFileName = ReadTextProperty(i, PropertyIdName, buffer);
                var highlightedPath = ReadTextProperty(i, PropertyIdPath, buffer);
                var isFile = !Everything3_IsFolderResult(_resultList, i);

                var pathLength = Everything3_GetResultFullPathNameW(_resultList, i, buffer, PathBufferLength);
                var fullPathAndFileName = new string(buffer, 0, (int)Math.Min(pathLength, PathBufferLength - 1));

                var fileSize = Everything3_GetResultSize(_resultList, i);
                var dateModified = Everything3_GetResultDateModified(_resultList, i);

                var extensionLength = Everything3_GetResultExtensionW(_resultList, i, buffer, PathBufferLength);
                var extension = TextFromNativeLength(extensionLength, PathBufferLength, () => new string(buffer));
                var typeNameLength = Everything3_GetResultTypeW(_resultList, i, buffer, PathBufferLength);
                var typeName = TextFromNativeLength(typeNameLength, PathBufferLength, () => new string(buffer));
                var dateCreated = DateCreatedFromNative(Everything3_GetResultDateCreated(_resultList, i));
                var attributes = AttributesFromNative(Everything3_GetResultAttributes(_resultList, i));
                var dateAccessed = DateCreatedFromNative(Everything3_GetResultDateAccessed(_resultList, i));
                var dateRecentlyChanged = DateCreatedFromNative(
                    Everything3_GetResultDateRecentlyChanged(_resultList, i)
                );
                var dateRun = DateCreatedFromNative(Everything3_GetResultDateRun(_resultList, i));
                var runCount = Everything3_GetResultRunCount(_resultList, i);
                var dynamicProperties = ReadDynamicPropertiesLocked(i, buffer);

                results.Add(
                    new SearchResult(
                        highlightedPath,
                        highlightedFileName,
                        fullPathAndFileName,
                        isFile,
                        fileSize == ulong.MaxValue ? -1 : (long)fileSize,
                        ToFileTime(dateModified),
                        extension,
                        typeName,
                        dateCreated,
                        attributes,
                        dateAccessed,
                        dateRecentlyChanged,
                        dateRun,
                        runCount == uint.MaxValue ? null : runCount,
                        DynamicProperties: dynamicProperties
                    )
                );
            }
            return results;
        }

        private unsafe string ReadTextProperty(nuint index, uint propertyId, char* buffer)
        {
            var length = Everything3_GetResultPropertyTextHighlightedW(
                _resultList,
                index,
                propertyId,
                buffer,
                PathBufferLength
            );
            return new string(buffer, 0, (int)Math.Min(length, PathBufferLength - 1));
        }

        // Dynamic property columns: the result list records every requested property id, so
        // the extras beyond the built-in columns are discovered from the list itself and
        // read as Everything-formatted display text. Long values truncate at the shared
        // path buffer length.
        private unsafe IReadOnlyDictionary<uint, string>? ReadDynamicPropertiesLocked(nuint index, char* buffer)
        {
            var requestCount = (int)Everything3_GetResultListPropertyRequestCount(_resultList);
            if (requestCount <= FixedPropertyRequestIds.Count)
                return null;

            Dictionary<uint, string>? properties = null;
            for (var requestIndex = 0; requestIndex < requestCount; requestIndex++)
            {
                var propertyId = Everything3_GetResultListPropertyRequestPropertyId(_resultList, (nuint)requestIndex);
                if (FixedPropertyRequestIds.Contains(propertyId))
                    continue;

                var length = Everything3_GetResultPropertyTextFormattedW(
                    _resultList,
                    index,
                    propertyId,
                    buffer,
                    PathBufferLength
                );
                var text = new string(buffer, 0, (int)Math.Min(length, PathBufferLength - 1));
                properties ??= new Dictionary<uint, string>();
                properties[propertyId] = text;
            }

            return properties;
        }

        private static FILETIME ToFileTime(ulong fileTime)
        {
            // The SDK returns EVERYTHING3_UINT64_MAX when the property is unavailable.
            if (fileTime == ulong.MaxValue)
                fileTime = 0;

            return new FILETIME
            {
                dwLowDateTime = (int)(fileTime & 0xFFFFFFFF),
                dwHighDateTime = (int)(fileTime >> 32),
            };
        }

        /// <summary>
        /// Maps a native string property read (e.g. extension or type name, EVERYTHING3_PSTRING)
        /// to a nullable string. An empty/error length (including EVERYTHING3_ERROR_PROPERTY_NOT_FOUND)
        /// yields null; otherwise the buffer contents are truncated to the reported length.
        /// </summary>
        public static string? TextFromNativeLength(ulong length, ulong bufferLength, Func<string> readBuffer)
        {
            if (length == 0 || bufferLength == 0)
                return null;

            var value = readBuffer();
            var charCount = (int)Math.Min(length, bufferLength - 1);
            if (charCount <= 0)
                return null;

            return value.Length <= charCount ? value : value[..charCount];
        }

        /// <summary>
        /// Maps a native UINT64 FILETIME property value (e.g. EVERYTHING3_PROPERTY_ID_DATE_CREATED)
        /// to a nullable DateTime. EVERYTHING3_UINT64_MAX (property unavailable or
        /// EVERYTHING3_ERROR_PROPERTY_NOT_FOUND) yields null.
        /// </summary>
        public static DateTime? DateCreatedFromNative(ulong fileTime)
        {
            if (fileTime == ulong.MaxValue || fileTime == 0)
                return null;

            try
            {
                return DateTime.FromFileTime(checked((long)fileTime));
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
            catch (OverflowException)
            {
                return null;
            }
        }

        /// <summary>
        /// Maps a native DWORD property value (e.g. EVERYTHING3_PROPERTY_ID_ATTRIBUTES) to a
        /// nullable uint. EVERYTHING3_DWORD_MAX (property unavailable or
        /// EVERYTHING3_ERROR_PROPERTY_NOT_FOUND) yields null.
        /// </summary>
        public static uint? AttributesFromNative(uint attributes)
        {
            return attributes == uint.MaxValue ? null : attributes;
        }

        private static uint ToPropertyId(SortBy sortBy) =>
            sortBy switch
            {
                SortBy.Name => 0,
                SortBy.Path => 1,
                SortBy.Size => 2,
                SortBy.Extension => 3,
                SortBy.TypeName => 4,
                SortBy.DateModified => 5,
                SortBy.DateCreated => 6,
                SortBy.DateAccessed => 7,
                SortBy.Attributes => 8,
                SortBy.DateRecentlyChanged => 9,
                SortBy.RunCount => 10,
                SortBy.DateRun => 11,
                SortBy.FileListFilename => 12,
                _ => 0,
            };

        public Version GetEverythingVersion()
        {
            lock (_gate)
            {
                if (!TryConnectLocked())
                    return new Version(0, 0, 0);

                return new Version(
                    (int)Everything3_GetMajorVersion(_client),
                    (int)Everything3_GetMinorVersion(_client),
                    (int)Everything3_GetRevision(_client)
                );
            }
        }

        public void SetInstanceName(string name)
        {
            lock (_gate)
            {
                if (name == _instanceName)
                    return;

                if (name != string.Empty)
                    Logger.Info("Setting Everything instance name: " + name);

                // The instance determines the pipe name, so the connection is rebuilt lazily.
                _instanceName = name;
                DisconnectLocked();
            }
        }

        public void IncrementRunCount(string path)
        {
            lock (_gate)
            {
                if (TryConnectLocked())
                    Everything3_IncRunCountFromFilenameW(_client, path);
            }
        }

        public bool GetIsFastSort(SortBy sortBy, bool descending)
        {
            lock (_gate)
            {
                return TryConnectLocked() && Everything3_IsPropertyFastSort(_client, ToPropertyId(sortBy));
            }
        }

        public bool SupportsPropertyDiscovery => true;
        public bool SupportsSortOrderOptions => true;
        public bool SupportsPropertySort => true;

        public bool TryFindProperty(string canonicalName, out EverythingPropertyInfo property)
        {
            lock (_gate)
            {
                property = default;
                if (!TryConnectLocked())
                    return false;

                var propertyId = Everything3_FindPropertyW(_client, canonicalName);
                if (propertyId == 0)
                    return false;

                property = ReadPropertyInfoLocked(propertyId, canonicalName);
                return true;
            }
        }

        public bool TryGetPropertyInfo(uint propertyId, out EverythingPropertyInfo property)
        {
            lock (_gate)
            {
                property = default;
                if (!TryConnectLocked())
                    return false;

                var canonicalName = ReadPropertyCanonicalNameLocked(propertyId);
                if (string.IsNullOrEmpty(canonicalName))
                    return false;

                property = ReadPropertyInfoLocked(propertyId, canonicalName);
                return true;
            }
        }

        private EverythingPropertyInfo ReadPropertyInfoLocked(uint propertyId, string canonicalName)
        {
            return new EverythingPropertyInfo(
                propertyId,
                canonicalName,
                ReadPropertyDisplayNameLocked(propertyId) ?? canonicalName,
                Everything3_GetPropertyType(_client, propertyId),
                Everything3_IsPropertyIndexed(_client, propertyId),
                Everything3_GetPropertyDefaultWidth(_client, propertyId)
            );
        }

        private unsafe string? ReadPropertyDisplayNameLocked(uint propertyId)
        {
            const int PropertyNameBufferLength = 512;
            char* buffer = stackalloc char[PropertyNameBufferLength];
            var length = Everything3_GetPropertyNameW(_client, propertyId, buffer, PropertyNameBufferLength);
            if (length == 0)
                return null;
            return new string(buffer, 0, (int)Math.Min(length, PropertyNameBufferLength - 1));
        }

        private unsafe string? ReadPropertyCanonicalNameLocked(uint propertyId)
        {
            const int PropertyNameBufferLength = 512;
            char* buffer = stackalloc char[PropertyNameBufferLength];
            var length = Everything3_GetPropertyCanonicalNameW(_client, propertyId, buffer, PropertyNameBufferLength);
            if (length == 0)
                return null;
            return new string(buffer, 0, (int)Math.Min(length, PropertyNameBufferLength - 1));
        }

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr Everything3_ConnectW(string? lpInstanceName);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_DestroyClient(IntPtr client);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetLastError();

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetMajorVersion(IntPtr client);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetMinorVersion(IntPtr client);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetRevision(IntPtr client);

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern uint Everything3_IncRunCountFromFilenameW(IntPtr client, string lpFilename);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_IsPropertyFastSort(IntPtr client, uint propertyId);

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern uint Everything3_FindPropertyW(IntPtr client, string canonicalName);

        [DllImport("Everything3.dll")]
        private static extern unsafe nuint Everything3_GetPropertyNameW(
            IntPtr client,
            uint propertyId,
            char* lpString,
            nuint maxCountInWchars
        );

        [DllImport("Everything3.dll")]
        private static extern unsafe nuint Everything3_GetPropertyCanonicalNameW(
            IntPtr client,
            uint propertyId,
            char* lpString,
            nuint maxCountInWchars
        );

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetPropertyType(IntPtr client, uint propertyId);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_IsPropertyIndexed(IntPtr client, uint propertyId);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetPropertyDefaultWidth(IntPtr client, uint propertyId);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchSortMix(IntPtr searchState, bool sortMix);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchFoldersFirst(IntPtr searchState, uint foldersFirstType);

        [DllImport("Everything3.dll")]
        private static extern nuint Everything3_GetResultListPropertyRequestCount(IntPtr resultList);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetResultListPropertyRequestPropertyId(
            IntPtr resultList,
            nuint propertyIndex
        );

        [DllImport("Everything3.dll")]
        private static extern unsafe nuint Everything3_GetResultPropertyTextFormattedW(
            IntPtr resultList,
            nuint resultIndex,
            uint propertyId,
            char* lpString,
            nuint maxCountInWchars
        );

        [DllImport("Everything3.dll")]
        private static extern IntPtr Everything3_CreateSearchState();

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_DestroySearchState(IntPtr searchState);

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern bool Everything3_SetSearchTextW(IntPtr searchState, string lpSearchText);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchMatchCase(IntPtr searchState, bool matchCase);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchMatchPath(IntPtr searchState, bool matchPath);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchMatchWholeWords(IntPtr searchState, bool matchWholeWords);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchRegex(IntPtr searchState, bool matchRegex);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchHideResultOmissions(
            IntPtr searchState,
            bool hideResultOmissions
        );

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_AddSearchSort(IntPtr searchState, uint propertyId, bool ascending);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_AddSearchPropertyRequest(IntPtr searchState, uint propertyId);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_AddSearchPropertyRequestHighlighted(IntPtr searchState, uint propertyId);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchViewportOffset(IntPtr searchState, nuint offset);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_SetSearchViewportCount(IntPtr searchState, nuint count);

        [DllImport("Everything3.dll")]
        private static extern IntPtr Everything3_Search(IntPtr client, IntPtr searchState);

        [DllImport("Everything3.dll")]
        private static extern IntPtr Everything3_GetResults(IntPtr client, IntPtr searchState);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_DestroyResultList(IntPtr resultList);

        [DllImport("Everything3.dll")]
        private static extern nuint Everything3_GetResultListCount(IntPtr resultList);

        [DllImport("Everything3.dll")]
        private static extern nuint Everything3_GetResultListViewportCount(IntPtr resultList);

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern unsafe nuint Everything3_GetResultFullPathNameW(
            IntPtr resultList,
            nuint resultIndex,
            char* lpString,
            nuint maxCount
        );

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern unsafe nuint Everything3_GetResultPropertyTextHighlightedW(
            IntPtr resultList,
            nuint resultIndex,
            uint propertyId,
            char* lpString,
            nuint maxCount
        );

        [DllImport("Everything3.dll")]
        private static extern ulong Everything3_GetResultSize(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll")]
        private static extern ulong Everything3_GetResultDateModified(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern unsafe nuint Everything3_GetResultExtensionW(
            IntPtr resultList,
            nuint resultIndex,
            char* lpString,
            nuint maxCount
        );

        [DllImport("Everything3.dll", CharSet = CharSet.Unicode)]
        private static extern unsafe nuint Everything3_GetResultTypeW(
            IntPtr resultList,
            nuint resultIndex,
            char* lpString,
            nuint maxCount
        );

        [DllImport("Everything3.dll")]
        private static extern ulong Everything3_GetResultDateCreated(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetResultAttributes(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll")]
        private static extern ulong Everything3_GetResultDateAccessed(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll")]
        private static extern ulong Everything3_GetResultDateRecentlyChanged(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll")]
        private static extern ulong Everything3_GetResultDateRun(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll")]
        private static extern uint Everything3_GetResultRunCount(IntPtr resultList, nuint resultIndex);

        [DllImport("Everything3.dll")]
        private static extern bool Everything3_IsFolderResult(IntPtr resultList, nuint resultIndex);
    }
}
