using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DataVizTool.Models
{
    public sealed class DataPoint
    {
        public DataPoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; }
        public double Y { get; }
    }

    public sealed class DataSeries
    {
        public DataSeries(string name, IEnumerable<DataPoint> points)
        {
            Name = name;
            Points = new ObservableCollection<DataPoint>(points);
        }

        public string Name { get; }
        public ObservableCollection<DataPoint> Points { get; }
    }
}
