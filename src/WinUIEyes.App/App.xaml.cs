using Microsoft.UI.Xaml;
using WinUIEyes.App.Interop;
using WinUIEyes.App.Views;
using WinUIEyes.App.Windows;
using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App;

public partial class App : Application
{
    private readonly EyesSessionCoordinator _sessionCoordinator;
    private readonly PointerPollingService _pointerPollingService;
    private readonly EyesWindowFactory _windowFactory;

    public App()
    {
        InitializeComponent();

        var random = new SystemRandomSource();
        var displayProvider = new DisplayAreaProvider();
        var placementService = new WindowPlacementService(random);
        var pointerTracker = new GetCursorPosPointerTracker();

        _sessionCoordinator = new EyesSessionCoordinator();
        _windowFactory = new EyesWindowFactory(_sessionCoordinator, placementService, displayProvider);
        _pointerPollingService = new PointerPollingService(pointerTracker, _sessionCoordinator.PublishPointer);

        _sessionCoordinator.SpawnRequested += HandleSpawnRequested;
        _sessionCoordinator.LastWindowClosed += (_, _) => Exit();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        base.OnLaunched(args);
        LaunchInitialWindow();
    }

    private void LaunchInitialWindow()
    {
        var firstWindow = _windowFactory.CreateInitialWindow();
        var runtimeWindow = new EyesWindow(new EyesViewModel(_sessionCoordinator, firstWindow.WindowId), firstWindow.WindowId);
        runtimeWindow.Closed += (_, _) => _sessionCoordinator.CloseWindow(firstWindow.WindowId);
        runtimeWindow.Activate();

        _sessionCoordinator.RegisterWindow(firstWindow);
        _pointerPollingService.TryPollAndPublish();
    }

    private void HandleSpawnRequested(object? sender, SpawnRequest request)
    {
        var spawned = _windowFactory.CreateSpawnedWindow(request);
        var runtimeWindow = new EyesWindow(new EyesViewModel(_sessionCoordinator, spawned.WindowId), spawned.WindowId);
        runtimeWindow.Closed += (_, _) => _sessionCoordinator.CloseWindow(spawned.WindowId);
        runtimeWindow.Activate();

        _sessionCoordinator.RegisterWindow(spawned);
        _pointerPollingService.TryPollAndPublish();
    }
}
