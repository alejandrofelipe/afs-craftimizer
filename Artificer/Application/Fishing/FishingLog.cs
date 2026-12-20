using System;
using System.Collections.Generic;
using System.Linq;
using Artificer.Plugin;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace Artificer.Application.Fishing;

/// <summary>Reads the player's Fishing Log (caught fish). <see cref="IsCaught(uint)"/>: main/framework thread only.</summary>
public static unsafe class FishingLog
{
    // Thread-safe: montado pelo warm-up em background no load do plugin (ou no 1º uso, o que vier antes).
    private static readonly Lazy<Dictionary<uint, uint>> FishParameterByItemLazy = new(
        () => BuildFishParameterIndex(LuminaSheets.FishParameterSheet.Select(r => (r.RowId, r.Item.RowId, r.IsInLog))),
        System.Threading.LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>Builds the item → FishParameter index ahead of time (safe from any thread).</summary>
    public static void WarmUp() => _ = FishParameterByItemLazy.Value;

    /// <summary>
    /// True when the fish is registered in the player's Fishing Log. Fish without a log entry
    /// (<c>FishParameter.IsInLog</c>) are never reported as caught.
    /// </summary>
    public static bool IsCaught(uint fishItemId)
    {
        // Sem delegate (o núcleo puro abaixo aloca um closure por chamada): a agenda consulta ~259 peixes por frame.
        var player = PlayerState.Instance();
        return player != null && player->IsLoaded
            && FishParameterByItem().TryGetValue(fishItemId, out var rowId) && player->IsFishCaught(rowId);
    }

    /// <summary>Pure core of <see cref="IsCaught(uint)"/>: item → FishParameter row → caught bit.</summary>
    public static bool IsCaught(uint fishItemId, IReadOnlyDictionary<uint, uint> fishParameterByItem, Func<uint, bool> isRowCaught)
        => fishParameterByItem.TryGetValue(fishItemId, out var rowId) && isRowCaught(rowId);

    /// <summary>Item id → FishParameter row, only for rows in the log with an item; the first row wins.</summary>
    public static Dictionary<uint, uint> BuildFishParameterIndex(IEnumerable<(uint RowId, uint ItemId, bool IsInLog)> rows)
    {
        var map = new Dictionary<uint, uint>();
        foreach (var (rowId, itemId, isInLog) in rows)
            if (isInLog && itemId != 0)
                map.TryAdd(itemId, rowId);
        return map;
    }

    private static Dictionary<uint, uint> FishParameterByItem() => FishParameterByItemLazy.Value;
}
