using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

/// <summary>
/// A fishing spot. <see cref="X"/>, <see cref="Z"/> and <see cref="Radius"/> are all in map-marker space
/// (texture pixels of a 2048px map, where 1024 is the map center); <see cref="Radius"/> is already converted
/// from the raw sheet value (see <c>FishingSpots.RadiusDivisor</c>). <see cref="PlaceNameId"/> is the
/// <c>PlaceName</c> row the game reports in the cast log message.
/// </summary>
public sealed record FishingSpotInfo(uint RowId, string Name, float X, float Z, float Radius, uint[] FishItemIds, uint PlaceNameId = 0);

/// <summary>
/// Pure spot lookup in map-marker space (2048px map, 1024 = center). Convert world positions with
/// <see cref="WorldToMarker"/> before calling <see cref="FindNearest"/>.
/// </summary>
public static class FishingSpotLocator
{
    /// <summary>World coordinate → map-marker coordinate: <c>(world + offset) * sizeFactor / 100 + 1024</c>.</summary>
    public static float WorldToMarker(float world, short offset, ushort sizeFactor)
        => (world + offset) * (sizeFactor / 100f) + 1024f;

    /// <summary>Map-marker coordinate → world coordinate; exact inverse of <see cref="WorldToMarker"/>.</summary>
    public static float MarkerToWorld(float marker, short offset, ushort sizeFactor)
        => (marker - 1024f) / (sizeFactor / 100f) - offset;

    /// <summary>
    /// The territory's spot whose <c>PlaceName</c> is <paramref name="placeNameId"/> (as reported by the cast
    /// log message). Null when there is no match or more than one (ambiguous), mirroring AutoHook.
    /// </summary>
    public static FishingSpotInfo? FindByPlaceName(IReadOnlyList<FishingSpotInfo> spots, uint placeNameId)
    {
        if (placeNameId == 0)
            return null;
        FishingSpotInfo? found = null;
        for (var i = 0; i < spots.Count; i++)
        {
            if (spots[i].PlaceNameId != placeNameId)
                continue;
            if (found != null)
                return null;
            found = spots[i];
        }
        return found;
    }

    public static FishingSpotInfo? FindNearest(IReadOnlyList<FishingSpotInfo> spots, float x, float z, bool requireWithinRadius = true)
    {
        FishingSpotInfo? best = null;
        var bestScore = float.MaxValue;
        foreach (var spot in spots)
        {
            var dx = spot.X - x;
            var dz = spot.Z - z;
            var dist = MathF.Sqrt(dx * dx + dz * dz);
            if (requireWithinRadius)
            {
                if (dist > spot.Radius)
                    continue;
                var score = spot.Radius > 0 ? dist / spot.Radius : 0f;
                if (score < bestScore) { bestScore = score; best = spot; }
            }
            else if (dist < bestScore)
            {
                bestScore = dist;
                best = spot;
            }
        }
        return best;
    }
}
