using System.Collections.Generic;
using System.Linq;
using Artificer.Plugin;
using Artificer.Utils;

namespace Artificer.Application.Fishing;

/// <summary>Ocean Fishing routes from the game sheets (IKDRoute → IKDSpot → FishingSpot). Main/framework thread only.</summary>
public static class OceanRoutes
{
    private const byte BlueFishRarity = 3; // os 13 peixes azuis do oceano (validado no dump das sheets)

    private static readonly Dictionary<uint, OceanStop[]?> Cache = [];
    private static readonly Dictionary<uint, bool> BlueCache = [];

    /// <summary>Stops of the route in voyage order (index = <c>CurrentZone</c>), or null when the route doesn't exist.</summary>
    public static IReadOnlyList<OceanStop>? Stops(uint routeId)
    {
        if (!Cache.TryGetValue(routeId, out var stops))
            Cache[routeId] = stops = Load(routeId);
        return stops;
    }

    public static bool IsBlue(uint fishId)
    {
        if (!BlueCache.TryGetValue(fishId, out var blue))
            BlueCache[fishId] = blue = LuminaSheets.ItemSheet.GetRowOrDefault(fishId)?.Rarity == BlueFishRarity;
        return blue;
    }

    private static OceanStop[]? Load(uint routeId)
    {
        if (routeId == 0 || LuminaSheets.IKDRouteSheet.GetRowOrDefault(routeId) is not { } route)
            return null;
        var stops = new List<OceanStop>();
        for (var z = 0; z < route.Spot.Count; z++)
        {
            if (route.Spot[z].ValueNullable is not { } spot || spot.RowId == 0)
                break;
            var time = z < route.Time.Count ? OceanVoyage.StopTime(route.Time[z].RowId) : FishOceanTime.Never;
            var name = spot.PlaceName.ValueNullable?.Name.ExtractText() ?? $"Stop {z + 1}";
            if (time == FishOceanTime.Never) // horário novo num patch: a parada não filtra nenhum peixe (Load roda 1× por rota)
                Log.Warning($"[OceanRoutes] Route {routeId} stop {z} ({name}) has unknown time {(z < route.Time.Count ? route.Time[z].RowId : 0)}; no fish will match it.");
            stops.Add(new OceanStop(name, time, spot.SpotMain.RowId, spot.SpotSub.RowId, Fish(spot.SpotMain.RowId), Fish(spot.SpotSub.RowId)));
        }
        return stops.Count == 0 ? null : stops.ToArray();
    }

    private static uint[] Fish(uint fishingSpotId)
        => LuminaSheets.FishingSpotSheet.GetRowOrDefault(fishingSpotId) is { } row
            ? row.Item.Where(i => i.RowId != 0).Select(i => i.RowId).ToArray()
            : [];
}
