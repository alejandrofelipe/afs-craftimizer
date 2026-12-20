using Artificer.Utils;
using ImGuiNET;
using System.Numerics;

namespace Artificer.UIStudio.Stories;

/// <summary>Card de peixe do Fishing Helper — o mesmo componente que o plugin desenha (ImGuiUtils.DrawFishCard).</summary>
internal sealed class FishCardStory : IStory
{
    public string Category => "Molecules";
    public string Name     => "Fishing card";

    private static readonly FishCardBait Krill      = new(101, FishBaitState.Equipped, "Bait: Krill — equipped");
    private static readonly FishCardBait PlumpWorm  = new(102, FishBaitState.Owned, "Bait: Plump Worm — in inventory (12)\nBait: Krill or Plump Worm");
    private static readonly FishCardBait MissingLure = new(103, FishBaitState.Missing, "Bait: Versatile Lure — not in inventory\nBait: Plump Worm or Versatile Lure");

    private static FishCardCatch Catch(
        FishCardBait[]? baits = null, FishCardMooch[]? mooch = null,
        FishCardTug tug = FishCardTug.Weak, FishCardHookset hookset = FishCardHookset.Regular,
        int multiHook = 0, string? lure = null, bool snagging = false, string? conditions = null,
        bool intuition = false, FishCardPredator[]? predators = null)
    {
        var tugText = tug switch { FishCardTug.Weak => "(!)", FishCardTug.Strong => "(!!)", FishCardTug.Legendary => "(!!!)", _ => "(?)" };
        var hooksetText = hookset switch
        {
            FishCardHookset.Precise => "Precision Hookset",
            FishCardHookset.Powerful => "Powerful Hookset",
            FishCardHookset.Stellar => "Stellar Hookset",
            _ => "Hook",
        };
        return new FishCardCatch(baits ?? [Krill], mooch ?? [], tug, tugText, $"{tug} bite", hookset, hooksetText,
            multiHook, lure, snagging, conditions, intuition, predators ?? []);
    }

    private static readonly (string Label, FishCardModel Card)[] Presets =
    [
        ("Complete", new("Sothis", 201, 0, Catch(tug: FishCardTug.Strong, hookset: FishCardHookset.Precise,
            conditions: "ET 18:00–06:00 · Clear Skies, Fair Skies"))),
        ("Mission two baits", new("Junior Jinbei", 202, 0, Catch(baits: [PlumpWorm, MissingLure], hookset: FishCardHookset.Precise))),
        ("Mooch chain", new("Hafgufa", 203, 0, Catch(mooch: [new(301, "Mooch: Sea Butterfly"), new(302, "Mooch: Gladius")],
            tug: FishCardTug.Legendary, hookset: FishCardHookset.Stellar))),
        ("All pills", new("Shell Collector's Prize", 204, 0, Catch(tug: FishCardTug.Strong, hookset: FishCardHookset.Powerful,
            multiHook: 3, lure: "Lure: Ambitious", snagging: true))),
        ("Predators in progress", new("Elasmosaurus", 205, 0, Catch(tug: FishCardTug.Legendary, hookset: FishCardHookset.Powerful,
            predators: [new("Gladius", 1, 3), new("Shaggy Seadragon", 0, 1)]))),
        ("Predators done", new("Elasmosaurus", 205, 0, Catch(tug: FishCardTug.Legendary, hookset: FishCardHookset.Powerful,
            predators: [new("Gladius", 3, 3), new("Shaggy Seadragon", 1, 1)]))),
        ("Intuition active", new("Elasmosaurus", 205, 0, Catch(tug: FishCardTug.Legendary, hookset: FishCardHookset.Powerful,
            intuition: true, predators: [new("Gladius", 3, 3)]))),
        ("No catch data", new("Unknown Fish", 206, 0, null)),
        ("Unknown bait", new("Skybuilders' Grade 4 Fish", 0, 0, Catch(baits: []))),
        ("Long name", new("Ruby-scaled Ocean-going Grand Leviathan of the Northern Strait", 207, 3,
            Catch(tug: FishCardTug.Strong, hookset: FishCardHookset.Precise, multiHook: 2,
                conditions: "ET 04:00–08:00 · Rain, Showers, Thunderstorms (after Clouds, Fog)"))),
    ];

    private static readonly string[] PresetLabels = System.Array.ConvertAll(Presets, p => p.Label);

    private int _preset;
    private float _width = UIConstants.FishingHelperWidth;

    public void Draw()
    {
        ImGui.SetNextItemWidth(220);
        ImGui.Combo("Preset", ref _preset, PresetLabels, PresetLabels.Length);
        ImGui.SameLine(0, 16);
        ImGui.SetNextItemWidth(200);
        ImGui.SliderFloat("Largura", ref _width, 260, 700, "%.0f px");
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();

        // Child com a largura da janela do Fishing Helper (400 px no jogo), para ver a quebra das pills.
        if (ImGui.BeginChild("##fishcard", new Vector2(_width, 0), ImGuiChildFlags.Border))
            ImGuiUtils.DrawFishCard(Presets[_preset].Card, DrawPlaceholderIcon);
        ImGui.EndChild();
    }

    // Sem texturas do jogo: quadrado com cor derivada do id (0 = sem ícone, só o espaço).
    private static void DrawPlaceholderIcon(uint iconId, Vector2 size)
    {
        if (iconId != 0)
        {
            var pos = ImGui.GetCursorScreenPos();
            var hue = iconId * 0.618034f % 1f;
            ImGui.ColorConvertHSVtoRGB(hue, 0.55f, 0.85f, out var r, out var g, out var b);
            var drawList = ImGui.GetWindowDrawList();
            drawList.AddRectFilled(pos, pos + size, ImGui.GetColorU32(new Vector4(r, g, b, 1f)), 3f);
            drawList.AddRect(pos, pos + size, ImGui.GetColorU32(new Vector4(0, 0, 0, 0.6f)), 3f);
        }
        ImGui.Dummy(size);
    }
}
