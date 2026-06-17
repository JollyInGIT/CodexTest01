using System.Windows;
using DataVizTool.ViewModels;

namespace DataVizTool
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
