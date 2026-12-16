using Avalonia.Controls;
using SnakeUSBIP.Linux.ViewModels;

namespace SnakeUSBIP.Linux.Views;

public sealed partial class MainWindow : Window
{
    public MainWindow()
        : this(new MainViewModel())
    {
    }

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
