using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.Core.Tests.Services;

public sealed class WindowPlacementServiceTests
{
    [Fact]
    public void ResolvePlacement_KeepsWindowWithinSelectedWorkArea()
    {
        var rng = new DeterministicRandomSource(0, 0, 0);
        var service = new WindowPlacementService(rng);
        var screens = new List<DetectedScreen>
        {
            new("screen-a", 10, 20, 400, 300, true)
        };

        var placement = service.ResolvePlacement(screens, new SizeInt(120, 80));

        Assert.InRange(placement.Position.X, 10, 290);
        Assert.InRange(placement.Position.Y, 20, 240);
    }

    private sealed class DeterministicRandomSource(params int[] values) : IRandomSource
    {
        private readonly Queue<int> _values = new(values);

        public int Next(int minInclusive, int maxExclusive)
        {
            if (_values.Count == 0)
            {
                return minInclusive;
            }

            var value = _values.Dequeue();
            return Math.Clamp(value, minInclusive, maxExclusive - 1);
        }
    }
}
