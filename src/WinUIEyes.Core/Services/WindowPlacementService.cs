using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Services;

public sealed class WindowPlacementService(IRandomSource randomSource)
{
    public WindowPlacementResult ResolvePlacement(IReadOnlyList<DetectedScreen> detectedScreens, SizeInt windowSize)
    {
        if (detectedScreens.Count == 0)
        {
            return new WindowPlacementResult(new PointInt(0, 0), "fallback");
        }

        var selectedScreen = detectedScreens[randomSource.Next(0, detectedScreens.Count)];

        var maxX = selectedScreen.WorkAreaX + Math.Max(0, selectedScreen.WorkAreaWidth - windowSize.Width);
        var maxY = selectedScreen.WorkAreaY + Math.Max(0, selectedScreen.WorkAreaHeight - windowSize.Height);

        var resolvedX = randomSource.Next(selectedScreen.WorkAreaX, Math.Max(selectedScreen.WorkAreaX + 1, maxX + 1));
        var resolvedY = randomSource.Next(selectedScreen.WorkAreaY, Math.Max(selectedScreen.WorkAreaY + 1, maxY + 1));

        return new WindowPlacementResult(new PointInt(resolvedX, resolvedY), selectedScreen.DisplayId);
    }
}

public readonly record struct WindowPlacementResult(PointInt Position, string DisplayId);
