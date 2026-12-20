using System.Collections.Generic;

namespace Artificer.Application.Fishing;

/// <summary>
/// Auto-open latch for the mission and blue fish headers of the fish list: each armed fish opens once, when it is
/// actually drawn. A fish hidden by "Hide caught" stays pending and opens when it shows up again.
/// </summary>
public sealed class FishAutoOpen
{
    private readonly HashSet<uint> _pending = [];

    /// <summary>Replaces the pending set (new spot or new mission).</summary>
    public void Arm(IEnumerable<uint> fishIds)
    {
        _pending.Clear();
        _pending.UnionWith(fishIds);
    }

    /// <summary>True the first time an armed fish is drawn; consumes it.</summary>
    public bool TakeOpen(uint fishId) => _pending.Remove(fishId);
}
