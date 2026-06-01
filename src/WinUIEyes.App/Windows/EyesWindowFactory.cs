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
}
