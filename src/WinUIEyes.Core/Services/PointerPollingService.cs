using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Services;

/// <summary>
/// Samples the desktop-wide pointer and publishes snapshots. Supports both a single
/// poll-and-publish (used for an immediate first paint and unit tests) and a continuous
/// cadence driven by an <see cref="IPollingClock"/> so every open window keeps reflecting
/// the live pointer position (FR-002/FR-003/SC-001).
/// </summary>
public sealed class PointerPollingService
{
    private readonly IPointerTracker _pointerTracker;
    private readonly Action<PointerSnapshot> _publishSnapshot;
    private readonly IPollingClock? _pollingClock;
    private bool _isPolling;

    /// <summary>Creates a service that can only perform single-shot polls.</summary>
    public PointerPollingService(IPointerTracker pointerTracker, Action<PointerSnapshot> publishSnapshot)
        : this(pointerTracker, publishSnapshot, pollingClock: null)
    {
    }

    /// <summary>Creates a service that can also run a continuous cadence via the supplied clock.</summary>
    public PointerPollingService(
        IPointerTracker pointerTracker,
        Action<PointerSnapshot> publishSnapshot,
        IPollingClock? pollingClock)
    {
        ArgumentNullException.ThrowIfNull(pointerTracker);
        ArgumentNullException.ThrowIfNull(publishSnapshot);

        _pointerTracker = pointerTracker;
        _publishSnapshot = publishSnapshot;
        _pollingClock = pollingClock;
    }

    /// <summary>True while a continuous cadence is running.</summary>
    public bool IsPolling => _isPolling;

    /// <summary>
    /// Polls the pointer once and publishes a snapshot. Returns <c>false</c> without publishing
    /// when the tracker cannot produce a position.
    /// </summary>
    public bool TryPollAndPublish()
    {
        if (!_pointerTracker.TryGetSnapshot(out var snapshot))
        {
            return false;
        }

        _publishSnapshot(snapshot);
        return true;
    }

    /// <summary>
    /// Starts continuous polling at <paramref name="interval"/>. Idempotent while already running.
    /// Requires a polling clock to have been supplied.
    /// </summary>
    public void Start(TimeSpan interval)
    {
        if (_pollingClock is null)
        {
            throw new InvalidOperationException(
                "A polling clock is required to start continuous polling.");
        }

        if (interval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(interval), interval, "Polling interval must be positive.");
        }

        if (_isPolling)
        {
            return;
        }

        _isPolling = true;
        _pollingClock.Start(interval, () => TryPollAndPublish());
    }

    /// <summary>Stops continuous polling. Safe to call when not running.</summary>
    public void Stop()
    {
        if (!_isPolling)
        {
            return;
        }

        _isPolling = false;
        _pollingClock?.Stop();
    }
}
