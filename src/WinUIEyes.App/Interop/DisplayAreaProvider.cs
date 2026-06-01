using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App.Interop;

public sealed class DisplayAreaProvider : IDisplayAreaProvider
{
    private readonly Func<IReadOnlyList<DetectedScreen>> _screensFactory;

    public DisplayAreaProvider()
    {
        _screensFactory = () =>
        {
            var width = Math.Max(1920, 1);
            var height = Math.Max(1080, 1);
            return new[]
            {
                new DetectedScreen("default", 0, 0, width, height, true)
            };
        };
    }

    public DisplayAreaProvider(Func<IReadOnlyList<DetectedScreen>> screensFactory)
    {
        _screensFactory = screensFactory;
    }

    public IReadOnlyList<DetectedScreen> GetDetectedScreens()
    {
        return _screensFactory();
    }
}
