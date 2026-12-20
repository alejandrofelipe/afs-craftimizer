using System;
using System.Collections.Generic;
using System.Linq;
using Artificer.Utils;

namespace Artificer.Application.Fishing;

/// <summary>Game lookups the fish card needs (names, icons, inventory, equipped bait, weather, predator progress).</summary>
public readonly record struct FishCardSources(
    Func<uint, string> ItemName,
    Func<uint, uint> ItemIcon,
    Func<uint, int> Owned,
    uint EquippedBait,
    Func<uint, string> WeatherName,
    bool IntuitionActive,
    Func<(uint FishId, int Count)[], PredatorStatus[]> PredatorProgress);

/// <summary>Pure mapping from catch data + game state to the neutral <see cref="FishCardModel"/> drawn by Artificer.UI.</summary>
public static class FishCardBuilder
{
    public static FishCardModel Build(string name, uint iconId, int quantity, FishCatchInfo? info, FishCardSources src)
    {
        if (info == null)
            return new FishCardModel(name, iconId, quantity, null);

        var catchData = new FishCardCatch(
            Baits(info, src),
            info.MoochChain.Select(id => new FishCardMooch(src.ItemIcon(id), $"Mooch: {src.ItemName(id)}")).ToArray(),
            Tug(info.Tug), $"({FishCatchFormat.TugText(info.Tug)})", $"{info.Tug} bite",
            Hookset(info.Hookset), FishCatchFormat.HooksetName(info.Hookset),
            info.MultiHook,
            info.Lure == FishLure.None ? null : $"Lure: {info.Lure}",
            info.Snagging,
            ConditionsText(info, src.WeatherName),
            src.IntuitionActive,
            info.Predators is { Length: > 0 } predators
                ? src.PredatorProgress(predators).Select(p => new FishCardPredator(src.ItemName(p.FishId), p.Caught, p.Required)).ToArray()
                : []);
        return new FishCardModel(name, iconId, quantity, catchData);
    }

    /// <summary>Bait hover text, shared by the card and the spot bait bar.</summary>
    public static string BaitTooltip(string baitName, bool equipped, int owned)
    {
        var stateText = equipped ? "equipped" : owned > 0 ? $"in inventory ({owned})" : "not in inventory";
        return $"Bait: {baitName} — {stateText}";
    }

    /// <summary>"ET 01:00–02:00 · Fog, Rain (after Clear Skies)", or null without time or weather.</summary>
    public static string? ConditionsText(FishCatchInfo info, Func<uint, string> weatherName)
    {
        var parts = new List<string>();
        if (FishCatchFormat.TimeWindowText(info.TimeStart, info.TimeEnd) is { } time)
            parts.Add(time);
        if (info.Weathers is { Length: > 0 } weathers)
        {
            var text = string.Join(", ", weathers.Select(weatherName));
            if (info.PreviousWeathers is { Length: > 0 } prev)
                text += $" (after {string.Join(", ", prev.Select(weatherName))})";
            parts.Add(text);
        }
        return parts.Count == 0 ? null : string.Join(" · ", parts);
    }

    private static FishCardBait[] Baits(FishCatchInfo info, FishCardSources src)
    {
        if (info.BaitItemId == 0)
            return [];
        uint[] ids = [info.BaitItemId, .. info.AltBaits ?? []];
        // Duas iscas: missão que entrega as duas (a fonte não diz qual é a certa) ou isca por ponto (Junior Jinbei).
        var note = ids.Length > 1 ? $"\nBait: {string.Join(" or ", ids.Select(src.ItemName))}" : string.Empty;
        return ids.Select(id =>
        {
            var owned = src.Owned(id);
            var equipped = src.EquippedBait == id;
            var state = equipped ? FishBaitState.Equipped : owned > 0 ? FishBaitState.Owned : FishBaitState.Missing;
            return new FishCardBait(src.ItemIcon(id), state, BaitTooltip(src.ItemName(id), equipped, owned) + note);
        }).ToArray();
    }

    private static FishCardTug Tug(FishTug tug) => tug switch
    {
        FishTug.Weak => FishCardTug.Weak,
        FishTug.Strong => FishCardTug.Strong,
        FishTug.Legendary => FishCardTug.Legendary,
        _ => FishCardTug.Unknown,
    };

    private static FishCardHookset Hookset(FishHookset hookset) => hookset switch
    {
        FishHookset.Regular => FishCardHookset.Regular,
        FishHookset.Precise => FishCardHookset.Precise,
        FishHookset.Powerful => FishCardHookset.Powerful,
        FishHookset.Stellar => FishCardHookset.Stellar,
        _ => FishCardHookset.Unknown,
    };
}
