using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Services;

/// <summary>
/// Raw display work-area data sampled from the OS windowing API, before validation and mapping.
/// Keeping the OS sampling result in a plain Core type lets the mapping/validation/fallback logic
/// be unit-tested without a WinUI runtime.
/// </summary>
public readonly record struct RawDisplayArea(
    string DisplayId,
    int WorkAreaX,
    int WorkAreaY,
    int WorkAreaWidth,
    int WorkAreaHeight,
    bool IsPrimary);

/// <summary>
/// Pure mapping from raw OS display work areas to validated <see cref="DetectedScreen"/> values.
/// Drops zero/negative-size areas and guarantees at least one screen via a primary fallback, so
/// window placement always has a valid fully-visible target even if live enumeration yields
/// nothing (FR-006/FR-007).
/// </summary>
public static class LiveDisplayScreenMapper
{
    /// <summary>Fallback work-area width used only when no valid live screen is detected.</summary>
    public const int FallbackWidth = 1920;

    /// <summary>Fallback work-area height used only when no valid live screen is detected.</summary>
    public const int FallbackHeight = 1080;

    public static IReadOnlyList<DetectedScreen> Map(IReadOnlyList<RawDisplayArea> rawAreas)
    {
        ArgumentNullException.ThrowIfNull(rawAreas);

        var screens = new List<DetectedScreen>(rawAreas.Count);
        foreach (var area in rawAreas)
        {
            if (area.WorkAreaWidth <= 0 || area.WorkAreaHeight <= 0)
            {
                // An empty or negative work area cannot host a fully visible window; skip it.
                continue;
            }

            var displayId = string.IsNullOrWhiteSpace(area.DisplayId)
                ? $"display-{screens.Count}"
                : area.DisplayId;

            screens.Add(new DetectedScreen(
                displayId,
                area.WorkAreaX,
                area.WorkAreaY,
                area.WorkAreaWidth,
                area.WorkAreaHeight,
                area.IsPrimary));
        }

        if (screens.Count == 0)
        {
            screens.Add(new DetectedScreen("primary-fallback", 0, 0, FallbackWidth, FallbackHeight, true));
        }

        return screens;
    }
}
