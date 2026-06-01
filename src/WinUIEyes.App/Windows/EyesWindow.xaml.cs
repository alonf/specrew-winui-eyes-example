using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using WinUIEyes.App.Views;

namespace WinUIEyes.App.Windows;

public sealed partial class EyesWindow : Window
{
    private readonly EyesViewModel _viewModel;

    public EyesWindow(EyesViewModel viewModel, string windowId)
    {
        InitializeComponent();
        _viewModel = viewModel;
        WindowId = windowId;
        if (Content is FrameworkElement root)
        {
            root.DataContext = _viewModel;
        }
    }

    public string WindowId { get; }

    private void Grid_OnTapped(object sender, TappedRoutedEventArgs e)
    {
        _viewModel.SpawnCommand.Execute(null);
        e.Handled = true;
    }
}
