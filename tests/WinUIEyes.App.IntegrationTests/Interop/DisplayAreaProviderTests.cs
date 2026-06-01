using WinUIEyes.Core.Services;

namespace WinUIEyes.App.IntegrationTests.Interop;

// Integration coverage for live display work-area sampling.
//
// The production DisplayAreaProvider (in WinUIEyes.App) is a thin WinUI adapter: it calls
// DisplayArea.FindAll() and delegates ALL validation/mapping/fallback to LiveDisplayScreenMapper.
// The live FindAll() enumeration requires the WinUI/MSIX runtime and is verified by the manual
// desktop smoke (T035); this suite exercises the real mapping pipeline the adapter relies on so
// the sampling behavior is proven, not stubbed.
[TestClass]
public sealed class DisplayAreaProviderTests
{
    [TestMethod]
    public void Sampling_MapsMultipleWorkAreasWithPrimaryFlag()
    {
        var sampled = new[]
        {
            new RawDisplayArea("primary", 0, 0, 1920, 1080, true),
            new RawDisplayArea("secondary", 1920, 0, 1280, 1024, false)
        };

        var screens = LiveDisplayScreenMapper.Map(sampled);

        Assert.HasCount(2, screens);
        Assert.AreEqual("secondary", screens[1].DisplayId);
        Assert.IsTrue(screens[0].IsPrimary);
        Assert.IsFalse(screens[1].IsPrimary);
    }

    [TestMethod]
    public void Sampling_DropsUnusableAreasAndKeepsValidOnes()
    {
        var sampled = new[]
        {
            new RawDisplayArea("good", 0, 0, 1280, 720, true),
            new RawDisplayArea("collapsed", 0, 0, 0, 0, false)
        };

        var screens = LiveDisplayScreenMapper.Map(sampled);

        Assert.HasCount(1, screens);
        Assert.AreEqual("good", screens[0].DisplayId);
    }

    [TestMethod]
    public void Sampling_FallsBackToSinglePrimary_WhenNoDisplaysDetected()
    {
        var screens = LiveDisplayScreenMapper.Map(Array.Empty<RawDisplayArea>());

        Assert.HasCount(1, screens);
        Assert.IsTrue(screens[0].IsPrimary);
        Assert.IsGreaterThan(0, screens[0].WorkAreaWidth);
        Assert.IsGreaterThan(0, screens[0].WorkAreaHeight);
    }
}
