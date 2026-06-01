namespace WinUIEyes.Core.Models;

public sealed record PointerSnapshot(int DesktopX, int DesktopY, DateTimeOffset CapturedAtUtc);
