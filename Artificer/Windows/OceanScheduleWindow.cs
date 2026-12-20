using Artificer.Application.Fishing;
using Artificer.Plugin;
using Artificer.Utils;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Artificer.Windows;

/// <summary>Ocean Fishing schedule: when to board for the ocean fish still missing from the Fishing Log.</summary>
public sealed partial class OceanScheduleWindow : Window, IDisposable
{
    private const int HorizonSlots = 12; // 24 h

    private readonly global::Artificer.Plugin.Plugin _plugin;
    // Chave: slot embarcável + CONJUNTO de faltantes (contagem + hash; outro personagem com a mesma contagem difere)
    // + dia local (o rótulo "hoje"/dia da semana muda à meia-noite, que não cai na virada de slot em todo fuso).
    private (long Slot, int Count, ulong Hash, DateTime Day) _cacheKey = (long.MinValue, -1, 0, default);
    private VoyageRow[] _voyages = [];
    private FishRow[] _fish = [];
    private VoyageRow[] _shownVoyages = [];
    private FishRow[] _shownFish = [];
    private bool _onlyMissing = true;
    private bool _blueOnly;

    // Textos com contagem regressiva: refeitos 1× por segundo (não por frame) para as linhas visíveis pelo filtro.
    private long _labelSecond = long.MinValue;
    private string[] _voyageLabels = [];
    private string[] _fishNext = [];

    // Caches estáticos: dados imutáveis das sheets; acessados somente pela main thread (Draw), sem sincronização.
    private static readonly Dictionary<uint, FishRef> FishRefs = [];
    private static readonly Dictionary<uint, string> WeatherNames = [];

    private sealed record FishRef(uint Id, string Name, bool Blue);
    private sealed record StopRow(string Header, (FishRef Fish, bool SpectralOnly, string? Weathers)[] Missing);
    private sealed record VoyageRow(OceanDeparture Departure, string Route, int Missing, int Blue, StopRow[] Stops);
    private sealed record FishRow(FishRef Fish, OceanChance? Chance, string? Weathers, string Where);

    public OceanScheduleWindow(global::Artificer.Plugin.Plugin plugin) : base("Ocean Fishing Schedule###ArtificerOceanSchedule")
    {
        _plugin = plugin;
        IsOpen = false;
        Size = new(720, 480);
        SizeCondition = ImGuiCond.FirstUseEver;
        _plugin.WindowSystem.AddWindow(this);
    }

    public override void PreDraw()  { base.PreDraw(); Theme.Push(); }
    public override void PostDraw() { Theme.Pop(); base.PostDraw(); }

    public void Dispose() => _plugin.WindowSystem.RemoveWindow(this);

    /// <summary>Recalculates the lists only when the boardable slot, the set of missing fish or the local day changes.</summary>
    private void RefreshCache(long nowMs)
    {
        // Sem alocação por frame: conta e mistura os ids direto (o HashSet só nasce quando a chave muda).
        var all = OceanRouteTable.AllOceanFish();
        var count = 0;
        ulong hash = 0;
        for (var i = 0; i < all.Count; i++)
        {
            if (FishingLog.IsCaught(all[i]))
                continue;
            count++;
            hash += OceanSchedule.Mix(all[i]);
        }
        var key = (Slot: OceanSchedule.NextBoardableSlot(nowMs), Count: count, Hash: hash, Day: DateTime.Now.Date);
        if (key == _cacheKey)
            return;

        var missing = all.Where(id => !FishingLog.IsCaught(id)).ToHashSet();
        _voyages = OceanSchedule.Upcoming(key.Slot, HorizonSlots, OceanRouteTable.RoutesAt).Select(d => BuildVoyage(d, missing)).ToArray();
        var rows = missing.Select(id =>
        {
            var chance = OceanSchedule.NextChance(id, key.Slot, OceanRouteTable.RoutesAt, OceanRoutes.Stops, OceanVoyage.TimeOf);
            var where = chance == null ? string.Empty : $"{chance.Stop.Name} · {OceanVoyage.TimeName(chance.Stop.Time)}";
            return new FishRow(Ref(id), chance, WeathersText(id), where);
        });
        _fish = OceanSchedule.OrderFish(rows, f => f.Fish.Blue, f => f.Chance, f => f.Fish.Name).ToArray();
        ApplyFilters();
        _cacheKey = key; // só depois de montar: se falhar, o próximo frame tenta de novo
    }

    private void ApplyFilters()
    {
        _shownVoyages = _onlyMissing ? _voyages.Where(v => v.Missing > 0).ToArray() : _voyages;
        _shownFish = _blueOnly ? _fish.Where(f => f.Fish.Blue).ToArray() : _fish;
        _labelSecond = long.MinValue; // refaz os textos das linhas visíveis já neste frame
    }

    private void RefreshLabels(long nowMs)
    {
        var second = nowMs / 1000;
        if (second == _labelSecond)
            return;
        _labelSecond = second;
        _voyageLabels = _shownVoyages
            .Select(v => $"{LocalTime(v.Departure.Time)} · {Countdown(v.Departure.Time, nowMs)}  {PortName(v.Departure.Port)}###voy{v.Departure.Slot}{v.Departure.Port}")
            .ToArray();
        _fishNext = _shownFish
            .Select(f => f.Chance is { } c ? $"{LocalTime(c.Departure.Time)} ({Countdown(c.Departure.Time, nowMs)}) · {PortName(c.Departure.Port)}" : string.Empty)
            .ToArray();
    }

    private static VoyageRow BuildVoyage(OceanDeparture departure, HashSet<uint> missing)
    {
        var stops = OceanRoutes.Stops(departure.RouteId) ?? [];
        var byStop = OceanSchedule.MissingByStop(stops, missing, OceanVoyage.TimeOf);
        var rows = byStop.Select(s => new StopRow(
                $"{s.Stop.Name} · {OceanVoyage.TimeName(s.Stop.Time)}",
                s.Fish.Select(f => (Ref(f.FishId), f.SpectralOnly, WeathersText(f.FishId))).ToArray()))
            .ToArray();
        var (count, blue) = OceanSchedule.VoyageCount(byStop, OceanRoutes.IsBlue);
        // Rota compacta com o horário de cada parada: "Galadion Bay (N) > Southern Strait of Merlthor (D) > ...".
        var route = stops.Count == 0
            ? $"Route #{departure.RouteId}"
            : string.Join(" > ", stops.Select(s => $"{s.Name} ({OceanVoyage.TimeName(s.Time)[..1]})"));
        return new VoyageRow(departure, route, count, blue, rows);
    }

    private static FishRef Ref(uint id)
    {
        if (!FishRefs.TryGetValue(id, out var fish))
        {
            var item = LuminaSheets.ItemSheet.GetRowOrDefault(id);
            FishRefs[id] = fish = new FishRef(id, item?.Name.ExtractText() ?? $"#{id}", OceanRoutes.IsBlue(id));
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

    private static string LocalTime(DateTimeOffset time) => OceanSchedule.DateLabel(time.ToLocalTime().DateTime, DateTime.Now);

    private static string Countdown(DateTimeOffset until, long nowMs) => OceanSchedule.Countdown(until.ToUnixTimeMilliseconds(), nowMs);

    private static string PortName(OceanPort port) => port == OceanPort.Limsa ? "Limsa" : "Kugane";
}
