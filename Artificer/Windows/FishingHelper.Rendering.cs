using Artificer.Application.Fishing;
using Artificer.Plugin;
using Artificer.Utils;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Bindings.ImGui;
using System.Linq;
using System.Numerics;

namespace Artificer.Windows;

public sealed unsafe partial class FishingHelper
{
    public override void Draw()
    {
        if (_mission is { } mission)
        {
            ImGuiUtils.DrawSectionHeader("Mission", () =>
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                    ImGui.TextUnformatted(mission.Name);
            });
            foreach (var fish in mission.Fish)
            {
                DrawFishCard(fish.ItemId, fish.Name, fish.IconId, fish.Quantity);
                ImGuiHelpers.ScaledDummy(4);
            }
        }

        if (_spot is { } spot)
        {
            ImGuiUtils.DrawSectionHeader("This spot", () =>
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                    ImGui.TextUnformatted(spot.Name);
            });
            var missionIds = _mission?.Fish.Select(f => f.ItemId).ToHashSet() ?? [];
            foreach (var id in spot.FishItemIds.OrderBy(id => missionIds.Contains(id) ? 0 : 1)) // OrderBy é estável
            {
                var item = LuminaSheets.ItemSheet.GetRowOrDefault(id);
                var name = item?.Name.ExtractText() ?? $"#{id}";
                var isMission = missionIds.Contains(id);
                if (isMission && _justEnteredSpot)
                    ImGui.SetNextItemOpen(true, ImGuiCond.Always);
                var open = ImGui.CollapsingHeader($"{name}##fish{spot.RowId}_{id}");
                if (isMission)
                {
                    ImGui.SameLine();
                    ImGuiUtils.DrawBadgePill("mission", Colors.CosmicMission);
                }
                if (open)
                {
                    using (ImRaii.PushIndent())
                        DrawFishCard(id, name, item?.Icon ?? 0, 0);
                }
            }
        }
    }

    private void DrawFishCard(uint itemId, string name, ushort iconId, int quantity)
    {
        var iconSize = new Vector2(ImGui.GetFrameHeight());
        var gap = 6 * ImGuiHelpers.GlobalScale;

        DrawItemIcon(iconId, iconSize, name);
        ImGui.SameLine(0, gap);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(name);
        if (quantity > 0)
        {
            ImGui.SameLine(0, gap);
            ImGui.AlignTextToFramePadding();
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted($"x{quantity}");
        }

        if (!FishCatchData.Entries.TryGetValue(itemId, out var info))
        {
            ImGuiUtils.DrawBadgePill("No catch data", Colors.TextMuted);
            return;
        }

        if (info.BaitItemId != 0)
            DrawBaitChain(info, iconSize);
        else
            ImGuiUtils.DrawBadgePill("Unknown bait", Colors.TextMuted);

        var first = true;
        if (info.Tug != FishTug.Unknown)
        {
            var tugColor = info.Tug switch
            {
                FishTug.Strong    => Colors.ConditionGood,
                FishTug.Legendary => Colors.ConditionExcellent,
                _                 => Colors.ConditionNormal,
            };
            using (ImRaii.PushColor(ImGuiCol.Text, tugColor))
                ImGui.TextUnformatted($"({FishCatchFormat.TugText(info.Tug)})");
            ImGuiUtils.HoveredTooltip($"{info.Tug} bite");
            first = false;
        }
        if (info.Hookset != FishHookset.Unknown)
        {
            var hooksetColor = info.Hookset switch
            {
                FishHookset.Precise  => Colors.ActionBuff,
                FishHookset.Powerful => Colors.Durability,
                FishHookset.Stellar  => Colors.CosmicActive,
                _                    => Colors.ConditionNormal,
            };
            FlowPill(FishCatchFormat.HooksetName(info.Hookset), hooksetColor, ref first);
        }
        if (info.MultiHook >= 2)
            FlowPill($"Multi Hook ×{info.MultiHook}", Colors.ActionBuff, ref first);
        if (info.Lure != FishLure.None)
            FlowPill($"Lure: {info.Lure}", Colors.Quality, ref first);
        if (info.Snagging)
            FlowPill("Snagging", Colors.Durability, ref first);

        if (BuildConditionsText(info) is { } conditions)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextWrapped(conditions);
        }

        if (info.Predators is { Length: > 0 } predators)
            DrawPredators(predators);
    }

    private static string? BuildConditionsText(FishCatchInfo info)
    {
        var parts = new System.Collections.Generic.List<string>();
        if (FishCatchFormat.TimeWindowText(info.TimeStart, info.TimeEnd) is { } time)
            parts.Add(time);
        if (info.Weathers is { Length: > 0 } weathers)
        {
            var text = string.Join(", ", weathers.Select(WeatherName));
            if (info.PreviousWeathers is { Length: > 0 } prev)
                text += $" (after {string.Join(", ", prev.Select(WeatherName))})";
            parts.Add(text);
        }
        return parts.Count == 0 ? null : string.Join(" · ", parts);
    }

    private static string WeatherName(uint id)
        => LuminaSheets.WeatherSheet.GetRowOrDefault(id)?.Name.ExtractText() ?? $"#{id}";

    private void DrawPredators((uint FishId, int Count)[] predators)
    {
        if (_state.IntuitionActive)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.Good))
                ImGui.TextUnformatted("Intuition active");
            return;
        }
        var width = ImGui.GetContentRegionAvail().X;
        foreach (var p in _state.GetPredatorProgress(predators))
        {
            var predName = LuminaSheets.ItemSheet.GetRowOrDefault(p.FishId)?.Name.ExtractText() ?? $"#{p.FishId}";
            if (p.Done)
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.Good))
                    ImGui.TextUnformatted($"Intuition: {predName} {p.Caught}/{p.Required}");
                continue;
            }
            ImGui.TextUnformatted($"Intuition: {predName} {p.Caught}/{p.Required}");
            ImGuiUtils.ProgressBar((float)p.Caught / p.Required, new Vector2(width, 6 * ImGuiHelpers.GlobalScale), fillColor: Colors.CosmicMission);
        }
    }

    private void DrawBaitChain(FishCatchInfo info, Vector2 iconSize)
    {
        var gap = 6 * ImGuiHelpers.GlobalScale;
        var baitItem = LuminaSheets.ItemSheet.GetRowOrDefault(info.BaitItemId);
        var baitName = baitItem?.Name.ExtractText() ?? $"#{info.BaitItemId}";
        var owned = _state.GetItemCount(info.BaitItemId);
        var equipped = _state.EquippedBait == info.BaitItemId;
        var (stateIcon, stateColor, stateText) = equipped
            ? (FontAwesomeIcon.Check, Colors.Good, "equipped")
            : owned > 0
                ? (FontAwesomeIcon.Circle, Colors.TextMuted, $"in inventory ({owned})")
                : (FontAwesomeIcon.Times, Colors.Bad, "not in inventory");
        var tooltip = $"Bait: {baitName} — {stateText}";

        DrawItemIcon(baitItem?.Icon ?? 0, iconSize, tooltip);
        ImGui.SameLine(0, 2 * ImGuiHelpers.GlobalScale);
        ImGui.AlignTextToFramePadding();
        using (ImRaii.PushFont(UiBuilder.IconFont))
        using (ImRaii.PushColor(ImGuiCol.Text, stateColor))
            ImGui.TextUnformatted(stateIcon.ToIconString());
        ImGuiUtils.HoveredTooltip(tooltip);

        foreach (var moochId in info.MoochChain)
        {
            ImGui.SameLine(0, gap);
            ImGui.AlignTextToFramePadding();
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted("→");
            ImGui.SameLine(0, gap);
            var moochItem = LuminaSheets.ItemSheet.GetRowOrDefault(moochId);
            DrawItemIcon(moochItem?.Icon ?? 0, iconSize, $"Mooch: {moochItem?.Name.ExtractText() ?? $"#{moochId}"}");
        }
    }

    // Pill que quebra a linha quando não cabe no espaço restante.
    private static void FlowPill(string text, Vector4 color, ref bool first)
    {
        if (!first)
        {
            ImGui.SameLine();
            if (ImGui.GetContentRegionAvail().X < ImGuiUtils.CalcBadgePillSize(text).X)
                ImGui.NewLine();
        }
        ImGuiUtils.DrawBadgePill(text, color);
        first = false;
    }

    private void DrawItemIcon(uint iconId, Vector2 size, string tooltip)
    {
        if (iconId == 0)
            ImGui.Dummy(size);
        else
            ImGui.Image(_plugin.IconManager.GetIconCached(iconId).Handle, size);
        ImGuiUtils.HoveredTooltip(tooltip);
    }
}
