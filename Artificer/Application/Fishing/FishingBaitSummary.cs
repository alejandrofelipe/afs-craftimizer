using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public enum BaitStock { Out, Low, Ok }

/// <summary>Pure helpers for the spot bait bar of the Fishing Helper window.</summary>
public static class FishingBaitSummary
{
    /// <summary>Below this many in the inventory a bait is shown as running low.</summary>
    public const int LowThreshold = 20;

    /// <summary>Distinct non-zero baits of the given fish, in first-seen order.</summary>
    public static List<uint> Baits(IEnumerable<uint> fishIds, Func<uint, uint> baitOf)
    {
        var result = new List<uint>();
        foreach (var fishId in fishIds)
        {
            var bait = baitOf(fishId);
            if (bait != 0 && !result.Contains(bait))
                result.Add(bait);
        }
        return result;
    }

    public static BaitStock Stock(int owned)
        => owned <= 0 ? BaitStock.Out : owned < LowThreshold ? BaitStock.Low : BaitStock.Ok;
}
