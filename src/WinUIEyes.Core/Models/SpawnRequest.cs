namespace WinUIEyes.Core.Models;

public sealed record SpawnRequest(string RequestedByWindowId, DateTimeOffset RequestedAtUtc);
