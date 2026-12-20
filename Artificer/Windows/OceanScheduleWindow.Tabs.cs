using Artificer.Application.Fishing;
using Artificer.Utils;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using System;
using System.Linq;
using System.Numerics;

namespace Artificer.Windows;

public sealed partial class OceanScheduleWindow
{
    public override void Draw()
    {
        var nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        RefreshCache(nowMs);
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
            ImGui.TextUnformatted($"· closes in {Countdown(closes, nowMs)}");
        }
        else
        {
            var next = OceanSchedule.DepartureTime(OceanSchedule.NextBoardableSlot(nowMs));
            ImGui.TextUnformatted($"Next departure: {LocalTime(next)} (in {Countdown(next, nowMs)})");
        }
    }

    private void DrawVoyages(long nowMs)
    {
        ImGui.Checkbox("Only voyages with missing fish", ref _onlyMissing);
        var shown = _onlyMissing ? _voyages.Where(v => v.Missing > 0).ToArray() : _voyages;
        if (shown.Length == 0)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted("No voyages with missing fish in the next 24h");
            return;
        }
        foreach (var v in shown)
        {
            var d = v.Departure;
            var open = ImGui.CollapsingHeader(
                $"{LocalTime(d.Time)} · in {Countdown(d.Time, nowMs)}  {PortName(d.Port)}  {v.Route}###voy{d.Slot}{d.Port}");
            ImGui.SameLine();
            DrawMissingPills(v.Missing, v.Blue);
            if (!open)
                continue;
            using var indent = ImRaii.PushIndent();
            foreach (var stop in v.Stops)
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted, stop.Missing.Length == 0))
                    ImGui.TextUnformatted(stop.Missing.Length == 0 ? $"{stop.Header}: nothing missing" : stop.Header);
                using var fishIndent = ImRaii.PushIndent();
                foreach (var (fish, spectralOnly) in stop.Missing)
                    DrawFishName(fish, spectralOnly, null);
            }
        }
    }

    private void DrawFish(long nowMs)
    {
        ImGui.Checkbox("Blue only", ref _blueOnly);
        var shown = _blueOnly ? _fish.Where(f => f.Fish.Blue).ToArray() : _fish;
        if (shown.Length == 0)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted(_fish.Length == 0 ? "All ocean fish are in your log" : "All blue ocean fish are in your log");
            return;
        }
        using var table = ImRaii.Table("##oceanFish", 3, ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.BordersInnerH);
        if (!table)
            return;
        ImGui.TableSetupColumn("Fish", ImGuiTableColumnFlags.WidthStretch, 1.4f);
        ImGui.TableSetupColumn("Where", ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableSetupColumn("Next chance", ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableHeadersRow();
        foreach (var row in shown)
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            DrawFishName(row.Fish, row.Chance?.SpectralOnly ?? false, row.Weathers);
            ImGui.TableNextColumn();
            if (row.Chance is { } chance)
            {
                ImGui.TextUnformatted($"{chance.Stop.Name} · {OceanVoyage.TimeName(chance.Stop.Time)}");
                ImGui.TableNextColumn();
                ImGui.TextUnformatted($"{LocalTime(chance.Departure.Time)} (in {Countdown(chance.Departure.Time, nowMs)}) · {PortName(chance.Departure.Port)}");
            }
            else
            {
                ImGui.TableNextColumn();
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                    ImGui.TextUnformatted("No departure in the 12-day cycle");
            }
        }
    }

    private void DrawFishName(FishRef fish, bool spectralOnly, string? weathers)
    {
        var size = new Vector2(ImGui.GetTextLineHeight());
        if (fish.Icon == 0)
            ImGui.Dummy(size);
        else
            ImGui.Image(_plugin.IconManager.GetIconCached(fish.Icon).Handle, size);
        ImGui.SameLine();
        ImGui.TextUnformatted(fish.Name);
        if (fish.Blue)
        {
            ImGui.SameLine();
            ImGuiUtils.DrawBadgePill("blue", Colors.OceanBlue);
        }
        if (spectralOnly)
        {
            ImGui.SameLine();
            ImGuiUtils.DrawBadgePill("spectral", Colors.OceanBlue);
            ImGuiUtils.HoveredTooltip("Only bites during the spectral current, which may not appear on this voyage.");
        }
        if (weathers != null)
        {
            ImGui.SameLine();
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
