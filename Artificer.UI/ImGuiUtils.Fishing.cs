using System;
using System.Numerics;

namespace Artificer.Utils;

// ── Fishing Helper: card de peixe ─────────────────────────────────────────────
// Desenhado pelo Fishing Helper (dados reais, montados por FishCardBuilder no plugin) e pela story
// "Fishing card" do UIStudio (dados de mentira). Cores e layout ficam aqui; o plugin só diz o tipo.

public enum FishBaitState : byte { Missing, Owned, Equipped }

public enum FishCardTug : byte { Unknown, Weak, Strong, Legendary }

public enum FishCardHookset : byte { Unknown, Regular, Precise, Powerful, Stellar }

/// <summary>Bait shown in the card: icon, inventory state and the full hover text.</summary>
public sealed record FishCardBait(uint IconId, FishBaitState State, string Tooltip);

public sealed record FishCardMooch(uint IconId, string Tooltip);

public sealed record FishCardPredator(string Name, int Caught, int Required)
{
    public bool Done => Caught >= Required;
}

/// <summary>Catch data of a fish. <see cref="Baits"/>[0] is the main bait, the rest are alternatives; empty = unknown bait.</summary>
public sealed record FishCardCatch(
    FishCardBait[] Baits,
    FishCardMooch[] Mooch,
    FishCardTug Tug, string TugText, string TugTooltip,
    FishCardHookset Hookset, string HooksetText,
    int MultiHook, string? Lure, bool Snagging,
    string? Conditions,
    bool IntuitionActive, FishCardPredator[] Predators);

/// <summary>Fish card model; <see cref="Catch"/> null = no catch data.</summary>
public sealed record FishCardModel(string Name, uint IconId, int Quantity, FishCardCatch? Catch);

public static partial class ImGuiUtils
{
    /// <summary>
    /// Draws a fish card: icon + name (+ xN), bait chain with state, mooch, tug, pills, conditions and predators.
    /// Icons are drawn by <paramref name="drawIcon"/> (iconId, size) — the plugin uses game textures, UIStudio placeholders.
    /// </summary>
    public static void DrawFishCard(FishCardModel card, Action<uint, Vector2> drawIcon)
    {
        var scale = UiServices.Current.GlobalScale;
        var iconSize = new Vector2(ImGui.GetFrameHeight());
        var gap = 6 * scale;

        drawIcon(card.IconId, iconSize);
        HoveredTooltip(card.Name);
        ImGui.SameLine(0, gap);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(card.Name);
        if (card.Quantity > 0)
        {
            ImGui.SameLine(0, gap);
            ImGui.AlignTextToFramePadding();
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted($"x{card.Quantity}");
        }

        if (card.Catch is not { } info)
        {
            DrawBadgePill("No catch data", Colors.TextMuted);
            return;
        }

        if (info.Baits.Length > 0)
            DrawFishBaitChain(info, iconSize, drawIcon, gap, scale);
        else
            DrawBadgePill("Unknown bait", Colors.TextMuted);

        var first = true;
        if (info.Tug != FishCardTug.Unknown)
        {
            var tugColor = info.Tug switch
            {
                FishCardTug.Strong    => Colors.ConditionGood,
                FishCardTug.Legendary => Colors.ConditionExcellent,
                _                     => Colors.ConditionNormal,
            };
            using (ImRaii.PushColor(ImGuiCol.Text, tugColor))
                ImGui.TextUnformatted(info.TugText);
            if (ImGui.IsItemHovered())
                Tooltip(info.TugTooltip);
            first = false;
        }
        if (info.Hookset != FishCardHookset.Unknown)
        {
            var hooksetColor = info.Hookset switch
            {
                FishCardHookset.Precise  => Colors.ActionBuff,
                FishCardHookset.Powerful => Colors.Durability,
                FishCardHookset.Stellar  => Colors.CosmicActive,
                _                        => Colors.ConditionNormal,
            };
            FlowPill(info.HooksetText, hooksetColor, ref first);
        }
        if (info.MultiHook >= 2)
            FlowPill($"Multi Hook ×{info.MultiHook}", Colors.ActionBuff, ref first);
        if (info.Lure != null)
            FlowPill(info.Lure, Colors.Quality, ref first);
        if (info.Snagging)
            FlowPill("Snagging", Colors.Durability, ref first);

        if (info.Conditions is { } conditions)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextWrapped(conditions);
        }

        if (info.Predators.Length > 0)
            DrawFishPredators(info, scale);
    }

    private static void DrawFishBaitChain(FishCardCatch info, Vector2 iconSize, Action<uint, Vector2> drawIcon, float gap, float scale)
    {
        for (var i = 0; i < info.Baits.Length; i++)
        {
            if (i > 0)
            {
                // Alternativas: missão que entrega duas iscas ou isca por ponto (Junior Jinbei).
                ImGui.SameLine(0, gap);
                ImGui.AlignTextToFramePadding();
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                    ImGui.TextUnformatted("/");
                ImGui.SameLine(0, gap);
            }
            DrawFishBait(info.Baits[i], iconSize, drawIcon, scale);
        }

        foreach (var mooch in info.Mooch)
        {
            ImGui.SameLine(0, gap);
            ImGui.AlignTextToFramePadding();
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.TextMuted))
                ImGui.TextUnformatted("→");
            ImGui.SameLine(0, gap);
            drawIcon(mooch.IconId, iconSize);
            if (ImGui.IsItemHovered())
                Tooltip(mooch.Tooltip);
        }
    }

    private static void DrawFishBait(FishCardBait bait, Vector2 iconSize, Action<uint, Vector2> drawIcon, float scale)
    {
        var (stateIcon, stateColor) = bait.State switch
        {
            FishBaitState.Equipped => (FontAwesomeIcon.Check, Colors.Good),
            FishBaitState.Owned    => (FontAwesomeIcon.Circle, Colors.TextMuted),
            _                      => (FontAwesomeIcon.Times, Colors.Bad),
        };

        drawIcon(bait.IconId, iconSize);
        if (ImGui.IsItemHovered())
            Tooltip(bait.Tooltip);
        ImGui.SameLine(0, 2 * scale);
        ImGui.AlignTextToFramePadding();
        using (ImRaii.PushFont(UiServices.Current.IconFont))
        using (ImRaii.PushColor(ImGuiCol.Text, stateColor))
            ImGui.TextUnformatted(stateIcon.ToIconString());
        if (ImGui.IsItemHovered())
            Tooltip(bait.Tooltip);
    }

    private static void DrawFishPredators(FishCardCatch info, float scale)
    {
        if (info.IntuitionActive)
        {
            using (ImRaii.PushColor(ImGuiCol.Text, Colors.Good))
                ImGui.TextUnformatted("Intuition active");
            return;
        }
        var width = ImGui.GetContentRegionAvail().X;
        foreach (var p in info.Predators)
        {
            if (p.Done)
            {
                using (ImRaii.PushColor(ImGuiCol.Text, Colors.Good))
                    ImGui.TextUnformatted($"Intuition: {p.Name} {p.Caught}/{p.Required}");
                continue;
            }
            ImGui.TextUnformatted($"Intuition: {p.Name} {p.Caught}/{p.Required}");
            ProgressBar((float)p.Caught / p.Required, new Vector2(width, 6 * scale), fillColor: Colors.CosmicMission);
        }
    }

    // Pill que quebra a linha quando não cabe no espaço restante.
    private static void FlowPill(string text, Vector4 color, ref bool first)
    {
        if (!first)
        {
            ImGui.SameLine();
            if (ImGui.GetContentRegionAvail().X < CalcBadgePillSize(text).X)
                ImGui.NewLine();
        }
        DrawBadgePill(text, color);
        first = false;
    }
}
