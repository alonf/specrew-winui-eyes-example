using Microsoft.UI.Windowing;
using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App.Interop;

/// <summary>
/// Samples the currently detected displays via the Windows App SDK and maps them to
/// <see cref="DetectedScreen"/> values (FR-006/FR-007). Live enumeration runs on a real desktop;
/// if the windowing runtime is unavailable (for example a headless test host) sampling degrades to
/// an empty set, which <see cref="LiveDisplayScreenMapper"/> turns into a single primary fallback so
/// placement still has a valid fully-visible target. Live multi-monitor behavior is verified by the
/// manual desktop smoke (T035), which a headless CLI host cannot run.
/// </summary>
public sealed class DisplayAreaProvider : IDisplayAreaProvider
{
    private readonly Func<IReadOnlyList<RawDisplayArea>> _rawAreaSampler;

    public DisplayAreaProvider()
    {
        _rawAreaSampler = SampleLiveDisplayAreas;
    }

    /// <summary>Test/seam constructor that supplies the raw OS sample directly.</summary>
    public DisplayAreaProvider(Func<IReadOnlyList<RawDisplayArea>> rawAreaSampler)
    {
        ArgumentNullException.ThrowIfNull(rawAreaSampler);
        _rawAreaSampler = rawAreaSampler;
    }

    public IReadOnlyList<DetectedScreen> GetDetectedScreens()
    {
        return LiveDisplayScreenMapper.Map(_rawAreaSampler());
    }

    private static IReadOnlyList<RawDisplayArea> SampleLiveDisplayAreas()
    {
        try
        {
            var areas = DisplayArea.FindAll();
            if (areas is null || areas.Count == 0)
            {
                return Array.Empty<RawDisplayArea>();
            }

            ulong? primaryId = DisplayArea.Primary is { } primary
                ? primary.DisplayId.Value
                : null;

            var raw = new List<RawDisplayArea>(areas.Count);
            for (var i = 0; i < areas.Count; i++)
            {
                var area = areas[i];
                var workArea = area.WorkArea;
                var isPrimary = primaryId.HasValue && area.DisplayId.Value == primaryId.Value;

                raw.Add(new RawDisplayArea(
                    $"display-{i}-{area.DisplayId.Value}",
                    workArea.X,
                    workArea.Y,
                    workArea.Width,
                    workArea.Height,
                    isPrimary));
            }

            return raw;
        }
#pragma warning disable CA1031 // OS windowing boundary: any failure must degrade to the placement fallback.
        catch (Exception)
#pragma warning restore CA1031
        {
            return Array.Empty<RawDisplayArea>();
        }
    }
}
