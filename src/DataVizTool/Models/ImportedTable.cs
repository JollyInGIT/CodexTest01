using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace DataVizTool.Models
{
    public sealed class ImportedTable
    {
        public ImportedTable(string name, IEnumerable<string> columns, IEnumerable<DataSeries> numericSeries)
        {
            Name = name;
            Columns = new ReadOnlyCollection<string>(columns.ToList());
            NumericSeries = new ReadOnlyCollection<DataSeries>(numericSeries.ToList());
        }

        public string Name { get; }
        public IReadOnlyList<string> Columns { get; }
        public IReadOnlyList<DataSeries> NumericSeries { get; }
    }
}
