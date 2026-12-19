using System.Collections.Generic;
using Artificer.Plugin;

namespace Artificer.Application.Fishing;

public static class FishingSpots
{
    // FishingSpot.Radius é o círculo de exibição do mapa (GatherBuddy: Radius / 7), NÃO a área pescável real —
    // pontos de rio/cidade ficam a 150+ yalms do centro. Por isso o spot atual vem da mensagem de cast
    // (ByPlaceName); posição só serve como palpite (Nearest, ignorando o raio).
    private const float RadiusDivisor = 7f;

    // Main/framework thread only (estado estático mutável não é thread-safe).
    private static HashSet<uint>? _oceanSpotIds;
    private static ushort _cachedTerritory;
    private static List<FishingSpotInfo> _spots = [];
    private static List<FishingSpotInfo> _positionedSpots = [];
    // Lumina Map.OffsetY applies to world Z
    private static short _offsetX, _offsetZ;
    private static ushort _sizeFactor = 100;

    /// <summary>Spot of the current territory whose PlaceName is the one reported by the cast log message.</summary>
    public static FishingSpotInfo? ByPlaceName(ushort territoryId, uint placeNameId)
    {
        if (territoryId == 0)
            return null;
        if (_cachedTerritory != territoryId)
            Load(territoryId);
        return FishingSpotLocator.FindByPlaceName(_spots, placeNameId);
    }

    /// <summary>Nearest spot of the territory to a world position (guess before the first cast).</summary>
    public static FishingSpotInfo? Nearest(ushort territoryId, float worldX, float worldZ)
    {
        if (territoryId == 0)
            return null;
        if (_cachedTerritory != territoryId)
            Load(territoryId);
        if (_positionedSpots.Count == 0)
            return null;

        var mx = FishingSpotLocator.WorldToMarker(worldX, _offsetX, _sizeFactor);
        var mz = FishingSpotLocator.WorldToMarker(worldZ, _offsetZ, _sizeFactor);
        return FishingSpotLocator.FindNearest(_positionedSpots, mx, mz, requireWithinRadius: false);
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
        _positionedSpots = [];
        _offsetX = 0; _offsetZ = 0; _sizeFactor = 100;

        // Mapa válido só é necessário para converter posição (Current); a resolução por PlaceName não depende dele.
        var hasMap = false;
        if (LuminaSheets.TerritoryTypeSheet.GetRowOrDefault(territoryId) is { } territory
            && territory.Map.ValueNullable is { } map
            && map.SizeFactor != 0)
        {
            _offsetX = map.OffsetX;
            _offsetZ = map.OffsetY;
            _sizeFactor = map.SizeFactor;
            hasMap = true;
        }

        var ocean = OceanSpotIds();
        foreach (var row in LuminaSheets.FishingSpotSheet)
        {
            if (row.TerritoryType.RowId != territoryId || ocean.Contains(row.RowId))
                continue;
            var fish = new List<uint>();
            foreach (var item in row.Item)
                if (item.RowId != 0)
                    fish.Add(item.RowId);
            if (fish.Count == 0)
                continue;
            var name = row.PlaceName.ValueNullable?.Name.ExtractText() ?? $"Spot {row.RowId}";
            var info = new FishingSpotInfo(row.RowId, name, row.X, row.Z, row.Radius / RadiusDivisor, fish.ToArray(), row.PlaceName.RowId);
            _spots.Add(info);
            if (hasMap && !(row.X == 0 && row.Z == 0) && row.Radius != 0)
                _positionedSpots.Add(info);
        }
    }
}
