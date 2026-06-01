namespace WinUIEyes.Core.Models;

/// <summary>
/// The current desktop rectangle of an eyes window, used to compute window-local gaze
/// from a desktop-wide pointer position (FR-002/FR-003).
/// </summary>
public readonly record struct WindowBounds(PointInt TopLeft, SizeInt Size);
