using Microsoft.UI.Xaml;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App.Interop;

/// <summary>
/// Drives continuous pointer polling on the WinUI UI thread via a <see cref="DispatcherTimer"/>,
/// so the view-model and XAML updates triggered on each tick stay on the dispatcher thread
/// (no background-thread UI mutation).
/// </summary>
public sealed class DispatcherTimerPollingClock : IPollingClock
{
    private readonly DispatcherTimer _timer = new();
    private Action? _onTick;

    public void Start(TimeSpan interval, Action onTick)
    {
        ArgumentNullException.ThrowIfNull(onTick);

        _onTick = onTick;
        _timer.Interval = interval;
        _timer.Tick -= HandleTick;
        _timer.Tick += HandleTick;
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
        _timer.Tick -= HandleTick;
        _onTick = null;
    }

    private void HandleTick(object? sender, object e)
    {
        _onTick?.Invoke();
    }
}
