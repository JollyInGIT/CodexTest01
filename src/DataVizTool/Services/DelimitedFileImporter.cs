using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DataVizTool.Models;

namespace DataVizTool.Services
{
    public sealed class DelimitedFileImporter
    {
        private static readonly char[] CandidateDelimiters = { ',', '\t', ';', '|' };
        private static readonly string[] DateTimeColumnNames = { "datetime", "date", "time", "timestamp" };

        public ImportedTable Import(string path)
        {
            var lines = File.ReadLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToList();

            if (lines.Count == 0)
            {
                throw new InvalidOperationException("The selected file does not contain any data rows.");
            }

            var delimiter = DetectDelimiter(lines[0]);
            var headers = SplitLine(lines[0], delimiter);
            var dataStartIndex = LooksLikeHeader(headers) ? 1 : 0;

            if (dataStartIndex == 0)
            {
                headers = Enumerable.Range(1, headers.Length).Select(index => "Column" + index).ToArray();
            }

            var rows = lines.Skip(dataStartIndex)
                .Select(line => SplitLine(line, delimiter))
                .Where(cells => cells.Length > 0)
                .ToList();

            if (rows.Count == 0)
            {
                throw new InvalidOperationException("The selected file contains headers but no data rows.");
            }

            var xValues = BuildXValues(headers, rows);
            var series = BuildNumericSeries(headers, rows, xValues).ToList();

            if (series.Count == 0)
            {
                throw new InvalidOperationException("No numeric columns could be imported from the selected file.");
            }

            return new ImportedTable(Path.GetFileNameWithoutExtension(path), headers, series);
        }

        private static char DetectDelimiter(string line)
        {
            return CandidateDelimiters
                .OrderByDescending(delimiter => line.Count(character => character == delimiter))
                .First();
        }

        private static string[] SplitLine(string line, char delimiter)
        {
            return line.Split(delimiter).Select(cell => cell.Trim().Trim('"')).ToArray();
        }

        private static bool LooksLikeHeader(IEnumerable<string> cells)
        {
            return cells.Any(cell => !TryParseDouble(cell, out _) && !TryParseDateTime(cell, out _));
        }

        private static IReadOnlyList<double> BuildXValues(IReadOnlyList<string> headers, IReadOnlyList<string[]> rows)
        {
            var dateTimeIndex = Enumerable.Range(0, headers.Count)
                .Cast<int?>()
                .FirstOrDefault(index => DateTimeColumnNames.Any(name => headers[index.Value].IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0));

            if (dateTimeIndex.HasValue)
            {
                var timestamps = rows
                    .Select(row => dateTimeIndex.Value < row.Length && TryParseDateTime(row[dateTimeIndex.Value], out var dateTime) ? (DateTime?)dateTime : null)
                    .ToList();

                if (timestamps.Any(timestamp => timestamp.HasValue))
                {
                    var origin = timestamps.First(timestamp => timestamp.HasValue).Value;
                    return timestamps
                        .Select((timestamp, index) => timestamp.HasValue ? (timestamp.Value - origin).TotalSeconds : index)
                        .ToList();
                }
            }

            return Enumerable.Range(0, rows.Count).Select(index => (double)index).ToList();
        }

        private static IEnumerable<DataSeries> BuildNumericSeries(IReadOnlyList<string> headers, IReadOnlyList<string[]> rows, IReadOnlyList<double> xValues)
        {
            for (var columnIndex = 0; columnIndex < headers.Count; columnIndex++)
            {
                var points = new List<DataPoint>();

                for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
                {
                    var row = rows[rowIndex];
                    if (columnIndex < row.Length && TryParseDouble(row[columnIndex], out var value))
                    {
                        points.Add(new DataPoint(xValues[rowIndex], value));
                    }
                }

                if (points.Count > 0)
                {
                    yield return new DataSeries(headers[columnIndex], points);
                }
            }
        }

        private static bool TryParseDouble(string text, out double value)
        {
            return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                || double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out value);
        }

        private static bool TryParseDateTime(string text, out DateTime value)
        {
            return DateTime.TryParse(text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out value)
                || DateTime.TryParse(text.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out value);
        }
    }
}
