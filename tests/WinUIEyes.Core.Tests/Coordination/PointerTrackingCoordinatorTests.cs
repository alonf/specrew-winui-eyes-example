using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.Core.Tests.Coordination;

public sealed class PointerTrackingCoordinatorTests
{
    [Fact]
    public void TryPollAndPublish_PublishesSnapshotToCoordinator()
    {
        var coordinator = new EyesSessionCoordinator();
        var tracker = new StubPointerTracker(new PointerSnapshot(42, 24, DateTimeOffset.UtcNow));
        var polling = new PointerPollingService(tracker, coordinator.PublishPointer);

        PointerSnapshot? published = null;
        coordinator.PointerPublished += (_, snapshot) => published = snapshot;

        var success = polling.TryPollAndPublish();

        Assert.True(success);
        Assert.NotNull(published);
        Assert.Equal(42, published!.DesktopX);
    }

    [Fact]
    public void Start_DrivesAPublishOnEachClockTick()
    {
        var coordinator = new EyesSessionCoordinator();
        var tracker = new StubPointerTracker(new PointerSnapshot(7, 9, DateTimeOffset.UtcNow));
        var clock = new FakePollingClock();
        var polling = new PointerPollingService(tracker, coordinator.PublishPointer, clock);

        var publishCount = 0;
        coordinator.PointerPublished += (_, _) => publishCount++;

        polling.Start(TimeSpan.FromMilliseconds(16));
        clock.Tick();
        clock.Tick();
        clock.Tick();

        Assert.True(polling.IsPolling);
        Assert.Equal(3, publishCount);
    }

    [Fact]
    public void Stop_HaltsContinuousPublishing()
    {
        var coordinator = new EyesSessionCoordinator();
        var tracker = new StubPointerTracker(new PointerSnapshot(1, 1, DateTimeOffset.UtcNow));
        var clock = new FakePollingClock();
        var polling = new PointerPollingService(tracker, coordinator.PublishPointer, clock);

        var publishCount = 0;
        coordinator.PointerPublished += (_, _) => publishCount++;

        polling.Start(TimeSpan.FromMilliseconds(16));
        clock.Tick();
        polling.Stop();
        clock.Tick();

        Assert.False(polling.IsPolling);
        Assert.Equal(1, publishCount);
    }

    [Fact]
    public void Start_WithoutClock_Throws()
    {
        var coordinator = new EyesSessionCoordinator();
        var tracker = new StubPointerTracker(new PointerSnapshot(0, 0, DateTimeOffset.UtcNow));
        var polling = new PointerPollingService(tracker, coordinator.PublishPointer);

        Assert.Throws<InvalidOperationException>(() => polling.Start(TimeSpan.FromMilliseconds(16)));
    }

    private sealed class StubPointerTracker(PointerSnapshot snapshot) : IPointerTracker
    {
        public bool TryGetSnapshot(out PointerSnapshot result)
        {
            result = snapshot;
            return true;
        }
    }

    private sealed class FakePollingClock : IPollingClock
    {
        private Action? _onTick;

        public void Start(TimeSpan interval, Action onTick) => _onTick = onTick;

        public void Stop() => _onTick = null;

        public void Tick() => _onTick?.Invoke();
    }
}
