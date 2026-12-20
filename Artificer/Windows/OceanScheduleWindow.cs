using Artificer.Application.Fishing;
using Artificer.Plugin;
using Artificer.Utils;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Artificer.Windows;

/// <summary>Ocean Fishing schedule: when to board for the ocean fish still missing from the Fishing Log.</summary>
public sealed partial class OceanScheduleWindow : Window, IDisposable
{
    private const int HorizonSlots = 12; // 24 h

    private readonly global::Artificer.Plugin.Plugin _plugin;
    private (long Slot, int Missing) _cacheKey = (long.MinValue, -1);
    private VoyageRow[] _voyages = [];
    private FishRow[] _fish = [];
    private bool _onlyMissing = true;
    private bool _blueOnly;

    // Caches estáticos: dados imutáveis das sheets; acessados somente pela main thread (Draw), sem sincronização.
    private static readonly Dictionary<uint, FishRef> FishRefs = [];
    private static readonly Dictionary<uint, string> WeatherNames = [];

    private sealed record FishRef(uint Id, string Name, ushort Icon, bool Blue);
    private sealed record StopRow(string Header, (FishRef Fish, bool SpectralOnly)[] Missing);
    private sealed record VoyageRow(OceanDeparture Departure, string Route, int Missing, int Blue, StopRow[] Stops);
    private sealed record FishRow(FishRef Fish, OceanChance? Chance, string? Weathers);

    public OceanScheduleWindow(global::Artificer.Plugin.Plugin plugin) : base("Ocean Fishing Schedule###ArtificerOceanSchedule")
    {
        _plugin = plugin;
        IsOpen = false;
        Size = new(560, 420);
        SizeCondition = ImGuiCond.FirstUseEver;
        _plugin.WindowSystem.AddWindow(this);
    }

    public override void PreDraw()  { base.PreDraw(); Theme.Push(); }
    public override void PostDraw() { Theme.Pop(); base.PostDraw(); }

    public void Dispose() => _plugin.WindowSystem.RemoveWindow(this);

    /// <summary>Recalculates the lists only when the boardable slot or the number of missing fish changes.</summary>
    private void RefreshCache(long nowMs)
    {
        var missing = OceanRouteTable.AllOceanFish().Where(id => !FishingLog.IsCaught(id)).ToHashSet();
        var key = (OceanSchedule.NextBoardableSlot(nowMs), missing.Count);
        if (key == _cacheKey)
            return;
        _cacheKey = key;
        _voyages = OceanSchedule.Upcoming(key.Item1, HorizonSlots, OceanRouteTable.RoutesAt).Select(d => BuildVoyage(d, missing)).ToArray();
        _fish = missing.Select(id => new FishRow(Ref(id),
                OceanSchedule.NextChance(id, key.Item1, OceanRouteTable.RoutesAt, OceanRoutes.Stops, OceanVoyage.TimeOf),
                WeathersText(id)))
            .OrderByDescending(f => f.Fish.Blue)
            .ThenBy(f => f.Chance?.Departure.Slot ?? long.MaxValue)
            .ThenBy(f => f.Chance?.Departure.Port)
            .ThenBy(f => f.Fish.Name, StringComparer.Ordinal)
            .ToArray();
    }

    private static VoyageRow BuildVoyage(OceanDeparture departure, HashSet<uint> missing)
    {
        var stops = OceanRoutes.Stops(departure.RouteId) ?? [];
        var rows = stops.Select(stop =>
        {
            var spectralOnly = OceanVoyage.SpectralOnlyFish(stop).ToHashSet();
            var fish = OceanVoyage.StopFish(stop)
                .Where(id => missing.Contains(id) && (OceanVoyage.TimeOf(id) & stop.Time) != FishOceanTime.Never)
                .Select(id => (Ref(id), spectralOnly.Contains(id)))
                .ToArray();
            return new StopRow($"{stop.Name} · {OceanVoyage.TimeName(stop.Time)}", fish);
        }).ToArray();
        var all = rows.SelectMany(r => r.Missing.Select(m => m.Fish)).DistinctBy(f => f.Id).ToArray();
        var route = stops.Count == 0 ? $"Route #{departure.RouteId}" : string.Join(" > ", stops.Select(s => s.Name));
        return new VoyageRow(departure, route, all.Length, all.Count(f => f.Blue), rows);
    }

    private static FishRef Ref(uint id)
    {
        if (!FishRefs.TryGetValue(id, out var fish))
        {
            var item = LuminaSheets.ItemSheet.GetRowOrDefault(id);
            FishRefs[id] = fish = new FishRef(id, item?.Name.ExtractText() ?? $"#{id}", item?.Icon ?? 0, OceanRoutes.IsBlue(id));
        }
        return fish;
    }

    private static string? WeathersText(uint id)
        => FishCatchData.Entries.TryGetValue(id, out var info) && info.Weathers is { Length: > 0 } weathers
            ? string.Join(", ", weathers.Select(WeatherName))
            : null;

    private static string WeatherName(uint id)
    {
        if (!WeatherNames.TryGetValue(id, out var name))
            WeatherNames[id] = name = LuminaSheets.WeatherSheet.GetRowOrDefault(id)?.Name.ExtractText() ?? $"#{id}";
        return name;
    }

    /// <summary>Local time: "HH:mm" today, "ddd HH:mm" on another day.</summary>
    private static string LocalTime(DateTimeOffset time)
    {
        var local = time.ToLocalTime();
        return local.Date == DateTime.Now.Date
            ? local.ToString("HH:mm", CultureInfo.InvariantCulture)
            : local.ToString("ddd HH:mm", CultureInfo.InvariantCulture);
    }

    private static string Countdown(DateTimeOffset until, long nowMs)
    {
        var left = TimeSpan.FromMilliseconds(Math.Max(0, until.ToUnixTimeMilliseconds() - nowMs));
        if (left.TotalDays >= 1)
            return $"{(int)left.TotalDays}d {left.Hours}h";
        return left.TotalHours >= 1 ? $"{(int)left.TotalHours}h {left.Minutes:00}m" : $"{Math.Max(1, (int)Math.Ceiling(left.TotalMinutes))}m";
    }

    private static string PortName(OceanPort port) => port == OceanPort.Limsa ? "Limsa" : "Kugane";
}
