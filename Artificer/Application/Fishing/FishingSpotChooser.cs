using System;
using System.Numerics;

namespace Artificer.Application.Fishing;

/// <summary>
/// Decides which spot the "This spot" section shows. While fishing, only the spot confirmed by the cast
/// message. Before casting, if the game says you are at fishable water (<c>CanFish</c>): the last confirmed
/// spot when you are still where you cast it, otherwise the nearest spot of the zone as a guess.
/// </summary>
public static class FishingSpotChooser
{
    /// <summary>Distance (yalms) from the last cast position within which the cast spot still counts as confirmed.</summary>
    public const float SameSpotDistance = 20f;

    public static (FishingSpotInfo? Spot, bool IsGuess) Choose(
        bool fishing, bool canFish, FishingSpotInfo? castSpot, Vector2? castPosition, Vector2 playerPosition,
        Func<FishingSpotInfo?> nearest)
    {
        if (fishing)
            return (castSpot, false);
        if (!canFish)
            return (null, false);
        if (castSpot != null && castPosition is { } cast && Vector2.Distance(cast, playerPosition) <= SameSpotDistance)
            return (castSpot, false);
        return (nearest(), true);
    }
}
