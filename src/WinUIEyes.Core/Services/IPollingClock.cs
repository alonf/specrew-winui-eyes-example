namespace WinUIEyes.Core.Services;

/// <summary>
/// Abstracts the periodic tick that drives continuous pointer polling. The production
/// implementation wraps a WinUI UI-thread <c>DispatcherTimer</c>; tests supply a fake clock
/// they can tick deterministically. Keeping this seam in Core lets the polling cadence be
/// unit-tested without a WinUI runtime.
/// </summary>
public interface IPollingClock
{
    /// <summary>Begins ticking <paramref name="onTick"/> every <paramref name="interval"/>.</summary>
    void Start(TimeSpan interval, Action onTick);

    /// <summary>Stops ticking. Safe to call when already stopped.</summary>
    void Stop();
}
