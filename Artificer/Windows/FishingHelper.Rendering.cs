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

    // Card pelo componente compartilhado do Artificer.UI (o mesmo da story "Fishing card" do UIStudio).
    private void DrawFishCard(uint itemId, string name, ushort iconId, int quantity)
    {
        var info = FishCatchData.Entries.TryGetValue(itemId, out var found) ? found : null;
        var card = FishCardBuilder.Build(name, iconId, quantity, info, new FishCardSources(
            ItemName,
            id => LuminaSheets.ItemSheet.GetRowOrDefault(id)?.Icon ?? 0u,
            _state.GetItemCount,
            _state.EquippedBait,
            WeatherName,
            _state.IntuitionActive,
            _state.GetPredatorProgress));
        ImGuiUtils.DrawFishCard(card, DrawItemIcon);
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
        => FishCardBuilder.BaitTooltip(ItemName(baitId), equipped, owned);

    private void DrawItemIcon(uint iconId, Vector2 size)
    {
        if (iconId == 0)
            ImGui.Dummy(size);
        else
            ImGui.Image(_plugin.IconManager.GetIconCached(iconId).Handle, size);
    }
}
