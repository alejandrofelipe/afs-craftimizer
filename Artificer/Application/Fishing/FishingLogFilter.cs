using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

/// <summary>Pure helpers over the game's fishing-log bit arrays and the caught-fish filter.</summary>
public static class FishingLogFilter
{
    /// <summary>Bit <paramref name="index"/> of a little-endian bit array; false when out of range.</summary>
    public static bool IsBitSet(ReadOnlySpan<byte> bits, uint index)
    {
        var byteIndex = index >> 3;
        return byteIndex < (uint)bits.Length && (bits[(int)byteIndex] & (1 << (int)(index & 7))) != 0;
    }

    /// <summary>
    /// True only when the spot's bit is in range and clear. Out-of-range counts as discovered, so a
    /// mismatch between sheet and bit array never produces a false "undiscovered" marker.
    /// </summary>
    public static bool IsUndiscovered(ReadOnlySpan<byte> unlocked, uint spotRowId)
        => spotRowId >> 3 < (uint)unlocked.Length && !IsBitSet(unlocked, spotRowId);

    /// <summary>Entries to show, in order; with <paramref name="hideCaught"/> the caught ones are dropped.</summary>
    public static List<T> Visible<T>(IReadOnlyList<T> entries, Func<T, uint> fishIdOf, bool hideCaught, Func<uint, bool> isCaught)
    {
        var result = new List<T>(entries.Count);
        foreach (var entry in entries)
            if (!hideCaught || !isCaught(fishIdOf(entry)))
                result.Add(entry);
        return result;
    }
}
