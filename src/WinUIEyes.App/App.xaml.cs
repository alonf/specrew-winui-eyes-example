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
    // ~16 ms (~60 Hz) keeps cursor-to-gaze updates well within the SC-001 0.2 s budget.
    private static readonly TimeSpan PollingInterval = TimeSpan.FromMilliseconds(16);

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
        var pollingClock = new DispatcherTimerPollingClock();

        _sessionCoordinator = new EyesSessionCoordinator();
        _windowFactory = new EyesWindowFactory(_sessionCoordinator, placementService, displayProvider);
        _pointerPollingService = new PointerPollingService(
            pointerTracker, _sessionCoordinator.PublishPointer, pollingClock);

        _sessionCoordinator.SpawnRequested += HandleSpawnRequested;
        _sessionCoordinator.LastWindowClosed += (_, _) =>
        {
            _pointerPollingService.Stop();
            Exit();
        };
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        base.OnLaunched(args);
        LaunchInitialWindow();
    }

    private void LaunchInitialWindow()
    {
        var firstWindow = _windowFactory.CreateInitialWindow();
        HostWindow(firstWindow);

        _sessionCoordinator.RegisterWindow(firstWindow);

        // Paint once immediately for an instant first gaze, then track continuously (FR-002/FR-003/SC-001).
        _pointerPollingService.TryPollAndPublish();
        _pointerPollingService.Start(PollingInterval);
    }

    private void HandleSpawnRequested(object? sender, SpawnRequest request)
    {
        var spawned = _windowFactory.CreateSpawnedWindow(request);
        HostWindow(spawned);

        // The continuous polling loop already running will publish the next snapshot to the new
        // window; existing windows stay registered and keep tracking (FR-005).
        _sessionCoordinator.RegisterWindow(spawned);
    }

    private void HostWindow(EyesWindowModel model)
    {
        var viewModel = new EyesViewModel(_sessionCoordinator, model.WindowId);
        var runtimeWindow = new EyesWindow(viewModel, model.WindowId);

        // Gaze must use each window's real desktop rectangle, including its random spawn position.
        viewModel.TrackWindow(runtimeWindow.GetCurrentBounds);

        // Apply the resolved fully-visible placement to the live window before it is shown.
        _windowFactory.ApplyPlacement(runtimeWindow, model);

        runtimeWindow.Closed += (_, _) =>
        {
            _sessionCoordinator.CloseWindow(model.WindowId);
            viewModel.Dispose();
        };

        runtimeWindow.Activate();
    }
}
