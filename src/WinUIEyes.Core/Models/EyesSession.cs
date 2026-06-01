namespace WinUIEyes.Core.Models;

public sealed record EyesSession(string SessionId, bool IsRunning, int ActiveWindowCount, PointerSnapshot? LastPointerSnapshot);
