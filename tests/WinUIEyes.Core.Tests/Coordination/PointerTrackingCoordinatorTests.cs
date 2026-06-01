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

    private sealed class StubPointerTracker(PointerSnapshot snapshot) : IPointerTracker
    {
        public bool TryGetSnapshot(out PointerSnapshot result)
        {
            result = snapshot;
            return true;
        }
    }
}
