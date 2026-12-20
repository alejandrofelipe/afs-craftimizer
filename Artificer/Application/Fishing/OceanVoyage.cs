using System;
using System.Collections.Generic;
using System.Linq;

namespace Artificer.Application.Fishing;

/// <summary>One stop of an Ocean Fishing route: its time of day and the fish of the normal and spectral spots.</summary>
public sealed record OceanStop(string Name, FishOceanTime Time, uint NormalSpotId, uint SpectralSpotId, uint[] NormalFish, uint[] SpectralFish);

/// <summary>Pure Ocean Fishing voyage logic (no game state): stop time, catchable split, missing counts.</summary>
public static class OceanVoyage
{
    /// <summary>
    /// <c>IKDRoute.Time[zone]</c> row → time of day of the stop. Order derived from GatherBuddy's route setup
    /// (<c>SetupOceanRoutes</c>): 1 = Night, 2 = Day, 3 = Sunset.
    /// </summary>
    public static FishOceanTime StopTime(uint timeDefineRowId) => timeDefineRowId switch
    {
        1 => FishOceanTime.Night,
        2 => FishOceanTime.Day,
        3 => FishOceanTime.Sunset,
        _ => FishOceanTime.Never,
    };

    public static string TimeName(FishOceanTime time) => time switch
    {
        FishOceanTime.Day => "Day",
        FishOceanTime.Sunset => "Sunset",
        FishOceanTime.Night => "Night",
        _ => "Unknown",
    };

    /// <summary>Ocean time of a fish from the dataset; fish without an entry can bite at any time.</summary>
    public static FishOceanTime TimeOf(uint fishId)
        => FishCatchData.Entries.TryGetValue(fishId, out var info) ? info.OceanTime : FishOceanTime.Always;

    /// <summary>Splits the fish of a spot into those that can bite at the stop's time and the others (order kept).</summary>
    public static (List<uint> Now, List<uint> OtherTimes) SplitByTime(IEnumerable<uint> fish, FishOceanTime stopTime, Func<uint, FishOceanTime> timeOf)
    {
        List<uint> now = [], other = [];
        foreach (var id in fish)
            ((timeOf(id) & stopTime) != FishOceanTime.Never ? now : other).Add(id);
        return (now, other);
    }

    /// <summary>Fish catchable at the stop's time and not yet in the log, and how many of them are blue.</summary>
    public static (int Missing, int Blue) Missing(IEnumerable<uint> fish, FishOceanTime stopTime, Func<uint, FishOceanTime> timeOf,
        Func<uint, bool> isCaught, Func<uint, bool> isBlue)
    {
        int missing = 0, blue = 0;
        foreach (var id in fish)
        {
            if ((timeOf(id) & stopTime) == FishOceanTime.Never || isCaught(id))
                continue;
            missing++;
            if (isBlue(id))
                blue++;
        }
        return (missing, blue);
    }

    /// <summary>The voyage state points at a valid stop and the voyage is not over.</summary>
    public static bool IsActive(uint routeId, uint zone, int stopCount, bool finished)
        => routeId != 0 && !finished && zone < stopCount;

    /// <summary>Fish of the spot the current points at: spectral spot while the current is active, else the normal one.</summary>
    public static uint[] ActiveFish(OceanStop stop, bool spectral) => spectral ? stop.SpectralFish : stop.NormalFish;

    /// <summary>All fish of the stop (normal + spectral), each once — a fish can live in both spots (ex.: Junior Jinbei).</summary>
    public static List<uint> StopFish(OceanStop stop) => stop.NormalFish.Concat(stop.SpectralFish).Distinct().ToList();

    /// <summary>Fish only the spectral current gives (not catchable at the normal spot).</summary>
    public static List<uint> SpectralOnlyFish(OceanStop stop) => stop.SpectralFish.Except(stop.NormalFish).ToList();

    public static OceanStop? Next(IReadOnlyList<OceanStop> stops, uint zone)
        => zone + 1 < stops.Count ? stops[(int)zone + 1] : null;

    /// <summary>"nothing missing", "3 missing" or "3 missing (1 blue)".</summary>
    public static string MissingText(int missing, int blue)
        => missing == 0 ? "nothing missing" : blue > 0 ? $"{missing} missing ({blue} blue)" : $"{missing} missing";
}
