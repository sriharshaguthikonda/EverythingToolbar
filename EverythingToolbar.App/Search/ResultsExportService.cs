using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EverythingToolbar.Core.Data;
using EverythingToolbar.Core.Search;

namespace EverythingToolbar.App.Search
{
    /// <summary>
    /// Streams the full result set of a query into a destination stream, paginating through the
    /// Everything client exactly like EverythingItemsProvider does (count, then 1000-item ranges).
    /// The resolved IEverythingClient (TypoFallbackClient) is intentional: exported results must
    /// match what the user sees, including typo-fallback behaviour. No UI dependencies.
    /// </summary>
    public sealed class ResultsExportService
    {
        public const int PageSize = 1000;

        private readonly IEverythingClient _everythingClient;

        public ResultsExportService(IEverythingClient everythingClient)
        {
            _everythingClient = everythingClient;
        }

        /// <summary>
        /// Exports the results of <paramref name="query"/> and returns the number of rows written.
        /// Progress (rows exported so far) is reported after each page. A superseded/canceled query
        /// returns 0 pages rather than throwing; that stops the loop cleanly and the rows written
        /// so far are kept and reported. The destination stream is flushed but not closed.
        /// </summary>
        public async Task<int> ExportAsync(
            SearchQuery query,
            Stream destination,
            ExportFormat format,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default
        )
        {
            return await ExportAsync(query, destination, format, null, progress, cancellationToken);
        }

        /// <summary>
        /// Same as the overload above, with an explicit CSV column set (used by the Export
        /// dialog). Ignored for TXT/EFU whose layouts are fixed; null selects the default CSV
        /// columns. The CSV header line is written from the chosen columns.
        /// </summary>
        public async Task<int> ExportAsync(
            SearchQuery query,
            Stream destination,
            ExportFormat format,
            IReadOnlyList<ExportColumn>? csvColumns,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default
        )
        {
            // UTF-8 with BOM for CSV/EFU/TSV/JSON keeps Excel happy; TXT and M3U are BOM-less
            // UTF-8 (documented choice). The stream stays open (leaveOpen: true); the writer is
            // flushed + disposed.
            var encoding = format is ExportFormat.Txt or ExportFormat.M3u
                ? new UTF8Encoding(false)
                : new UTF8Encoding(true);
            using var writer = new StreamWriter(destination, encoding, bufferSize: 65536, leaveOpen: true);

            var totalCount = await _everythingClient.QueryCountAsync(query, PageSize, cancellationToken);
            if (cancellationToken.IsCancellationRequested || totalCount <= 0)
                return 0;

            if (format == ExportFormat.Efu)
                writer.WriteLine(ResultExporter.EfuHeader);
            else if (format == ExportFormat.Csv)
                writer.WriteLine(ResultExporter.CsvHeaderFor(csvColumns ?? ResultExporter.DefaultCsvColumns));
            else if (format == ExportFormat.Tsv)
                writer.WriteLine(ResultExporter.TsvHeaderFor(csvColumns ?? ResultExporter.DefaultCsvColumns));
            else if (format == ExportFormat.Json)
                writer.WriteLine(ResultExporter.JsonOpen);

            var exported = 0;
            for (var startIndex = 0; startIndex < totalCount; startIndex += PageSize)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                var page = await _everythingClient.QueryRangeAsync(query, startIndex, PageSize, cancellationToken);
                if (cancellationToken.IsCancellationRequested)
                    break;

                if (page is null || page.Count == 0)
                    break;

                foreach (var result in page)
                {
                    WriteRow(writer, result, format, csvColumns, exported > 0);
                    exported++;
                }

                progress?.Report(exported);
            }

            if (format == ExportFormat.Json && exported > 0)
                writer.WriteLine(ResultExporter.JsonClose);

            return exported;
        }

        private static void WriteRow(
            TextWriter writer,
            SearchResult result,
            ExportFormat format,
            IReadOnlyList<ExportColumn>? csvColumns,
            bool needsComma
        )
        {
            switch (format)
            {
                case ExportFormat.Csv:
                    ResultExporter.WriteCsvRow(writer, result, csvColumns ?? ResultExporter.DefaultCsvColumns);
                    break;
                case ExportFormat.Txt:
                    ResultExporter.WriteTxtRow(writer, result);
                    break;
                case ExportFormat.Efu:
                    ResultExporter.WriteEfuRow(writer, result);
                    break;
                case ExportFormat.Tsv:
                    ResultExporter.WriteTsvRow(writer, result, csvColumns ?? ResultExporter.DefaultCsvColumns);
                    break;
                case ExportFormat.M3u:
                    ResultExporter.WriteM3uRow(writer, result);
                    break;
                case ExportFormat.Json:
                    ResultExporter.WriteJsonRow(writer, result, needsComma);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(format), format, null);
            }
        }
    }
}
