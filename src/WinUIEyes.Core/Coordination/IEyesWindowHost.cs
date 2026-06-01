using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Coordination;

public interface IEyesWindowHost
{
    EyesWindowModel CreateInitialWindow();

    EyesWindowModel CreateSpawnedWindow(SpawnRequest request);
}
