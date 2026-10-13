using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public sealed record FishingSpotInfo(uint RowId, string Name, float X, float Z, float Radius, uint[] FishItemIds);

public static class FishingSpotLocator
{
    public static float WorldToMarker(float world, short offset, ushort sizeFactor)
        => (world + offset) * (sizeFactor / 100f) + 1024f;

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
