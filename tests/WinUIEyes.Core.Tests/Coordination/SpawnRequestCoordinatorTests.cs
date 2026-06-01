using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Tests.Coordination;

public sealed class SpawnRequestCoordinatorTests
{
    [Fact]
    public void RequestSpawn_EmitsExactlyOneSpawnRequest()
    {
        var coordinator = new EyesSessionCoordinator();
        var window = new EyesWindowModel("w1", EyesWindowState.Active, new PointInt(0, 0), new SizeInt(120, 80), SpawnOrigin.InitialLaunch, null);
        coordinator.RegisterWindow(window);

        var count = 0;
        coordinator.SpawnRequested += (_, _) => count++;

        coordinator.RequestSpawn("w1");

        Assert.Equal(1, count);
    }
}
