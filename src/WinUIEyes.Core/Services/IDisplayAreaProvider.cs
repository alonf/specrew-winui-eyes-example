using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Services;

public interface IDisplayAreaProvider
{
    IReadOnlyList<DetectedScreen> GetDetectedScreens();
}
