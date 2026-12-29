using Avalonia.Controls;
using Avalonia.Interactivity;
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

    private async void BtnCopyClientPin_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm && !string.IsNullOrWhiteSpace(vm.ClientFingerprint))
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(vm.ClientFingerprint.Replace(" ", string.Empty));
            }
        }
    }
}
