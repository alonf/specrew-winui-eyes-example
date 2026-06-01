using Windows.Graphics;
using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App.Windows;

public sealed class EyesWindowFactory
{
    private const int DefaultWidth = 180;
    private const int DefaultHeight = 120;

    private readonly WindowPlacementService _windowPlacementService;
    private readonly IDisplayAreaProvider _displayAreaProvider;

    public EyesWindowFactory(
        EyesSessionCoordinator coordinator,
        WindowPlacementService windowPlacementService,
        IDisplayAreaProvider displayAreaProvider)
    {
        ArgumentNullException.ThrowIfNull(coordinator);
        ArgumentNullException.ThrowIfNull(windowPlacementService);
        ArgumentNullException.ThrowIfNull(displayAreaProvider);

        _windowPlacementService = windowPlacementService;
        _displayAreaProvider = displayAreaProvider;
    }

    public EyesWindowModel CreateInitialWindow()
    {
        return new EyesWindowModel(
            WindowId: Guid.NewGuid().ToString("N"),
            State: EyesWindowState.Active,
            Position: new PointInt(80, 80),
            Size: new SizeInt(DefaultWidth, DefaultHeight),
            SpawnOrigin: SpawnOrigin.InitialLaunch,
            SpawnedByWindowId: null);
    }

    public EyesWindowModel CreateSpawnedWindow(SpawnRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Re-sample the currently detected displays on every spawn so placement reflects the live
        // monitor layout, including topology changes while the app runs (FR-006/FR-007).
        var detectedScreens = _displayAreaProvider.GetDetectedScreens();
        var placement = _windowPlacementService.ResolvePlacement(
            detectedScreens,
            new SizeInt(DefaultWidth, DefaultHeight));

        return new EyesWindowModel(
            WindowId: Guid.NewGuid().ToString("N"),
            State: EyesWindowState.Active,
            Position: placement.Position,
            Size: new SizeInt(DefaultWidth, DefaultHeight),
            SpawnOrigin: SpawnOrigin.WindowClick,
            SpawnedByWindowId: request.RequestedByWindowId);
    }

    /// <summary>
    /// Applies a window model's resolved coordinates to the live AppWindow so the window actually
    /// appears at the computed fully-visible position rather than the OS default (FR-006/FR-007/SC-003).
    /// </summary>
    public void ApplyPlacement(EyesWindow window, EyesWindowModel model)
    {
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(model);

        var appWindow = window.AppWindow;
        if (appWindow is null)
        {
            return;
        }

        appWindow.MoveAndResize(new RectInt32(
            model.Position.X,
            model.Position.Y,
            model.Size.Width,
            model.Size.Height));
    }
}
