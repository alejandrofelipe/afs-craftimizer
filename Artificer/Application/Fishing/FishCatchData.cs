// Dados de captura derivados do GatherBuddy (Apache License 2.0)
// https://github.com/Ottermandias/GatherBuddy — GatherBuddy.GameData/Data/Fish/Data*.cs
// Extraído em 2026-08-31 (Cosmic, patch 7.5) e 2026-10-12 (jogo inteiro). Manter via diff a cada patch.
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public enum FishTug : byte { Weak, Strong, Legendary, Unknown = 255 }
public enum FishHookset : byte { Regular, Precise, Powerful, Stellar, Unknown = 255 }
public enum FishLure : byte { None, Modest, Ambitious }

/// <summary>Ocean Fishing time of day a fish can bite at (same flag values as GatherBuddy's <c>OceanTime</c>).</summary>
[System.Flags]
public enum FishOceanTime : byte
{
    Never = 0,
    Sunset = 0x01,
    Night = 0x02,
    Day = 0x04,
    Always = Sunset | Night | Day,
}

public sealed record FishCatchInfo(
    uint BaitItemId,
    uint[] MoochChain,
    FishTug Tug,
    FishHookset Hookset,
    byte MultiHook = 0,
    FishLure Lure = FishLure.None,
    (uint FishId, int Count)[]? Predators = null,
    ushort TimeStart = 0,
    ushort TimeEnd = 0,
    uint[]? Weathers = null,
    uint[]? PreviousWeathers = null,
    bool Snagging = false,
    uint[]? AltBaits = null,
    FishOceanTime OceanTime = FishOceanTime.Always);

public static class FishCatchFormat
{
    public static string TugText(FishTug tug) => tug switch
    {
        FishTug.Weak => "!",
        FishTug.Strong => "!!",
        FishTug.Legendary => "!!!",
        _ => "?",
    };

    public static string HooksetName(FishHookset h) => h switch
    {
        FishHookset.Regular => "Hook",
        FishHookset.Precise => "Precision Hookset",
        FishHookset.Powerful => "Powerful Hookset",
        FishHookset.Stellar => "Stellar Hookset",
        FishHookset.Unknown => "?",
        _ => "?",
    };

    public static string? TimeWindowText(ushort start, ushort end)
        => start == end ? null : $"ET {start / 60:00}:{start % 60:00}–{end / 60:00}:{end % 60:00}";
}

public static partial class FishCatchData
{
    // BaitItemId 0 = isca desconhecida na fonte GB; FishTug/FishHookset.Unknown = sem .Bite na fonte.
    // Peixes de missão Cosmic: isca = a entregue pela missão (WKSMissionUnit → WKSMissionSupplyItem → WKSItemInfo
    // → Item); quando a missão entrega duas, a segunda vai em AltBaits (qualquer uma das duas pode ser a certa).
    // Cada fonte é um array de pares (não dicionário) para que id duplicado dentro da expansão fique detectável.
    internal static IReadOnlyList<(string Expansion, (uint Id, FishCatchInfo Info)[] Data)> Sources { get; }

    public static IReadOnlyDictionary<uint, FishCatchInfo> Entries { get; }

    static FishCatchData()
    {
        Sources =
        [
            ("ARR", EntriesARR()),
            ("HW", EntriesHW()),
            ("SB", EntriesSB()),
            ("ShB", EntriesShB()),
            ("EW", EntriesEW()),
            ("DT", EntriesDT()),
        ];
        var merged = new Dictionary<uint, FishCatchInfo>();
        foreach (var (_, data) in Sources)
            foreach (var (id, info) in data)
                merged.TryAdd(id, info);
        Entries = merged;
    }
}