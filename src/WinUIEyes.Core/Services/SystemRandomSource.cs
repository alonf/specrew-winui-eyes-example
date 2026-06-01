namespace WinUIEyes.Core.Services;

public sealed class SystemRandomSource : IRandomSource
{
    private readonly Random _random = new();

    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
}
