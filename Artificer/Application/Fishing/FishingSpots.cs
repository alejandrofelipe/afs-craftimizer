using System.Collections.Generic;
using Artificer.Plugin;

namespace Artificer.Application.Fishing;

public static class FishingSpots
{
    // FishingSpot.Radius bruto NÃO está em pixels de marcador: raio em espaço de marcador = Radius / 7
    // (mesmo divisor do GatherBuddy; sem fator de SizeFactor). Calibrado offline com o sheet real
    // (307 pontos, 828 pares no mesmo território): 6.76 é o menor divisor sem sobreposição entre
    // círculos e 7 é o menor valor redondo com 0 pares sobrepostos (bruto: 98% dos vizinhos se sobrepõem).
    private const float RadiusDivisor = 7f;

    // Main/framework thread only (estado estático mutável não é thread-safe).
    private static HashSet<uint>? _oceanSpotIds;
    private static ushort _cachedTerritory;
    private static List<FishingSpotInfo> _spots = [];
    // Lumina Map.OffsetY applies to world Z
    private static short _offsetX, _offsetZ;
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
        var mz = FishingSpotLocator.WorldToMarker(worldZ, _offsetZ, _sizeFactor);
        return FishingSpotLocator.FindNearest(_spots, mx, mz);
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
        _offsetX = 0; _offsetZ = 0; _sizeFactor = 100;

        // Sem mapa válido não há como converter coordenadas: nenhum ponto (Current → null).
        if (LuminaSheets.TerritoryTypeSheet.GetRowOrDefault(territoryId) is not { } territory
            || territory.Map.ValueNullable is not { } map
            || map.SizeFactor == 0)
            return;

        _offsetX = map.OffsetX;
        _offsetZ = map.OffsetY;
        _sizeFactor = map.SizeFactor;

        var ocean = OceanSpotIds();
        foreach (var row in LuminaSheets.FishingSpotSheet)
        {
            if (row.TerritoryType.RowId != territoryId || ocean.Contains(row.RowId) || (row.X == 0 && row.Z == 0) || row.Radius == 0)
                continue;
            var fish = new List<uint>();
            foreach (var item in row.Item)
                if (item.RowId != 0)
                    fish.Add(item.RowId);
            if (fish.Count == 0)
                continue;
            var name = row.PlaceName.ValueNullable?.Name.ExtractText() ?? $"Spot {row.RowId}";
            _spots.Add(new FishingSpotInfo(row.RowId, name, row.X, row.Z, row.Radius / RadiusDivisor, fish.ToArray()));
        }
    }
}
