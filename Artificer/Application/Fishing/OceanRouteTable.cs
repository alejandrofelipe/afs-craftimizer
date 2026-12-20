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
    private static (uint Limsa, uint Kugane)[]? _rows;
    private static uint[]? _allFish;

    private static (uint Limsa, uint Kugane)[] Rows
        => _rows ??= LuminaSheets.IKDRouteTableSheet.Select(r => (r.Route.RowId, r.Unknown0)).ToArray();

    /// <summary>Last voyage whose real route differed from the schedule (set by the in-boat check; shown by the window).</summary>
    public static (long Slot, uint Predicted, uint Actual)? LastMismatch { get; internal set; }

    public static (uint Limsa, uint Kugane) RoutesAt(int index)
        => index >= 0 && index < Rows.Length ? Rows[index] : (0, 0);

    /// <summary>Every fish that bites at some stop of a scheduled route (normal or spectral), distinct.</summary>
    public static IReadOnlyList<uint> AllOceanFish()
        => _allFish ??= Rows.SelectMany(r => new[] { r.Limsa, r.Kugane })
            .Where(r => r != 0)
            .Distinct()
            .SelectMany(r => OceanRoutes.Stops(r) ?? [])
            .SelectMany(OceanVoyage.StopFish)
            .Distinct()
            .ToArray();
}
