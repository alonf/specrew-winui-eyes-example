using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using WinUIEyes.App.Views;
using WinUIEyes.Core.Models;

namespace WinUIEyes.App.Windows;

public sealed partial class EyesWindow : Window
{
    private static readonly WindowBounds FallbackBounds =
        new(new PointInt(0, 0), new SizeInt(180, 120));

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

    /// <summary>
    /// Returns this window's current desktop rectangle from its live AppWindow so gaze tracks
    /// against the window's real position and size (FR-002/FR-003).
    /// </summary>
    public WindowBounds GetCurrentBounds()
    {
        var appWindow = AppWindow;
        if (appWindow is null)
        {
            return FallbackBounds;
        }

        var position = appWindow.Position;
        var size = appWindow.Size;
        return new WindowBounds(
            new PointInt(position.X, position.Y),
            new SizeInt(size.Width, size.Height));
    }

    private void Grid_OnTapped(object sender, TappedRoutedEventArgs e)
    {
        _viewModel.SpawnCommand.Execute(null);
        e.Handled = true;
    }
}
