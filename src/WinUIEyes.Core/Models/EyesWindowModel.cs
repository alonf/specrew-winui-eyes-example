namespace WinUIEyes.Core.Models;

public sealed record EyesWindowModel(
    string WindowId,
    EyesWindowState State,
    PointInt Position,
    SizeInt Size,
    SpawnOrigin SpawnOrigin,
    string? SpawnedByWindowId);
