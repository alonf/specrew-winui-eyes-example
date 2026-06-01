using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Models;

namespace WinUIEyes.App.IntegrationTests.Startup;

[TestClass]
public sealed class AppLaunchLifecycleTests
{
    [TestMethod]
    public void RegisteringInitialWindow_StartsFreshSessionWithSingleWindow()
    {
        var coordinator = new EyesSessionCoordinator();
        var initialWindow = new EyesWindowModel("w-0", EyesWindowState.Active, new PointInt(10, 10), new SizeInt(180, 120), SpawnOrigin.InitialLaunch, null);

        coordinator.RegisterWindow(initialWindow);

        Assert.IsTrue(coordinator.Session.IsRunning);
        Assert.AreEqual(1, coordinator.Session.ActiveWindowCount);
    }

    [TestMethod]
    public void ClosingLastWindow_TriggersExitSignal()
    {
        var coordinator = new EyesSessionCoordinator();
        coordinator.RegisterWindow(new EyesWindowModel("w-0", EyesWindowState.Active, new PointInt(10, 10), new SizeInt(180, 120), SpawnOrigin.InitialLaunch, null));

        var exitTriggered = false;
        coordinator.LastWindowClosed += (_, _) => exitTriggered = true;

        coordinator.CloseWindow("w-0");

        Assert.IsTrue(exitTriggered);
    }
}
