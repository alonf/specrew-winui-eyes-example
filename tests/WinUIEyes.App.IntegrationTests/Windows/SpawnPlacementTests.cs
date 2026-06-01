using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App.IntegrationTests.Windows;

// Integration coverage for refresh-on-spawn placement.
//
// On every spawn the app re-samples displays and resolves a fresh placement. The WinUI wiring
// (EyesWindowFactory re-query + AppWindow.MoveAndResize) runs only on a real desktop and is verified
// by the manual desktop smoke (T035). Here we prove the real mapping+placement pipeline produces a
// fully-visible position bound to whichever display set was sampled for that spawn, so a relocated
// monitor layout is honored rather than a stale cached one.
[TestClass]
public sealed class SpawnPlacementTests
{
    private const int WindowWidth = 180;
    private const int WindowHeight = 120;

    [TestMethod]
    public void EachSampledLayout_PlacesWindowFullyVisibleOnThatLayout()
    {
        var placement = new WindowPlacementService(new SystemRandomSource());
        var windowSize = new SizeInt(WindowWidth, WindowHeight);

        var firstScreens = LiveDisplayScreenMapper.Map(
            new[] { new RawDisplayArea("a", 0, 0, 800, 600, true) });
        var secondScreens = LiveDisplayScreenMapper.Map(
            new[] { new RawDisplayArea("b", 5000, 0, 1024, 768, true) });

        var first = placement.ResolvePlacement(firstScreens, windowSize);
        var second = placement.ResolvePlacement(secondScreens, windowSize);

        // First placement is fully visible on layout "a"...
        Assert.IsGreaterThanOrEqualTo(0, first.Position.X);
        Assert.IsLessThanOrEqualTo(800 - WindowWidth, first.Position.X);
        Assert.IsGreaterThanOrEqualTo(0, first.Position.Y);
        Assert.IsLessThanOrEqualTo(600 - WindowHeight, first.Position.Y);

        // ...and the second honors the relocated layout "b" (proving no stale layout reuse).
        Assert.IsGreaterThanOrEqualTo(5000, second.Position.X);
        Assert.IsLessThanOrEqualTo(5000 + 1024 - WindowWidth, second.Position.X);
        Assert.IsGreaterThanOrEqualTo(0, second.Position.Y);
        Assert.IsLessThanOrEqualTo(768 - WindowHeight, second.Position.Y);
    }
}
