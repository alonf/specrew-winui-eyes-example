using WinUIEyes.Core.Models;

namespace WinUIEyes.Core.Services;

public interface IPointerTracker
{
    bool TryGetSnapshot(out PointerSnapshot snapshot);
}
