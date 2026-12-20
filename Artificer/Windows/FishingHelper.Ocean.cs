using Artificer.Application.Fishing;
using Artificer.Plugin;
using Artificer.Utils;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Bindings.ImGui;
using System.Collections.Generic;
using System.Linq;

namespace Artificer.Windows;

// Modo Ocean: na viagem de Ocean Fishing, a parada atual (ponto normal ou espectral, filtrado pelo horário) e o
// resumo da próxima parada substituem as seções Mission/This spot.
public sealed unsafe partial class FishingHelper
{
    private static readonly FishOceanTime[] OceanTimesInOrder = [FishOceanTime.Day, FishOceanTime.Sunset, FishOceanTime.Night];

    private OceanStop? _oceanStop;
    private OceanStop? _oceanNext;
    private bool _oceanSpectral;
    private (uint Route, uint Zone, bool Spectral)? _oceanKey;
    private SpotFishEntry[] _oceanNow = [];
    private string[] _oceanOther = [];
    private long _checkedSlot = long.MinValue;

    // true = modo Ocean ativo neste frame (estado e caches atualizados).
    private bool UpdateOceanMode(Configuration config)
    {
        if (!config.EnableOceanFishingHelper
            || OceanFishingReader.Read() is not { } snap
            || OceanRoutes.Stops(snap.RouteId) is not { } stops
            || !OceanVoyage.IsActive(snap.RouteId, snap.Zone, stops.Count, snap.Finished))
        {
            _oceanStop = null;
            _oceanKey = null;
            return false;
        }

        _mission = null;
        _spot = null;
        var key = (snap.RouteId, snap.Zone, snap.Spectral);
        if (key != _oceanKey)
        {
            _oceanKey = key;
            RebuildOceanCaches(stops, snap);
            _autoOpenPending = true;
            _cacheSpotId = uint.MaxValue; // ao sair do barco, a v2 reconstrói o próprio cache (predadores incluídos)
        }

        CheckSchedulePrediction(snap.RouteId);

        // Chave por PARADA (ponto normal): ligar/desligar a corrente espectral não zera a contagem de predadores.
        _state.Update(_oceanStop!.NormalSpotId, _trackedPredators);
        return true;
    }

    // Conferência da agenda (v3.1): rota prevista para o slot × rota real, uma vez por slot. Divergência = epoch do
    // GatherBuddy ou ordem do IKDRouteTable mudou num patch.
    private void CheckSchedulePrediction(uint routeId)
    {
        var slot = OceanSchedule.SlotAt(System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        if (slot == _checkedSlot)
            return;
        _checkedSlot = slot;
        var predicted = OceanSchedule.PredictedRoute(slot, OceanSchedule.PortOf(routeId), OceanRouteTable.RoutesAt);
        if (predicted != routeId)
            Log.Warning($"[OceanSchedule] Predicted route {predicted} for slot {slot} ({OceanSchedule.DepartureTime(slot):u}), but the voyage is route {routeId}. The schedule epoch may need an update.");
    }

    private void RebuildOceanCaches(IReadOnlyList<OceanStop> stops, OceanFishingSnapshot snap)
    {
        var stop = stops[(int)snap.Zone];
        _oceanStop = stop;
        _oceanSpectral = snap.Spectral;
        _oceanNext = OceanVoyage.Next(stops, snap.Zone);

        var spotId = snap.Spectral ? stop.SpectralSpotId : stop.NormalSpotId;
        var (now, other) = OceanVoyage.SplitByTime(OceanVoyage.ActiveFish(stop, snap.Spectral), stop.Time, OceanVoyage.TimeOf);
        _oceanNow = now
            .OrderBy(id => OceanRoutes.IsBlue(id) ? 0 : 1) // OrderBy é estável
            .Select(id => MakeEntry(id, spotId, false, OceanRoutes.IsBlue(id)))
            .ToArray();
        _oceanOther = other.Select(id => $"{ItemName(id)} — {OceanTimesText(OceanVoyage.TimeOf(id))}").ToArray();
        _trackedPredators = TrackedPredators(OceanVoyage.StopFish(stop));
    }

    private void DrawOcean()
    {
        var stop = _oceanStop!;
        ImGuiUtils.DrawSectionHeader("Ocean Fishing", () =>
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted(stop.Name);
            DrawHideCaughtCheckbox();
        });
        // Horário e corrente numa linha própria: no cabeçalho não cabem nos 400px com nomes longos.
        using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
            ImGui.TextUnformatted(OceanVoyage.TimeName(stop.Time));
        if (_oceanSpectral)
        {
            ImGui.SameLine(0, 0);
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.OceanBlue))
                ImGui.TextUnformatted(" · Spectral current");
        }

        DrawFishList(_oceanNow);

        if (_oceanOther.Length > 0)
        {
            using var node = ImRaii.TreeNode($"Other times here: {_oceanOther.Length}##ocean_other");
            if (node)
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                {
                    foreach (var text in _oceanOther)
                        ImGui.TextUnformatted(text);
                }
            }
        }

        if (!_oceanSpectral)
        {
            // Só os peixes exclusivos do espectral: um que também sai no normal não é motivo para esperar a corrente.
            var (missing, blue) = OceanVoyage.Missing(OceanVoyage.SpectralOnlyFish(stop), stop.Time, OceanVoyage.TimeOf, FishingLog.IsCaught, OceanRoutes.IsBlue);
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextWrapped(missing == 0 ? "Spectral current here: nothing missing" : $"Spectral current here: {MissingText(missing, blue)}");
        }

        ImGui.Separator();
        if (_oceanNext is { } next)
        {
            var fish = OceanVoyage.StopFish(next);
            var (missing, blue) = OceanVoyage.Missing(fish, next.Time, OceanVoyage.TimeOf, FishingLog.IsCaught, OceanRoutes.IsBlue);
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextWrapped($"Next: {next.Name} · {OceanVoyage.TimeName(next.Time)} · {MissingText(missing, blue)}");
            // PushId: a mesma isca pode estar na barra da parada atual (ids dos botões não podem colidir).
            using (ImRaii.PushId("ocean_next"))
                DrawBaitBar(fish.Where(id => (OceanVoyage.TimeOf(id) & next.Time) != FishOceanTime.Never && !FishingLog.IsCaught(id)));
        }
        else
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted("Last stop");
        }
    }

    private static string MissingText(int missing, int blue)
        => blue > 0 ? $"{missing} missing ({blue} blue)" : $"{missing} missing";

    private static string OceanTimesText(FishOceanTime time)
        => string.Join('/', OceanTimesInOrder.Where(t => (time & t) != FishOceanTime.Never).Select(OceanVoyage.TimeName));
}
