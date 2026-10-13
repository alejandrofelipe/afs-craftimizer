using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

/// <summary>
/// Counts catches per item id by accumulating only inventory increases. Drops (mooching the fish,
/// selling or turning it in) never undo counted catches. The first observation of an id only records
/// its current count as reference.
/// </summary>
public sealed class PredatorCatchCounter
{
    private readonly Dictionary<uint, int> _last = new();
    private readonly Dictionary<uint, int> _caught = new();

    public IReadOnlyDictionary<uint, int> Caught => _caught;

    public void Observe(uint id, int count)
    {
        if (_last.TryGetValue(id, out var last))
        {
            var increase = Math.Max(0, count - last);
            if (increase > 0)
                _caught[id] = (_caught.TryGetValue(id, out var c) ? c : 0) + increase;
        }
        _last[id] = count;
    }

    public void Reset()
    {
        _last.Clear();
        _caught.Clear();
    }
}
