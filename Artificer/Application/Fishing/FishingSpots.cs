using System.Collections.Generic;
using Artificer.Plugin;

namespace Artificer.Application.Fishing;

public static class FishingSpots
{
    // FishingSpot.Radius é o círculo de exibição do mapa (GatherBuddy: Radius / 7), NÃO a área pescável real —
    // pontos de rio/cidade ficam a 150+ yalms do centro. Por isso o spot atual vem da mensagem de cast
    // (ByPlaceName); posição só serve como palpite (Nearest, ignorando o raio).
    private const float RadiusDivisor = 7f;

    // Lumina Map.OffsetY applies to world Z. SizeFactor 0 = território sem mapa válido.
    private sealed record TerritorySpots(List<FishingSpotInfo> Spots, List<FishingSpotInfo> Positioned, short OffsetX, short OffsetZ, ushort SizeFactor);

    // Main/framework thread only (estado estático mutável não é thread-safe).
    // Cache por território: o hook do mapa (território exibido) e a janela (território atual) não se despejam.
    private static HashSet<uint>? _oceanSpotIds;
    private static readonly Dictionary<ushort, TerritorySpots> Cache = [];

    /// <summary>Spot of the current territory whose PlaceName is the one reported by the cast log message.</summary>
    public static FishingSpotInfo? ByPlaceName(ushort territoryId, uint placeNameId)
    {
        if (territoryId == 0)
            return null;
        return FishingSpotLocator.FindByPlaceName(Get(territoryId).Spots, placeNameId);
    }

    /// <summary>Nearest spot of the territory to a world position (guess before the first cast).</summary>
    public static FishingSpotInfo? Nearest(ushort territoryId, float worldX, float worldZ)
    {
        if (territoryId == 0)
            return null;
        var t = Get(territoryId);
        if (t.Positioned.Count == 0)
            return null;

        var mx = FishingSpotLocator.WorldToMarker(worldX, t.OffsetX, t.SizeFactor);
        var mz = FishingSpotLocator.WorldToMarker(worldZ, t.OffsetZ, t.SizeFactor);
        return FishingSpotLocator.FindNearest(t.Positioned, mx, mz, requireWithinRadius: false);
    }

    /// <summary>
    /// Spots of the territory with a map position, plus the map transform to convert them to world space.
    /// Empty with <c>SizeFactor == 0</c> when the territory has no valid map.
    /// </summary>
    public static (IReadOnlyList<FishingSpotInfo> Spots, short OffsetX, short OffsetZ, ushort SizeFactor) Positioned(ushort territoryId)
    {
        if (territoryId == 0)
            return ([], 0, 0, 0);
        var t = Get(territoryId);
        return (t.Positioned, t.OffsetX, t.OffsetZ, t.SizeFactor);
    }

    private static TerritorySpots Get(ushort territoryId)
    {
        if (!Cache.TryGetValue(territoryId, out var t))
            Cache[territoryId] = t = Load(territoryId);
        return t;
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

    private static TerritorySpots Load(ushort territoryId)
    {
        List<FishingSpotInfo> spots = [];
        List<FishingSpotInfo> positioned = [];
        short offsetX = 0, offsetZ = 0;
        ushort sizeFactor = 0;

        // Mapa válido só é necessário para converter posição; a resolução por PlaceName não depende dele.
        if (LuminaSheets.TerritoryTypeSheet.GetRowOrDefault(territoryId) is { } territory
            && territory.Map.ValueNullable is { } map
            && map.SizeFactor != 0)
        {
            offsetX = map.OffsetX;
            offsetZ = map.OffsetY;
            sizeFactor = map.SizeFactor;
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
            spots.Add(info);
            if (sizeFactor != 0 && !(row.X == 0 && row.Z == 0) && row.Radius != 0)
                positioned.Add(info);
        }
        return new TerritorySpots(spots, positioned, offsetX, offsetZ, sizeFactor);
    }
}
