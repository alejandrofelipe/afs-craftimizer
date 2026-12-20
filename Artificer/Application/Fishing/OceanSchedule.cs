using System;
using System.Collections.Generic;
using System.Linq;

namespace Artificer.Application.Fishing;

public enum OceanPort : byte { Limsa, Kugane }

/// <summary>One boat leaving a port in a schedule slot.</summary>
public readonly record struct OceanDeparture(long Slot, DateTimeOffset Time, OceanPort Port, uint RouteId);

/// <summary>Next departure whose route passes a stop where the fish can bite at that stop's time.</summary>
public sealed record OceanChance(OceanDeparture Departure, OceanStop Stop, bool SpectralOnly);

/// <summary>Fish still missing at one stop of a voyage (stop time already applied).</summary>
public sealed record StopMissing(OceanStop Stop, (uint FishId, bool SpectralOnly)[] Fish);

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

    /// <summary>Per stop, the missing fish that bite at that stop's time; spectral-only flag per fish.</summary>
    public static StopMissing[] MissingByStop(IReadOnlyList<OceanStop> stops, IReadOnlySet<uint> missing, Func<uint, FishOceanTime> timeOf)
        => stops.Select(stop =>
        {
            var spectralOnly = OceanVoyage.SpectralOnlyFish(stop).ToHashSet();
            var fish = OceanVoyage.StopFish(stop)
                .Where(id => missing.Contains(id) && (timeOf(id) & stop.Time) != FishOceanTime.Never)
                .Select(id => (id, spectralOnly.Contains(id)))
                .ToArray();
            return new StopMissing(stop, fish);
        }).ToArray();

    /// <summary>Missing fish of a voyage, counted once even when two stops share it.</summary>
    public static (int Missing, int Blue) VoyageCount(IEnumerable<StopMissing> stops, Func<uint, bool> isBlue)
    {
        var all = stops.SelectMany(s => s.Fish.Select(f => f.FishId)).Distinct().ToArray();
        return (all.Length, all.Count(isBlue));
    }

    /// <summary>Fish tab order: blue first, then earliest chance (none last), Limsa before Kugane, then name.</summary>
    public static IEnumerable<T> OrderFish<T>(IEnumerable<T> rows, Func<T, bool> isBlue, Func<T, OceanChance?> chance, Func<T, string> name)
        => rows.OrderByDescending(isBlue)
            .ThenBy(r => chance(r)?.Departure.Slot ?? long.MaxValue)
            .ThenBy(r => chance(r)?.Departure.Port ?? OceanPort.Kugane)
            .ThenBy(name, StringComparer.Ordinal);

    /// <summary>"boarding now" once departed (the boardable slot), else "in 1h 05m" / "in 12m" / "in 2d 4h".</summary>
    public static string Countdown(long untilMs, long nowMs)
    {
        if (untilMs <= nowMs)
            return "boarding now";
        var left = TimeSpan.FromMilliseconds(untilMs - nowMs);
        if (left.TotalDays >= 1)
            return $"in {(int)left.TotalDays}d {left.Hours}h";
        return left.TotalHours >= 1 ? $"in {(int)left.TotalHours}h {left.Minutes:00}m" : $"in {Math.Max(1, (int)left.TotalMinutes)}m";
    }

    /// <summary>Order-independent key of a fish set: count plus a sum of mixed ids (another character with the same count differs).</summary>
    public static (int Count, ulong Hash) SetKey(IEnumerable<uint> ids)
    {
        var count = 0;
        ulong hash = 0;
        foreach (var id in ids)
        {
            count++;
            hash += Mix(id);
        }
        return (count, hash);
    }

    /// <summary>SplitMix64 finalizer: spreads one id over 64 bits for <see cref="SetKey"/>.</summary>
    public static ulong Mix(uint id)
    {
        var z = id + 0x9E3779B97F4A7C15UL;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    /// <summary>Local departure label: "HH:mm" today, "ddd HH:mm" within 6 days, "MMM d HH:mm" further out (no weekday ambiguity).</summary>
    public static string DateLabel(DateTime local, DateTime nowLocal)
    {
        var days = (local.Date - nowLocal.Date).Days;
        var format = days == 0 ? "HH:mm" : days is > 0 and <= 6 ? "ddd HH:mm" : "MMM d HH:mm";
        return local.ToString(format, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>Predicted route for the voyage's slot and port when it differs from the real one; null when they match.</summary>
    public static uint? RouteMismatch(long slot, uint actualRouteId, Func<int, (uint Limsa, uint Kugane)> routesAt)
    {
        var predicted = PredictedRoute(slot, PortOf(actualRouteId), routesAt);
        return predicted == actualRouteId ? null : predicted;
    }
}
