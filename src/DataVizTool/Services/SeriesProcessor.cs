using System;
using System.Collections.Generic;
using System.Linq;
using DataVizTool.Models;

namespace DataVizTool.Services
{
    public sealed class SeriesProcessor
    {
        public DataSeries Offset(DataSeries source, double offset)
        {
            return Transform(source, "+ " + offset, point => new DataPoint(point.X, point.Y + offset));
        }

        public DataSeries Scale(DataSeries source, double factor)
        {
            return Transform(source, "× " + factor, point => new DataPoint(point.X, point.Y * factor));
        }

        public DataSeries Differentiate(DataSeries source)
        {
            var points = source.Points.ToList();
            var processed = new List<DataPoint>();

            for (var index = 1; index < points.Count; index++)
            {
                var dx = points[index].X - points[index - 1].X;
                if (Math.Abs(dx) < double.Epsilon)
                {
                    continue;
                }

                processed.Add(new DataPoint(points[index].X, (points[index].Y - points[index - 1].Y) / dx));
            }

            return new DataSeries(source.Name + " derivative", processed);
        }

        public DataSeries Integrate(DataSeries source)
        {
            var points = source.Points.ToList();
            var processed = new List<DataPoint>();
            var area = 0.0;

            if (points.Count > 0)
            {
                processed.Add(new DataPoint(points[0].X, area));
            }

            for (var index = 1; index < points.Count; index++)
            {
                var dx = points[index].X - points[index - 1].X;
                area += (points[index - 1].Y + points[index].Y) * dx / 2.0;
                processed.Add(new DataPoint(points[index].X, area));
            }

            return new DataSeries(source.Name + " integral", processed);
        }

        private static DataSeries Transform(DataSeries source, string operationName, Func<DataPoint, DataPoint> transform)
        {
            return new DataSeries(source.Name + " " + operationName, source.Points.Select(transform));
        }
    }
}
