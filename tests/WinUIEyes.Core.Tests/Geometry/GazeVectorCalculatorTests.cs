using WinUIEyes.Core.Geometry;
using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Tests.Geometry;

public sealed class GazeVectorCalculatorTests
{
    [Fact]
    public void Calculate_ReturnsZeroVector_WhenPointerAtWindowCenter()
    {
        var snapshot = new PointerSnapshot(100, 100, DateTimeOffset.UtcNow);
        var result = GazeVectorCalculator.Calculate(new PointInt(50, 50), new SizeInt(100, 100), snapshot, 10);

        Assert.Equal(0, result.OffsetX, 3);
        Assert.Equal(0, result.OffsetY, 3);
    }

    [Fact]
    public void Calculate_ClampsToMaxOffset_WhenPointerFarAway()
    {
        var snapshot = new PointerSnapshot(1000, 1000, DateTimeOffset.UtcNow);
        var result = GazeVectorCalculator.Calculate(new PointInt(0, 0), new SizeInt(100, 100), snapshot, 8);

        var magnitude = Math.Sqrt((result.OffsetX * result.OffsetX) + (result.OffsetY * result.OffsetY));
        Assert.True(magnitude <= 8.0001d);
    }
}
