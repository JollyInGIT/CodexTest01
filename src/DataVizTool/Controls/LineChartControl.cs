using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using DataVizTool.Models;

namespace DataVizTool.Controls
{
    public sealed class LineChartControl : FrameworkElement
    {
        public static readonly DependencyProperty SeriesProperty = DependencyProperty.Register(
            nameof(Series),
            typeof(IEnumerable<DataSeries>),
            typeof(LineChartControl),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        private static readonly Brush[] Palette =
        {
            Brushes.DodgerBlue,
            Brushes.OrangeRed,
            Brushes.ForestGreen,
            Brushes.MediumPurple,
            Brushes.Goldenrod,
            Brushes.DeepPink
        };

        private double _zoom = 1.0;
        private double _panRatio;
        private Point? _dragStart;
        private double _dragStartPan;

        public LineChartControl()
        {
            Focusable = true;
            ClipToBounds = true;
        }

        public IEnumerable<DataSeries> Series
        {
            get => (IEnumerable<DataSeries>)GetValue(SeriesProperty);
            set => SetValue(SeriesProperty, value);
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            base.OnMouseWheel(e);
            _zoom = Math.Max(1.0, Math.Min(50.0, _zoom * (e.Delta > 0 ? 1.2 : 1.0 / 1.2)));
            _panRatio = Math.Max(0, Math.Min(GetMaxPan(), _panRatio));
            InvalidateVisual();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            Focus();
            CaptureMouse();
            _dragStart = e.GetPosition(this);
            _dragStartPan = _panRatio;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragStart == null || !IsMouseCaptured)
            {
                return;
            }

            var delta = e.GetPosition(this).X - _dragStart.Value.X;
            var plotWidth = Math.Max(1.0, ActualWidth - 70.0);
            _panRatio = Math.Max(0, Math.Min(GetMaxPan(), _dragStartPan - delta / plotWidth / _zoom));
            InvalidateVisual();
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            _dragStart = null;
            ReleaseMouseCapture();
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            drawingContext.DrawRectangle(Brushes.White, null, new Rect(0, 0, ActualWidth, ActualHeight));

            var allSeries = Series?.Where(series => series.Points.Count > 0).ToList() ?? new List<DataSeries>();
            if (allSeries.Count == 0)
            {
                DrawCenteredText(drawingContext, "Import data and select columns to show a zoomable chart.");
                return;
            }

            var plot = new Rect(55, 20, Math.Max(1, ActualWidth - 75), Math.Max(1, ActualHeight - 55));
            var bounds = GetBounds(allSeries);
            var xSpan = Math.Max(bounds.maxX - bounds.minX, 1.0);
            var visibleSpan = xSpan / _zoom;
            var minX = bounds.minX + _panRatio * xSpan;
            var maxX = minX + visibleSpan;
            var visiblePoints = allSeries.SelectMany(series => series.Points.Where(point => point.X >= minX && point.X <= maxX)).ToList();

            if (visiblePoints.Count > 0)
            {
                bounds.minY = visiblePoints.Min(point => point.Y);
                bounds.maxY = visiblePoints.Max(point => point.Y);
            }

            DrawAxes(drawingContext, plot, minX, maxX, bounds.minY, bounds.maxY);

            for (var index = 0; index < allSeries.Count; index++)
            {
                DrawSeries(drawingContext, plot, allSeries[index], Palette[index % Palette.Length], minX, maxX, bounds.minY, bounds.maxY);
            }
        }

        private static void DrawSeries(DrawingContext drawingContext, Rect plot, DataSeries series, Brush brush, double minX, double maxX, double minY, double maxY)
        {
            var points = series.Points.Where(point => point.X >= minX && point.X <= maxX).ToList();
            if (points.Count < 2)
            {
                return;
            }

            var geometry = new StreamGeometry();
            using (var context = geometry.Open())
            {
                context.BeginFigure(Project(points[0], plot, minX, maxX, minY, maxY), false, false);
                context.PolyLineTo(points.Skip(1).Select(point => Project(point, plot, minX, maxX, minY, maxY)).ToList(), true, false);
            }

            drawingContext.DrawGeometry(null, new Pen(brush, 1.5), geometry);
        }

        private static Point Project(DataPoint point, Rect plot, double minX, double maxX, double minY, double maxY)
        {
            var xSpan = Math.Max(maxX - minX, 1.0);
            var ySpan = Math.Max(maxY - minY, 1.0);
            var x = plot.Left + (point.X - minX) / xSpan * plot.Width;
            var y = plot.Bottom - (point.Y - minY) / ySpan * plot.Height;
            return new Point(x, y);
        }

        private static (double minX, double maxX, double minY, double maxY) GetBounds(IEnumerable<DataSeries> series)
        {
            var points = series.SelectMany(item => item.Points).ToList();
            return (points.Min(point => point.X), points.Max(point => point.X), points.Min(point => point.Y), points.Max(point => point.Y));
        }

        private static void DrawAxes(DrawingContext drawingContext, Rect plot, double minX, double maxX, double minY, double maxY)
        {
            var axisPen = new Pen(Brushes.Gray, 1);
            drawingContext.DrawRectangle(null, axisPen, plot);
            DrawText(drawingContext, $"X {minX:0.###} - {maxX:0.###}", plot.Left, plot.Bottom + 5);
            DrawText(drawingContext, $"Y {minY:0.###} - {maxY:0.###}", 5, plot.Top);
            DrawText(drawingContext, "Mouse wheel: zoom, drag: pan", plot.Right - 210, plot.Bottom + 5);
        }

        private static void DrawCenteredText(DrawingContext drawingContext, string text)
        {
            var formattedText = CreateText(text);
            drawingContext.DrawText(formattedText, new Point(20, 20));
        }

        private static void DrawText(DrawingContext drawingContext, string text, double x, double y)
        {
            drawingContext.DrawText(CreateText(text), new Point(x, y));
        }

        private static FormattedText CreateText(string text)
        {
            return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 12, Brushes.DimGray, 1.25);
        }

        private double GetMaxPan()
        {
            return Math.Max(0.0, 1.0 - 1.0 / _zoom);
        }
    }
}
