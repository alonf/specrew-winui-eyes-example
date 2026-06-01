using WinUIEyes.Core.Services;

namespace WinUIEyes.Core.Tests.Services;

public sealed class LiveDisplayScreenMapperTests
{
    [Fact]
    public void Map_PreservesValidScreensWithPrimaryFlag()
    {
        var raw = new[]
        {
            new RawDisplayArea("primary", 0, 0, 1920, 1080, true),
            new RawDisplayArea("secondary", 1920, 0, 2560, 1440, false)
        };

        var screens = LiveDisplayScreenMapper.Map(raw);

        Assert.Equal(2, screens.Count);
        Assert.Equal("primary", screens[0].DisplayId);
        Assert.True(screens[0].IsPrimary);
        Assert.Equal(2560, screens[1].WorkAreaWidth);
        Assert.False(screens[1].IsPrimary);
    }

    [Fact]
    public void Map_DropsZeroOrNegativeSizedAreas()
    {
        var raw = new[]
        {
            new RawDisplayArea("good", 0, 0, 1280, 720, true),
            new RawDisplayArea("zero-width", 0, 0, 0, 720, false),
            new RawDisplayArea("negative-height", 0, 0, 1280, -5, false)
        };

        var screens = LiveDisplayScreenMapper.Map(raw);

        Assert.Single(screens);
        Assert.Equal("good", screens[0].DisplayId);
    }

    [Fact]
    public void Map_ReturnsSinglePrimaryFallback_WhenNoValidScreens()
    {
        var screens = LiveDisplayScreenMapper.Map(Array.Empty<RawDisplayArea>());

        Assert.Single(screens);
        Assert.True(screens[0].IsPrimary);
        Assert.Equal(LiveDisplayScreenMapper.FallbackWidth, screens[0].WorkAreaWidth);
        Assert.Equal(LiveDisplayScreenMapper.FallbackHeight, screens[0].WorkAreaHeight);
    }

    [Fact]
    public void Map_AssignsSyntheticId_WhenDisplayIdBlank()
    {
        var raw = new[] { new RawDisplayArea("   ", 10, 10, 800, 600, true) };

        var screens = LiveDisplayScreenMapper.Map(raw);

        Assert.Single(screens);
        Assert.False(string.IsNullOrWhiteSpace(screens[0].DisplayId));
    }
}
