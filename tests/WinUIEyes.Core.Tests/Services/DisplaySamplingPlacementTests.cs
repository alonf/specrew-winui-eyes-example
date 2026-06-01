using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.Core.Tests.Services;

public sealed class DisplaySamplingPlacementTests
{
    [Fact]
    public void SampledScreens_PlaceWindowFullyVisibleOnSelectedScreen()
    {
        // Raw OS sample with two monitors -> mapper -> placement, proving the sampled work areas
        // drive a fully-visible position on the chosen screen (FR-006/FR-007/SC-003).
        var raw = new[]
        {
            new RawDisplayArea("primary", 0, 0, 1920, 1080, true),
            new RawDisplayArea("secondary", 1920, 0, 1280, 1024, false)
        };
        var screens = LiveDisplayScreenMapper.Map(raw);
        var windowSize = new SizeInt(180, 120);

        // First Next() selects screen index 1; the next two pick the work-area minimums.
        var rng = new ScriptedRandomSource(1, 1920, 0);
        var placement = new WindowPlacementService(rng).ResolvePlacement(screens, windowSize);

        var selected = screens[1];
        Assert.Equal("secondary", placement.DisplayId);
        Assert.InRange(
            placement.Position.X,
            selected.WorkAreaX,
            selected.WorkAreaX + selected.WorkAreaWidth - windowSize.Width);
        Assert.InRange(
            placement.Position.Y,
            selected.WorkAreaY,
            selected.WorkAreaY + selected.WorkAreaHeight - windowSize.Height);

        // Right/bottom edges stay inside the selected work area (fully visible).
        Assert.True(placement.Position.X + windowSize.Width <= selected.WorkAreaX + selected.WorkAreaWidth);
        Assert.True(placement.Position.Y + windowSize.Height <= selected.WorkAreaY + selected.WorkAreaHeight);
    }

    private sealed class ScriptedRandomSource(params int[] values) : IRandomSource
    {
        private readonly Queue<int> _values = new(values);

        public int Next(int minInclusive, int maxExclusive)
        {
            if (_values.Count == 0)
            {
                return minInclusive;
            }

            return Math.Clamp(_values.Dequeue(), minInclusive, maxExclusive - 1);
        }
    }
}
