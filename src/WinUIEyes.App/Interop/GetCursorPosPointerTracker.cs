using WinUIEyes.Core.Models;
using WinUIEyes.Core.Services;

namespace WinUIEyes.App.Interop;

public sealed class GetCursorPosPointerTracker : IPointerTracker
{
    public bool TryGetSnapshot(out PointerSnapshot snapshot)
    {
        if (NativeMethods.GetCursorPos(out var point))
        {
            snapshot = new PointerSnapshot(point.X, point.Y, DateTimeOffset.UtcNow);
            return true;
        }

        snapshot = new PointerSnapshot(0, 0, DateTimeOffset.UtcNow);
        return false;
    }
}
