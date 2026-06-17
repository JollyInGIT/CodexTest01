using System.ComponentModel;
using System.Runtime.CompilerServices;
using DataVizTool.Models;

namespace DataVizTool.ViewModels
{
    public sealed class ColumnSelectionViewModel : INotifyPropertyChanged
    {
        private bool _isVisible;

        public ColumnSelectionViewModel(DataSeries series, bool isVisible)
        {
            Series = series;
            _isVisible = isVisible;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public string Name => Series.Name;
        public DataSeries Series { get; }

        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible == value)
                {
                    return;
                }

                _isVisible = value;
                OnPropertyChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
