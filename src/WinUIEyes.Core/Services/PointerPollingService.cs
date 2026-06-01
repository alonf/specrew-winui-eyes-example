using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Services;

public sealed class PointerPollingService
{
    private readonly IPointerTracker _pointerTracker;
    private readonly Action<PointerSnapshot> _publishSnapshot;

    public PointerPollingService(IPointerTracker pointerTracker, Action<PointerSnapshot> publishSnapshot)
    {
        _pointerTracker = pointerTracker;
        _publishSnapshot = publishSnapshot;
    }

    public bool TryPollAndPublish()
    {
        if (!_pointerTracker.TryGetSnapshot(out var snapshot))
        {
            return false;
        }

        _publishSnapshot(snapshot);
        return true;
    }
}
