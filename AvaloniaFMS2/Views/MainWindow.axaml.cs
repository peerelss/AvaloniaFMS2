using Avalonia.Controls;
using AvaloniaFMS2.ViewModels;

namespace AvaloniaFMS2.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}