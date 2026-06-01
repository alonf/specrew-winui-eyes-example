namespace WinUIEyes.Core.Models;

public sealed record DetectedScreen(string DisplayId, int WorkAreaX, int WorkAreaY, int WorkAreaWidth, int WorkAreaHeight, bool IsPrimary);
