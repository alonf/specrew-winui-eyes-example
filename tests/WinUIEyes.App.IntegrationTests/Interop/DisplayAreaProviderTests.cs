using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App.IntegrationTests.Interop;

[TestClass]
public sealed class DisplayAreaProviderTests
{
    [TestMethod]
    public void GetDetectedScreens_ReturnsWorkAreasFromProvider()
    {
        var provider = new StubDisplayAreaProvider(new[]
        {
            new DetectedScreen("primary", 0, 0, 1920, 1080, true),
            new DetectedScreen("secondary", 1920, 0, 1920, 1080, false)
        });

        var screens = provider.GetDetectedScreens();

        Assert.HasCount(2, screens);
        Assert.AreEqual("secondary", screens[1].DisplayId);
    }

    private sealed class StubDisplayAreaProvider(IReadOnlyList<DetectedScreen> screens) : IDisplayAreaProvider
    {
        public IReadOnlyList<DetectedScreen> GetDetectedScreens() => screens;
    }
}
