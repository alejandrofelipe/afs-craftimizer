using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public enum OceanPort : byte { Limsa, Kugane }

/// <summary>One boat leaving a port in a schedule slot.</summary>
public readonly record struct OceanDeparture(long Slot, DateTimeOffset Time, OceanPort Port, uint RouteId);

/// <summary>Next departure whose route passes a stop where the fish can bite at that stop's time.</summary>
public sealed record OceanChance(OceanDeparture Departure, OceanStop Stop, bool SpectralOnly);

/// <summary>
/// Pure Ocean Fishing schedule: a 144-slot loop of 2-hour voyages (12 days) counted from GatherBuddy's
/// <c>OceanUptime.LoopTimestampEpoch</c>; slot N uses row <c>N mod 144</c> of <c>IKDRouteTable</c>.
/// </summary>
public static class OceanSchedule
{
    public const long EpochMs = 748_800_000L; // 1970-01-09 16:00 UTC (GatherBuddy)
    public const long SlotMs = 7_200_000L;    // 2 h
    public const long BoardingMs = 900_000L;  // 15 min de embarque a partir da saída
    public const int LoopSlots = 144;

    public static long SlotAt(long unixMs)
    {
        var offset = unixMs - EpochMs;
        var slot = offset / SlotMs;
        return offset < 0 && offset % SlotMs != 0 ? slot - 1 : slot;
    }

    public static DateTimeOffset DepartureTime(long slot) => DateTimeOffset.FromUnixTimeMilliseconds(EpochMs + slot * SlotMs);

    public static int TableIndex(long slot) => (int)(((slot % LoopSlots) + LoopSlots) % LoopSlots);

    public static bool IsBoarding(long unixMs) => unixMs - (EpochMs + SlotAt(unixMs) * SlotMs) < BoardingMs;

    /// <summary>The slot you can still board: the current one during boarding, else the next.</summary>
    public static long NextBoardableSlot(long unixMs) => IsBoarding(unixMs) ? SlotAt(unixMs) : SlotAt(unixMs) + 1;

    public static IEnumerable<OceanDeparture> Upcoming(long fromSlot, int slotCount, Func<int, (uint Limsa, uint Kugane)> routesAt)
    {
        for (var slot = fromSlot; slot < fromSlot + slotCount; slot++)
        {
            var (limsa, kugane) = routesAt(TableIndex(slot));
            var time = DepartureTime(slot);
            yield return new OceanDeparture(slot, time, OceanPort.Limsa, limsa);
            yield return new OceanDeparture(slot, time, OceanPort.Kugane, kugane);
        }
    }

    public static OceanChance? NextChance(uint fishId, long fromSlot, Func<int, (uint Limsa, uint Kugane)> routesAt,
        Func<uint, IReadOnlyList<OceanStop>?> stopsOf, Func<uint, FishOceanTime> timeOf)
    {
        var fishTime = timeOf(fishId);
        foreach (var departure in Upcoming(fromSlot, LoopSlots, routesAt))
        {
            if (stopsOf(departure.RouteId) is not { } stops)
                continue;
            foreach (var stop in stops)
            {
                if ((fishTime & stop.Time) == FishOceanTime.Never || !OceanVoyage.StopFish(stop).Contains(fishId))
                    continue;
                return new OceanChance(departure, stop, OceanVoyage.SpectralOnlyFish(stop).Contains(fishId));
            }
        }
        return null;
    }

    public static OceanPort PortOf(uint routeId) => routeId <= 12 ? OceanPort.Limsa : OceanPort.Kugane;

    public static uint PredictedRoute(long slot, OceanPort port, Func<int, (uint Limsa, uint Kugane)> routesAt)
    {
        var (limsa, kugane) = routesAt(TableIndex(slot));
        return port == OceanPort.Limsa ? limsa : kugane;
    }
}
