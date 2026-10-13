using System.Collections.Generic;
using Artificer.Plugin;

namespace Artificer.Application.Fishing;

public static class FishingSpots
{
    // Calibração (risco da spec): se in-game o raio não bater, trocar para false
    // → "ponto mais próximo do território" sem checar raio.
    private const bool RequireWithinRadius = true;

    private static HashSet<uint>? _oceanSpotIds;
    private static ushort _cachedTerritory;
    private static List<FishingSpotInfo> _spots = [];
    private static short _offsetX, _offsetY;
    private static ushort _sizeFactor = 100;

    public static FishingSpotInfo? Current(ushort territoryId, float worldX, float worldZ)
    {
        if (territoryId == 0)
            return null;
        if (_cachedTerritory != territoryId)
            Load(territoryId);
        if (_spots.Count == 0)
            return null;

        var mx = FishingSpotLocator.WorldToMarker(worldX, _offsetX, _sizeFactor);
        var mz = FishingSpotLocator.WorldToMarker(worldZ, _offsetY, _sizeFactor);
        return FishingSpotLocator.FindNearest(_spots, mx, mz, RequireWithinRadius);
    }

    private static HashSet<uint> OceanSpotIds()
    {
        if (_oceanSpotIds != null)
            return _oceanSpotIds;
        _oceanSpotIds = [];
        foreach (var ikd in LuminaSheets.IKDSpotSheet)
        {
            if (ikd.SpotMain.RowId != 0) _oceanSpotIds.Add(ikd.SpotMain.RowId);
            if (ikd.SpotSub.RowId != 0) _oceanSpotIds.Add(ikd.SpotSub.RowId);
        }
        return _oceanSpotIds;
    }

    private static void Load(ushort territoryId)
    {
        _cachedTerritory = territoryId;
        _spots = [];
        _offsetX = 0; _offsetY = 0; _sizeFactor = 100;

        if (LuminaSheets.TerritoryTypeSheet.GetRowOrDefault(territoryId) is { } territory
            && territory.Map.ValueNullable is { } map)
        {
            _offsetX = map.OffsetX;
            _offsetY = map.OffsetY;
            _sizeFactor = map.SizeFactor;
        }

        var ocean = OceanSpotIds();
        foreach (var row in LuminaSheets.FishingSpotSheet)
        {
            if (row.TerritoryType.RowId != territoryId || ocean.Contains(row.RowId) || (row.X == 0 && row.Z == 0))
                continue;
            var fish = new List<uint>();
            foreach (var item in row.Item)
                if (item.RowId != 0)
                    fish.Add(item.RowId);
            if (fish.Count == 0)
                continue;
            var name = row.PlaceName.ValueNullable?.Name.ExtractText() ?? $"Spot {row.RowId}";
            _spots.Add(new FishingSpotInfo(row.RowId, name, row.X, row.Z, row.Radius, fish.ToArray()));
        }
    }
}
