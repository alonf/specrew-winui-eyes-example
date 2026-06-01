namespace WinUIEyes.Core.Services;

public interface IRandomSource
{
    int Next(int minInclusive, int maxExclusive);
}
