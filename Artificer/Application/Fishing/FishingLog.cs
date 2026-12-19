using System.Collections.Generic;
using Artificer.Plugin;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace Artificer.Application.Fishing;

/// <summary>Reads the player's Fishing Log (caught fish). Main/framework thread only.</summary>
public static unsafe class FishingLog
{
    private static Dictionary<uint, uint>? _fishParameterByItem;

    /// <summary>
    /// True when the fish is registered in the player's Fishing Log. Fish without a log entry
    /// (<c>FishParameter.IsInLog</c>) are never reported as caught.
    /// </summary>
    public static bool IsCaught(uint fishItemId)
    {
        if (!FishParameterByItem().TryGetValue(fishItemId, out var rowId))
            return false;
        var player = PlayerState.Instance();
        return player != null && player->IsLoaded && player->IsFishCaught(rowId);
    }

    private static Dictionary<uint, uint> FishParameterByItem()
    {
        if (_fishParameterByItem != null)
            return _fishParameterByItem;
        var map = new Dictionary<uint, uint>();
        foreach (var row in LuminaSheets.FishParameterSheet)
            if (row.IsInLog && row.Item.RowId != 0)
                map.TryAdd(row.Item.RowId, row.RowId);
        return _fishParameterByItem = map;
    }
}
