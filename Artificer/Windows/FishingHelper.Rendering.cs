using Artificer.Application.Fishing;
using Artificer.Plugin;
using Artificer.Utils;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Bindings.ImGui;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Artificer.Windows;

public sealed unsafe partial class FishingHelper
{
    // Caches estáticos: dados imutáveis das sheets; acessados somente pela main thread (Update/Draw), sem sincronização.
    private static readonly Dictionary<uint, string> ItemNames = [];
    private static readonly Dictionary<uint, string> WeatherNames = [];
    private static readonly Dictionary<uint, string?> ConditionsTexts = [];

    private static string ItemName(uint id)
    {
        if (!ItemNames.TryGetValue(id, out var name))
            ItemNames[id] = name = LuminaSheets.ItemSheet.GetRowOrDefault(id)?.Name.ExtractText() ?? $"#{id}";
        return name;
    }

    private static string WeatherName(uint id)
    {
        if (!WeatherNames.TryGetValue(id, out var name))
            WeatherNames[id] = name = LuminaSheets.WeatherSheet.GetRowOrDefault(id)?.Name.ExtractText() ?? $"#{id}";
        return name;
    }

    public override void Draw()
    {
        if (_oceanStop != null)
        {
            DrawOcean();
            return;
        }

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
            ImGuiUtils.DrawSectionHeader(_spotIsGuess ? "Likely spot" : "This spot", () =>
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                    ImGui.TextUnformatted(spot.Name);
                if (_spotIsGuess)
                    ImGuiUtils.HoveredTooltip("Nearest fishing spot in this zone. Confirmed when you cast your line.");
                DrawHideCaughtCheckbox();
            });
            DrawFishList(_spotFish);
        }
    }

    // Lista do ponto (v2) ou da parada (Ocean): barra de iscas, Hide caught, headers em collapse com pill e auto-abrir.
    private void DrawFishList(SpotFishEntry[] all)
    {
        // Sem alocação por frame com o filtro desligado; ligado, a lista é pequena (peixes do spot).
        IReadOnlyList<SpotFishEntry> shown = _plugin.Configuration.FishingHideCaught
            ? FishingLogFilter.Visible(all, f => f.Id, true, FishingLog.IsCaught)
            : all;
        DrawSpotBaits(shown);
        if (shown.Count == 0 && all.Length > 0)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted("All fish here are in your log");
        }
        if (_autoOpenPending)
        {
            // Arma por peixe: um header de missão/azul escondido pelo filtro abre quando reaparecer.
            _autoOpen.Arm(all.Where(f => f.IsMission || f.IsBlue).Select(f => f.Id));
            _autoOpenPending = false; // lista realmente desenhada: consome o gatilho
        }
        foreach (var fish in shown)
        {
            if ((fish.IsMission || fish.IsBlue) && _autoOpen.TakeOpen(fish.Id))
                ImGui.SetNextItemOpen(true, ImGuiCond.Always);
            var open = ImGui.CollapsingHeader(fish.Label);
            if (fish.IsMission)
            {
                ImGui.SameLine();
                ImGuiUtils.DrawBadgePill("mission", Colors.CosmicMission);
            }
            else if (fish.IsBlue)
            {
                ImGui.SameLine();
                ImGuiUtils.DrawBadgePill("blue", Colors.OceanBlue);
            }
            if (open)
            {
                using (ImRaii.PushIndent())
                    DrawFishCard(fish.Id, fish.Name, fish.Icon, 0);
            }
        }
    }

    // Checkbox compacto (FramePadding.Y 0 = altura de texto, alinhado ao label do header), alinhado à direita;
    // se o nome do spot não deixar espaço, quebra para a linha de baixo em vez de estourar a janela.
    private void DrawHideCaughtCheckbox()
    {
        const string label = "Hide caught";
        var style = ImGui.GetStyle();
        using var padding = ImRaii.PushStyle(ImGuiStyleVar.FramePadding, new Vector2(style.FramePadding.X, 0));
        var width = ImGui.GetFrameHeight() + style.ItemInnerSpacing.X + ImGui.CalcTextSize(label).X;

        ImGui.SameLine();
        var avail = ImGui.GetContentRegionAvail().X;
        if (avail >= width)
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + avail - width);
        else
            ImGui.NewLine();

        var hideCaught = _plugin.Configuration.FishingHideCaught;
        if (ImGui.Checkbox(label, ref hideCaught))
        {
            _plugin.Configuration.FishingHideCaught = hideCaught;
            _plugin.Configuration.Save();
        }
        ImGuiUtils.HoveredTooltip("Hide fish already registered in your Fishing Log.");
    }

    private void DrawFishCard(uint itemId, string name, ushort iconId, int quantity)
    {
        var iconSize = new Vector2(ImGui.GetFrameHeight());
        var gap = 6 * ImGuiHelpers.GlobalScale;

        DrawItemIcon(iconId, iconSize);
        ImGuiUtils.HoveredTooltip(name);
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
            if (ImGui.IsItemHovered())
                ImGuiUtils.Tooltip($"{info.Tug} bite");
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

        if (ConditionsText(itemId, info) is { } conditions)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextWrapped(conditions);
        }

        if (info.Predators is { Length: > 0 } predators)
            DrawPredators(predators);
    }

    private static string? ConditionsText(uint itemId, FishCatchInfo info)
    {
        if (!ConditionsTexts.TryGetValue(itemId, out var text))
            ConditionsTexts[itemId] = text = BuildConditionsText(info);
        return text;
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
            var predName = ItemName(p.FishId);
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
        var alts = info.AltBaits ?? [];
        // Duas iscas: missão que entrega as duas (a fonte não diz qual é a certa) ou peixe com isca por ponto (Junior Jinbei).
        var altNote = alts.Length == 0
            ? null
            : $"Bait: {string.Join(" or ", new[] { info.BaitItemId }.Concat(alts).Select(ItemName))}";
        DrawBaitWithState(info.BaitItemId, iconSize, altNote);
        foreach (var alt in alts)
        {
            ImGui.SameLine(0, gap);
            ImGui.AlignTextToFramePadding();
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted("/");
            ImGui.SameLine(0, gap);
            DrawBaitWithState(alt, iconSize, altNote);
        }

        foreach (var moochId in info.MoochChain)
        {
            ImGui.SameLine(0, gap);
            ImGui.AlignTextToFramePadding();
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted("→");
            ImGui.SameLine(0, gap);
            var moochItem = LuminaSheets.ItemSheet.GetRowOrDefault(moochId);
            DrawItemIcon(moochItem?.Icon ?? 0, iconSize);
            if (ImGui.IsItemHovered())
                ImGuiUtils.Tooltip($"Mooch: {ItemName(moochId)}");
        }
    }

    private void DrawBaitWithState(uint baitId, Vector2 iconSize, string? note)
    {
        var owned = _state.GetItemCount(baitId);
        var equipped = _state.EquippedBait == baitId;
        var (stateIcon, stateColor) = equipped
            ? (FontAwesomeIcon.Check, Colors.Good)
            : owned > 0
                ? (FontAwesomeIcon.Circle, Colors.TextMuted)
                : (FontAwesomeIcon.Times, Colors.Bad);
        var tooltip = note == null ? BaitTooltip(baitId, equipped, owned) : $"{BaitTooltip(baitId, equipped, owned)}\n{note}";

        DrawItemIcon(LuminaSheets.ItemSheet.GetRowOrDefault(baitId)?.Icon ?? 0, iconSize);
        if (ImGui.IsItemHovered())
            ImGuiUtils.Tooltip(tooltip);
        ImGui.SameLine(0, 2 * ImGuiHelpers.GlobalScale);
        ImGui.AlignTextToFramePadding();
        using (ImRaii.PushFont(UiBuilder.IconFont))
        using (ImRaii.PushColor(ImGuiCol.Text, stateColor))
            ImGui.TextUnformatted(stateIcon.ToIconString());
        if (ImGui.IsItemHovered())
            ImGuiUtils.Tooltip(tooltip);
    }

    // Barra de iscas do spot: iscas distintas dos peixes visíveis; moldura colorida pelo estoque, clique copia o nome.
    private void DrawSpotBaits(IReadOnlyList<SpotFishEntry> fish) => DrawBaitBar(fish.Select(f => f.Id));

    private void DrawBaitBar(IEnumerable<uint> fishIds)
    {
        var baits = FishingBaitSummary.Baits(
            fishIds,
            id => FishCatchData.Entries.TryGetValue(id, out var info) ? [info.BaitItemId, .. info.AltBaits ?? []] : []);
        if (baits.Count == 0)
            return;

        var scale = ImGuiHelpers.GlobalScale;
        var size = new Vector2(ImGui.GetFrameHeight() * 1.25f);
        var pad = new Vector2(3 * scale);
        var drawList = ImGui.GetWindowDrawList();
        for (var i = 0; i < baits.Count; i++)
        {
            var baitId = baits[i];
            if (i > 0)
            {
                ImGui.SameLine(0, 4 * scale);
                if (ImGui.GetContentRegionAvail().X < size.X)
                    ImGui.NewLine();
            }

            var owned = _state.GetItemCount(baitId);
            var equipped = _state.EquippedBait == baitId;
            var stockColor = FishingBaitSummary.Stock(owned) switch
            {
                BaitStock.Out => Colors.Bad,
                BaitStock.Low => Colors.Durability,
                _             => Colors.Good,
            };

            var pos = ImGui.GetCursorScreenPos();
            using (ImRaii.PushId((int)baitId))
            {
                if (ImGui.InvisibleButton("bait", size))
                {
                    ImGui.SetClipboardText(ItemName(baitId));
                    _copiedBaitId = baitId;
                    _copiedBaitAt = ImGui.GetTime();
                }
            }
            var hovered = ImGui.IsItemHovered();

            var iconId = LuminaSheets.ItemSheet.GetRowOrDefault(baitId)?.Icon ?? 0;
            if (iconId != 0)
                drawList.AddImage(_plugin.IconManager.GetIconCached(iconId).Handle, pos + pad, pos + size - pad);
            drawList.AddRect(pos, pos + size, ImGui.GetColorU32(stockColor), 3 * scale, ImDrawFlags.None, (equipped ? 3f : 1.5f) * scale);

            var count = owned.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var countPos = pos + size - ImGui.CalcTextSize(count) - new Vector2(2 * scale, 1 * scale);
            drawList.AddText(countPos + new Vector2(1 * scale), ImGui.GetColorU32(new Vector4(0, 0, 0, 1)), count);
            drawList.AddText(countPos, ImGui.GetColorU32(stockColor), count);

            if (hovered)
            {
                var copied = _copiedBaitId == baitId && ImGui.GetTime() - _copiedBaitAt < 1.5;
                ImGuiUtils.Tooltip(copied ? "Copied" : $"{BaitTooltip(baitId, equipped, owned)}\nClick to copy the name");
            }
        }
    }

    private static string BaitTooltip(uint baitId, bool equipped, int owned)
    {
        var stateText = equipped ? "equipped" : owned > 0 ? $"in inventory ({owned})" : "not in inventory";
        return $"Bait: {ItemName(baitId)} — {stateText}";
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

    private void DrawItemIcon(uint iconId, Vector2 size)
    {
        if (iconId == 0)
            ImGui.Dummy(size);
        else
            ImGui.Image(_plugin.IconManager.GetIconCached(iconId).Handle, size);
    }
}
