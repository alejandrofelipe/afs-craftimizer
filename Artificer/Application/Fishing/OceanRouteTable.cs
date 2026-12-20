using System.Collections.Generic;
using System.Linq;
using Artificer.Plugin;

namespace Artificer.Application.Fishing;

/// <summary>
/// Ocean Fishing schedule table from <c>IKDRouteTable</c> (144 rows = one 12-day loop): <c>Route</c> = Limsa voyage,
/// <c>Unknown0</c> = Kugane voyage. Main/framework thread only.
/// </summary>
public static class OceanRouteTable
{
    private const uint FirstRoute = 1, LastRoute = 21;

    private static (uint Limsa, uint Kugane)[]? _rows;
    private static uint[]? _allFish;

    public static (uint Limsa, uint Kugane) RoutesAt(int index)
    {
        _rows ??= LuminaSheets.IKDRouteTableSheet.Select(r => (r.Route.RowId, r.Unknown0)).ToArray();
        return index >= 0 && index < _rows.Length ? _rows[index] : (0, 0);
    }

    /// <summary>Every fish that bites at some ocean stop (normal or spectral), distinct.</summary>
    public static IReadOnlyList<uint> AllOceanFish()
        => _allFish ??= Enumerable.Range((int)FirstRoute, (int)(LastRoute - FirstRoute + 1))
            .SelectMany(r => OceanRoutes.Stops((uint)r) ?? [])
            .SelectMany(OceanVoyage.StopFish)
            .Distinct()
            .ToArray();
}
