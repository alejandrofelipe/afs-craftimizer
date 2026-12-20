using Artificer.Application.Fishing;
using Artificer.Utils;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using System;
using System.Linq;

namespace Artificer.Windows;

public sealed partial class OceanScheduleWindow
{
    public override void Draw()
    {
        var nowMs = OceanFishingReader.ServerNowMs();
        RefreshCache(nowMs);
        RefreshLabels(nowMs);
        DrawHeader(nowMs);

        using var bar = ImRaii.TabBar("##oceanScheduleTabs");
        if (!bar)
            return;
        using (var voyages = ImRaii.TabItem("Voyages"))
        {
            if (voyages)
                DrawVoyages(nowMs);
        }
        using (var fish = ImRaii.TabItem("Fish"))
        {
            if (fish)
                DrawFish(nowMs);
        }
    }

    private static void DrawHeader(long nowMs)
    {
        if (OceanSchedule.IsBoarding(nowMs))
        {
            var closes = OceanSchedule.DepartureTime(OceanSchedule.SlotAt(nowMs)).AddMilliseconds(OceanSchedule.BoardingMs);
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.Good))
                ImGui.TextUnformatted("Boarding now");
            ImGui.SameLine();
            ImGui.TextUnformatted($"· closes {Countdown(closes, nowMs)}");
        }
        else
        {
            var next = OceanSchedule.DepartureTime(OceanSchedule.NextBoardableSlot(nowMs));
            ImGui.TextUnformatted($"Next departure: {LocalTime(next)} ({Countdown(next, nowMs)})");
        }
        if (OceanRouteTable.LastMismatch is { } mismatch)
        {
            // Divergência vista no barco: a agenda pode estar desatualizada (epoch/tabela mudou num patch).
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.Durability))
                ImGui.TextWrapped($"Schedule may be outdated: the {LocalTime(OceanSchedule.DepartureTime(mismatch.Slot))} voyage did not follow the predicted route. Times below may be wrong.");
        }
    }

    private void DrawVoyages(long nowMs)
    {
        if (ImGui.Checkbox("Only voyages with missing fish", ref _onlyMissing))
            ApplyFilters();
        if (_shownVoyages.Length == 0)
        {
            ImGuiUtils.DrawEmptyState((int)FontAwesomeIcon.Ship, "No voyages with missing fish in the next 24h", "Turn off the filter to see every voyage.");
            return;
        }
        RefreshLabels(nowMs); // o filtro pode ter acabado de mudar
        for (var i = 0; i < _shownVoyages.Length; i++)
        {
            var v = _shownVoyages[i];
            // Cabeçalho curto (hora, contagem, porto) + pills: cabem em qualquer largura; a rota vai na linha de baixo.
            var open = ImGui.CollapsingHeader(_voyageLabels[i]);
            ImGui.SameLine();
            DrawMissingPills(v.Missing, v.Blue);
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextWrapped(v.Route);
            if (!open)
                continue;
            using var indent = ImRaii.PushIndent();
            foreach (var stop in v.Stops)
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted, stop.Missing.Length == 0))
                    ImGui.TextUnformatted(stop.Missing.Length == 0 ? $"{stop.Header}: nothing missing" : stop.Header);
                using var fishIndent = ImRaii.PushIndent();
                foreach (var (fish, spectralOnly, weathers) in stop.Missing)
                {
                    DrawFishName(fish);
                    if (spectralOnly || weathers != null)
                    {
                        ImGui.SameLine();
                        DrawChanceTags(spectralOnly, weathers);
                    }
                }
            }
        }
    }

    private void DrawFish(long nowMs)
    {
        if (ImGui.Checkbox("Blue only", ref _blueOnly))
            ApplyFilters();
        if (_shownFish.Length == 0)
        {
            ImGuiUtils.DrawEmptyState((int)FontAwesomeIcon.Fish, _fish.Length == 0 ? "All ocean fish are in your log" : "All blue ocean fish are in your log");
            return;
        }
        RefreshLabels(nowMs); // o filtro pode ter acabado de mudar
        using var table = ImRaii.Table("##oceanFish", 3, ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.BordersInnerH);
        if (!table)
            return;
        ImGui.TableSetupColumn("Fish", ImGuiTableColumnFlags.WidthStretch, 1.4f);
        ImGui.TableSetupColumn("Where", ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableSetupColumn("Next chance", ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableHeadersRow();
        for (var i = 0; i < _shownFish.Length; i++)
        {
            var row = _shownFish[i];
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            DrawFishName(row.Fish);
            ImGui.TableNextColumn();
            if (row.Chance is { } chance)
            {
                // Avisos de chance numa linha própria, para não serem cortados em nomes longos.
                ImGui.TextWrapped(row.Where);
                DrawChanceTags(chance.SpectralOnly, row.Weathers);
                ImGui.TableNextColumn();
                ImGui.TextWrapped(_fishNext[i]);
            }
            else
            {
                ImGui.TableNextColumn();
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                    ImGui.TextUnformatted("No departure in the 12-day cycle");
            }
        }
    }

    private static void DrawFishName(FishRef fish)
    {
        PluginImGuiUtils.DrawItemIcon(fish.Id, ImGui.GetTextLineHeight());
        ImGui.SameLine();
        ImGui.TextUnformatted(fish.Name);
        if (fish.Blue)
        {
            ImGui.SameLine();
            ImGuiUtils.DrawBadgePill("blue", Colors.OceanBlue);
        }
    }

    // Avisos de que a viagem só dá a CHANCE: "spectral" (depende da corrente) e "weather" (depende do clima).
    private static void DrawChanceTags(bool spectralOnly, string? weathers)
    {
        if (spectralOnly)
        {
            ImGuiUtils.DrawBadgePill("spectral", Colors.OceanBlue);
            ImGuiUtils.HoveredTooltip("Only bites during the spectral current, which may not appear on this voyage.");
            if (weathers != null)
                ImGui.SameLine();
        }
        if (weathers != null)
        {
            ImGuiUtils.DrawBadgePill("weather", Colors.Durability);
            ImGuiUtils.HoveredTooltip($"Needs weather: {weathers}");
        }
    }

    private static void DrawMissingPills(int missing, int blue)
    {
        if (missing == 0)
        {
            ImGuiUtils.DrawBadgePill("nothing missing", Colors.TextMuted);
            return;
        }
        ImGuiUtils.DrawBadgePill($"{missing} missing", Colors.Durability);
        if (blue > 0)
        {
            ImGui.SameLine();
            ImGuiUtils.DrawBadgePill($"{blue} blue", Colors.OceanBlue);
        }
    }
}
