using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DataVizTool.Models;
using DataVizTool.Services;
using Microsoft.Win32;

namespace DataVizTool.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private readonly DelimitedFileImporter _importer = new DelimitedFileImporter();
        private readonly SeriesProcessor _processor = new SeriesProcessor();
        private ColumnSelectionViewModel _selectedColumn;
        private string _status = "Ready. Import CSV, TSV, TXT, LOG, or DAT delimited data to begin.";
        private double _parameter = 1.0;

        public MainViewModel()
        {
            Columns = new ObservableCollection<ColumnSelectionViewModel>();
            VisibleSeries = new ObservableCollection<DataSeries>();
            Columns.CollectionChanged += ColumnsCollectionChanged;
            ImportCommand = new RelayCommand(ImportFile);
            OffsetCommand = new RelayCommand(() => AddProcessedSeries(_processor.Offset(SelectedSeries, Parameter)), HasSelection);
            ScaleCommand = new RelayCommand(() => AddProcessedSeries(_processor.Scale(SelectedSeries, Parameter)), HasSelection);
            DifferentiateCommand = new RelayCommand(() => AddProcessedSeries(_processor.Differentiate(SelectedSeries)), HasSelection);
            IntegrateCommand = new RelayCommand(() => AddProcessedSeries(_processor.Integrate(SelectedSeries)), HasSelection);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<ColumnSelectionViewModel> Columns { get; }
        public ObservableCollection<DataSeries> VisibleSeries { get; }
        public ICommand ImportCommand { get; }
        public ICommand OffsetCommand { get; }
        public ICommand ScaleCommand { get; }
        public ICommand DifferentiateCommand { get; }
        public ICommand IntegrateCommand { get; }

        public ColumnSelectionViewModel SelectedColumn
        {
            get => _selectedColumn;
            set
            {
                if (_selectedColumn == value)
                {
                    return;
                }

                _selectedColumn = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedSeries));
                RaiseCommandStates();
            }
        }

        public DataSeries SelectedSeries => SelectedColumn?.Series;

        public string Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
            }
        }

        public double Parameter
        {
            get => _parameter;
            set
            {
                _parameter = value;
                OnPropertyChanged();
            }
        }

        private void ImportFile()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Delimited data (*.csv;*.tsv;*.txt;*.log;*.dat)|*.csv;*.tsv;*.txt;*.log;*.dat|All files (*.*)|*.*",
                Title = "Import ordered data"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                var table = _importer.Import(dialog.FileName);
                Columns.Clear();

                foreach (var series in table.NumericSeries)
                {
                    var selectedByDefault = !series.Name.Equals("Id", StringComparison.OrdinalIgnoreCase)
                        && !series.Name.Equals("GroupNum", StringComparison.OrdinalIgnoreCase);
                    Columns.Add(new ColumnSelectionViewModel(series, selectedByDefault));
                }

                SelectedColumn = Columns.FirstOrDefault(column => column.IsVisible) ?? Columns.FirstOrDefault();
                RefreshVisibleSeries();
                Status = $"Imported '{table.Name}' with {table.Columns.Count} columns and {table.NumericSeries.Count} numeric series.";
            }
            catch (Exception exception)
            {
                Status = exception.Message;
            }
        }

        private void AddProcessedSeries(DataSeries series)
        {
            var column = new ColumnSelectionViewModel(series, true);
            Columns.Add(column);
            SelectedColumn = column;
            RefreshVisibleSeries();
            Status = $"Created {series.Points.Count} points in '{series.Name}'.";
        }

        private void ColumnsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (ColumnSelectionViewModel column in e.NewItems)
                {
                    column.PropertyChanged += ColumnPropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (ColumnSelectionViewModel column in e.OldItems)
                {
                    column.PropertyChanged -= ColumnPropertyChanged;
                }
            }
        }

        private void ColumnPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ColumnSelectionViewModel.IsVisible))
            {
                RefreshVisibleSeries();
            }
        }

        private void RefreshVisibleSeries()
        {
            VisibleSeries.Clear();
            foreach (var series in Columns.Where(column => column.IsVisible).Select(column => column.Series))
            {
                VisibleSeries.Add(series);
            }

            OnPropertyChanged(nameof(VisibleSeries));
        }

        private bool HasSelection()
        {
            return SelectedSeries != null;
        }

        private void RaiseCommandStates()
        {
            (OffsetCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (ScaleCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DifferentiateCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (IntegrateCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
