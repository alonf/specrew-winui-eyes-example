using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Models;

namespace WinUIEyes.App.IntegrationTests.Windows;

[TestClass]
public sealed class EyesWindowSpawnTests
{
    [TestMethod]
    public void ClickingWindowRequestsExactlyOneChildSpawn()
    {
        var coordinator = new EyesSessionCoordinator();
        coordinator.RegisterWindow(new EyesWindowModel("w-1", EyesWindowState.Active, new PointInt(0, 0), new SizeInt(180, 120), SpawnOrigin.InitialLaunch, null));

        var spawnCount = 0;
        coordinator.SpawnRequested += (_, _) => spawnCount++;

        coordinator.RequestSpawn("w-1");

        Assert.AreEqual(1, spawnCount);
    }

    [TestMethod]
    public void ClosingOneWindowKeepsSiblingsRunning()
    {
        var coordinator = new EyesSessionCoordinator();
        coordinator.RegisterWindow(new EyesWindowModel("w-1", EyesWindowState.Active, new PointInt(0, 0), new SizeInt(180, 120), SpawnOrigin.InitialLaunch, null));
        coordinator.RegisterWindow(new EyesWindowModel("w-2", EyesWindowState.Active, new PointInt(200, 0), new SizeInt(180, 120), SpawnOrigin.WindowClick, "w-1"));

        coordinator.CloseWindow("w-1");

        Assert.AreEqual(1, coordinator.Session.ActiveWindowCount);
        Assert.IsTrue(coordinator.Session.IsRunning);
    }
}
