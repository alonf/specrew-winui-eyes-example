using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Coordination;

public sealed class EyesSessionCoordinator
{
    private readonly Dictionary<string, EyesWindowModel> _activeWindows = new(StringComparer.Ordinal);
    private PointerSnapshot? _lastPointerSnapshot;

    public EyesSessionCoordinator()
    {
        Session = new EyesSession(Guid.NewGuid().ToString("N"), false, 0, null);
    }

    public event EventHandler<SpawnRequest>? SpawnRequested;

    public event EventHandler<PointerSnapshot>? PointerPublished;

    public event EventHandler? LastWindowClosed;

    public EyesSession Session { get; private set; }

    public IReadOnlyCollection<EyesWindowModel> ActiveWindows => _activeWindows.Values;

    public void RegisterWindow(EyesWindowModel window)
    {
        _activeWindows[window.WindowId] = window with { State = EyesWindowState.Active };
        Session = Session with { IsRunning = _activeWindows.Count > 0, ActiveWindowCount = _activeWindows.Count };
    }

    public void RequestSpawn(string requestedByWindowId)
    {
        if (!_activeWindows.ContainsKey(requestedByWindowId))
        {
            return;
        }

        SpawnRequested?.Invoke(this, new SpawnRequest(requestedByWindowId, DateTimeOffset.UtcNow));
    }

    public void CloseWindow(string windowId)
    {
        if (!_activeWindows.Remove(windowId))
        {
            return;
        }

        var isRunning = _activeWindows.Count > 0;
        Session = Session with { IsRunning = isRunning, ActiveWindowCount = _activeWindows.Count };
        if (!isRunning)
        {
            LastWindowClosed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void PublishPointer(PointerSnapshot snapshot)
    {
        _lastPointerSnapshot = snapshot;
        Session = Session with { LastPointerSnapshot = _lastPointerSnapshot };
        PointerPublished?.Invoke(this, snapshot);
    }
}
