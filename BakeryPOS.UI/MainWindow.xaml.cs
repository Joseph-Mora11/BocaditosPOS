using System.Windows;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
