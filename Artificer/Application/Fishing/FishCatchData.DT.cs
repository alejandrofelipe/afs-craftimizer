// Dados de captura derivados do GatherBuddy (Apache License 2.0)
// https://github.com/Ottermandias/GatherBuddy — GatherBuddy.GameData/Data/Fish/Data7.0.cs..Data7.5.cs
// Extraído em 2026-08-31 (Cosmic) e 2026-10-12 (restante de DT; referência: patch 7.5). Manter via diff desses arquivos a cada patch.
// BaitItemId 0 = isca desconhecida na fonte GB (lacuna comunitária); sem .Bite na fonte => Tug/Hookset Unknown.
// Decisão 2026-08-31: incluir esses 98 peixes com sentinela em vez de excluir ou inventar dado; ver comentário de cada entry.
// 2026-12-19: os 97 peixes de missão Cosmic passaram a usar a isca ENTREGUE pela missão (dado do jogo: WKSMissionUnit →
// WKSMissionSupplyItem → WKSItemInfo → Item). Missão com duas iscas → a 2ª em AltBaits (wiki confirma "either bait" só
// para 483/491; nas demais a isca exata é desconhecida).
// Junior Jinbei: isca do Teamcraft (MIT, https://github.com/ffxiv-teamcraft/ffxiv-teamcraft, fishing-sources.json), extraída 2026-12-19.
// Spearfishing fora do escopo (blocos .Spear não entram). Peixes de Ocean Fishing incluídos (.Ocean → OceanTime);
// só os PONTOS de oceano são excluídos da detecção de ponto (FishingSpots).
// OceanTime: .Ocean do GB (extraído 2026-12-19); sem .Ocean = Always.
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public static partial class FishCatchData
{
    private static (uint Id, FishCatchInfo Info)[] EntriesDT() => [
    // ──────────────────── Sinus Ardorum (7.2x, missoes 451-544) ────────────────────
    (45693, new(45947, [], FishTug.Weak, FishHookset.Precise)), // Astacus Lamentorum (mission 451)
    (45694, new(45947, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Tilapia (mission 451)
    (45695, new(45947, [], FishTug.Weak, FishHookset.Precise)), // Lunar Blue Guppy (mission 451)
    (45696, new(45947, [], FishTug.Weak, FishHookset.Precise)), // Melancholia (mission 452)
    (45697, new(45947, [], FishTug.Weak, FishHookset.Precise)), // Hop-shrimp (mission 452)
    (45698, new(45947, [], FishTug.Weak, FishHookset.Precise)), // Blue Cichlid (mission 452)
    (45699, new(45947, [], FishTug.Weak, FishHookset.Precise)), // Bluemoon Loach (mission 453)
    (45700, new(45947, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Raiamas (mission 453)
    (45701, new(45947, [], FishTug.Strong, FishHookset.Powerful)), // Cobalt Eel (mission 453)
    (45702, new(45947, [], FishTug.Weak, FishHookset.Precise)), // Star Pleco (mission 454)
    (45703, new(45947, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Axolotl (mission 454)
    (45704, new(45947, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Catfish (mission 454)
    (45705, new(45948, [], FishTug.Weak, FishHookset.Precise)), // Astacus Lamentorum (mission 455)
    (45706, new(45948, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Peacock Bass (mission 455)
    (45707, new(45948, [], FishTug.Weak, FishHookset.Precise)), // Lunar Hemiodus (mission 455)
    (45708, new(45948, [], FishTug.Weak, FishHookset.Precise)), // Melancholia (mission 456)
    (45709, new(45948, [], FishTug.Strong, FishHookset.Powerful)), // High Noontide Oscar (mission 456)
    (45710, new(45948, [], FishTug.Strong, FishHookset.Powerful)), // Hopping Fish (mission 456)
    (45711, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Star Pleco (mission 457)
    (45712, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Grass Carp (mission 457)
    (45713, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lover's Staff (mission 457)
    (45714, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Nightscale (mission 457)
    (45715, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Astacus Lamentorum (mission 458)
    (45716, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Starcrier (mission 458)
    (45717, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Weepingeye (mission 458)
    (45718, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Eel (mission 458)
    (45719, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Bluemoon Loach (mission 459)
    (45720, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Raiamas (mission 459)
    (45721, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Salmon (mission 459)
    (45722, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Lunar Aetherlouse (mission 459)
    (45723, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Star Pleco (mission 460)
    (45724, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Pinkmoon Cichlid (mission 460)
    (45725, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Sole (mission 460)
    (45726, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // White Sturgeon (mission 460)
    (45727, new(45950, [], FishTug.Weak, FishHookset.Precise)), // Astacus Lamentorum (mission 461)
    (45728, new(45950, [], FishTug.Strong, FishHookset.Powerful)), // Starcrier (mission 461)
    (45729, new(45950, [], FishTug.Strong, FishHookset.Powerful)), // Weeping Cichlid (mission 461)
    (45730, new(45950, [], FishTug.Strong, FishHookset.Powerful)), // Yellowcheek (mission 461)
    (45731, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Bluemoon Loach (mission 462)
    (45732, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Raiamas (mission 462)
    (45733, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Hopping Star (mission 462)
    (45734, new(45949, [], FishTug.Weak, FishHookset.Precise)), // Blue-peppered Platy (mission 462)
    (45735, new(45949, [], FishTug.Weak, FishHookset.Precise, AltBaits: [45950])), // Melancholia (mission 463) — isca da missão: Cosmic Crane Fly ou Cosmoworm
    (45736, new(45949, [], FishTug.Strong, FishHookset.Powerful, AltBaits: [45950])), // Hopped-on Leaffish (mission 463) — isca da missão: Cosmic Crane Fly ou Cosmoworm
    (45737, new(45949, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Discus (mission 463)
    (45738, new(45950, [], FishTug.Weak, FishHookset.Precise)), // Solar Flarefish (mission 463)
    (45739, new(45952, [], FishTug.Weak, FishHookset.Precise)), // Moonrock Candy (mission 464)
    (45740, new(45952, [], FishTug.Strong, FishHookset.Powerful)), // Moongill (mission 464)
    (45741, new(45952, [], FishTug.Weak, FishHookset.Precise)), // Crowntail Betta (mission 464)
    (45742, new(45952, [], FishTug.Strong, FishHookset.Powerful)), // Speckled Pike (mission 464)
    (45743, new(45952, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Prismatic Fish (mission 464)
    (45744, new(45952, [], FishTug.Weak, FishHookset.Precise)), // Astacus Lamentorum (mission 465)
    (45745, new(45952, [], FishTug.Strong, FishHookset.Powerful)), // Starcrier (mission 465)
    (45746, new(45952, [], FishTug.Weak, FishHookset.Precise)), // Rainbow Tear (mission 465)
    (45747, new(45952, [], FishTug.Strong, FishHookset.Powerful)), // Ammoonite (mission 465)
    (45748, new(45952, [], FishTug.Legendary, FishHookset.Powerful)), // Lunar Coelacanth (mission 465)
    (45749, new(45954, [], FishTug.Weak, FishHookset.Precise, AltBaits: [45955])), // Moonrock Candy (mission 466) — isca da missão: Cosmic Tarantula ou Freshwater Arthrolure
    (45750, new(45955, [], FishTug.Strong, FishHookset.Powerful)), // Moongill (mission 466)
    (45751, new(45955, [], FishTug.Weak, FishHookset.Precise)), // Lunar Cabomba (mission 466)
    (45752, new(45954, [], FishTug.Strong, FishHookset.Powerful)), // Opal Eel (mission 466)
    (45753, new(45954, [], FishTug.Legendary, FishHookset.Powerful)), // Lunar Pirarucu (mission 466)
    (45754, new(45953, [], FishTug.Weak, FishHookset.Precise)), // Melancholia (mission 467)
    (45755, new(45953, [], FishTug.Weak, FishHookset.Precise)), // Mooncrystal Perch (mission 467)
    (45756, new(45953, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Prismfish (mission 467)
    (45757, new(45953, [], FishTug.Strong, FishHookset.Powerful)), // Gold Hopping Fish (mission 467)
    (45758, new(45953, [], FishTug.Legendary, FishHookset.Powerful)), // Lunar Bichir (mission 467)
    (45759, new(45957, [], FishTug.Weak, FishHookset.Precise)), // Lunar Scorpion (mission 468)
    (45760, new(45957, [], FishTug.Weak, FishHookset.Precise)), // Moonwhip (mission 468)
    (45761, new(45957, [], FishTug.Strong, FishHookset.Powerful)), // Polypus Arsenici (mission 468)
    (45762, new(45957, [], FishTug.Weak, FishHookset.Precise)), // Eolactoria (mission 468)
    (45763, new(45957, [], FishTug.Strong, FishHookset.Powerful)), // Raw Lunar Tourmaline (mission 468)
    (45764, new(45952, [], FishTug.Weak, FishHookset.Precise, AltBaits: [45953])), // Bluemoon Loach (mission 469) — isca da missão: Cosmolarva ou Lunar Larva
    (45765, new(45952, [], FishTug.Weak, FishHookset.Precise)), // Leaping Loach (mission 469)
    (45766, new(45953, [], FishTug.Weak, FishHookset.Precise)), // Lunar Bronze Pleco (mission 469)
    (45767, new(45952, [], FishTug.Strong, FishHookset.Powerful)), // Starry Stingray (mission 469)
    (45768, new(45953, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Lungfish (mission 469)
    (45769, new(45955, [], FishTug.Weak, FishHookset.Precise)), // Star Pleco (mission 470)
    (45770, new(45955, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Grass Carp (mission 470)
    (45771, new(45955, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Macrobrachium Lunaris (mission 470)
    (45772, new(45955, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4)), // Ataxite (mission 470)
    (45773, new(45956, [], FishTug.Weak, FishHookset.Precise)), // Lunar Scorpion (mission 471)
    (45774, new(45956, [], FishTug.Weak, FishHookset.Precise)), // Moonwhip (mission 471)
    (45775, new(45956, [], FishTug.Strong, FishHookset.Powerful)), // Polypus Arsenici (mission 471)
    (45776, new(45956, [], FishTug.Strong, FishHookset.Powerful)), // Wiwaxia (mission 471)
    (45777, new(45956, [], FishTug.Strong, FishHookset.Powerful)), // Atopodentatus (mission 471)
    (45778, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Melancholia (mission 472)
    (45779, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Mooncrystal Perch (mission 472)
    (45780, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Prismfish (mission 472)
    (45781, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Hopping Goby (mission 472)
    (45782, new(45959, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Lunar Wolffish (mission 472)
    (45783, new(45959, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(45782, 3)])), // Platinum Bichir (mission 472)
    (45784, new(45958, [], FishTug.Weak, FishHookset.Precise)), // Bluemoon Loach (mission 473)
    (45785, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Raiamas (mission 473)
    (45786, new(45958, [], FishTug.Weak, FishHookset.Precise)), // Preceptor Betta (mission 473)
    (45787, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Academician (mission 473)
    (45788, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Skipping Star (mission 473)
    (45789, new(45958, [], FishTug.Weak, FishHookset.Precise)), // Moonrock Candy (mission 474)
    (45790, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Moongill (mission 474)
    (45791, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Darkside Bass (mission 474)
    (45792, new(45958, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Lunar Sisterscale (mission 474)
    (45793, new(45958, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Grand Crowntail Betta (mission 474)
    (45794, new(45963, [], FishTug.Weak, FishHookset.Precise)), // Lunar Scorpion (mission 475)
    (45795, new(45963, [], FishTug.Weak, FishHookset.Precise)), // Moonwhip (mission 475)
    (45796, new(45963, [], FishTug.Strong, FishHookset.Powerful)), // Polypus Arsenici (mission 475)
    (45797, new(45963, [], FishTug.Weak, FishHookset.Precise)), // Broodingway (mission 475)
    (45798, new(45963, [], FishTug.Strong, FishHookset.Powerful)), // Galactic Haze (mission 475)
    (45799, new(45960, [], FishTug.Weak, FishHookset.Precise)), // Moonrock Candy (mission 476)
    (45800, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Moongill (mission 476)
    (45801, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Darkside Bass (mission 476)
    (45802, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Turtle (mission 476)
    (45803, new(45960, [], FishTug.Weak, FishHookset.Precise, Lure: FishLure.Modest)), // Dark Crowntail Betta (mission 476)
    (45826, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Astacus Lamentorum (mission 477)
    (45827, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Starcrier (mission 477)
    (45828, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Rainbow Tear (mission 477)
    (45829, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Dark Carp (mission 477)
    (45830, new(45959, [], FishTug.Strong, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Goldcheek (mission 477)
    (45820, new(45958, [], FishTug.Weak, FishHookset.Precise)), // Star Pleco (mission 478)
    (45821, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Grass Carp (mission 478)
    (45822, new(45958, [], FishTug.Weak, FishHookset.Precise)), // Moonlit Snakehead (mission 478)
    (45823, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Southeastern Pike (mission 478)
    (45824, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Lunarsword Snook (mission 478)
    (45825, new(45958, [], FishTug.Strong, FishHookset.Powerful)), // Lamentorum Garpike (mission 478)
    (45831, new(45964, [], FishTug.Weak, FishHookset.Precise)), // Ctenophora Lunaris (mission 479) — isca da missão: Cosmic Leech
    (45832, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Protomyke #721 (mission 479) — isca da missão: Cosmic Leech
    (45833, new(45964, [], FishTug.Weak, FishHookset.Precise)), // Argonauta Lunaris (mission 479) — isca da missão: Cosmic Leech
    (45834, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Nadirichthys (mission 479) — isca da missão: Cosmic Leech
    (45835, new(45964, [], FishTug.Strong, FishHookset.Unknown)), // Atolla Jellyfish (mission 479) — isca da missão: Cosmic Leech
    (45836, new(45962, [], FishTug.Weak, FishHookset.Precise, Weathers: [148])), // Arsenic Axolotl (mission 480)
    (45837, new(45962, [], FishTug.Strong, FishHookset.Powerful, Weathers: [148])), // Sunny Jellyfish (mission 480)
    (45838, new(45962, [], FishTug.Weak, FishHookset.Precise, Weathers: [148])), // Universal Darkfin (mission 480)
    (45839, new(45962, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [148])), // Etheirys Croppie (mission 480)
    (45840, new(45962, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4, Weathers: [148])), // Moon Mora (mission 480)
    (45865, new(45964, [], FishTug.Weak, FishHookset.Precise, Weathers: [49])), // Lunar Scorpion (mission 481)
    (45866, new(45964, [], FishTug.Weak, FishHookset.Precise, Weathers: [49])), // Moonwhip (mission 481)
    (45867, new(45964, [], FishTug.Strong, FishHookset.Powerful, Weathers: [49])), // Polypus Arsenici (mission 481)
    (45868, new(45964, [], FishTug.Weak, FishHookset.Precise, Weathers: [49])), // Arsenic Flower (mission 481)
    (45869, new(45964, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [49])), // Arsenic Salamander (mission 481)
    (45870, new(45964, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [49])), // Eyeballingway (mission 481)
    (45871, new(45958, [], FishTug.Weak, FishHookset.Precise, Weathers: [148])), // Moonrock Candy (mission 482)
    (45872, new(45958, [], FishTug.Weak, FishHookset.Precise, Weathers: [148])), // Lunar Platyfish (mission 482)
    (45873, new(45958, [], FishTug.Weak, FishHookset.Precise, Weathers: [148])), // Crenicichla Lunaris (mission 482)
    (45874, new(45958, [45873], FishTug.Strong, FishHookset.Powerful, Weathers: [148])), // Fullmoon Ray (mission 482)
    (45875, new(45958, [45873], FishTug.Strong, FishHookset.Powerful, Weathers: [148])), // Lunar Yellowfin (mission 482)
    (45876, new(45958, [45873], FishTug.Legendary, FishHookset.Powerful, Weathers: [148])), // Wayeater (mission 482)
    (45804, new(45962, [], FishTug.Weak, FishHookset.Precise, AltBaits: [45964])), // Lunar Scorpion (mission 483) — isca da missão: Stellar Worm ou Cosmic Leech
    (45805, new(45962, [], FishTug.Weak, FishHookset.Precise, AltBaits: [45964])), // Moonwhip (mission 483) — isca da missão: Stellar Worm ou Cosmic Leech
    (45806, new(45964, [], FishTug.Weak, FishHookset.Precise)), // Lunar Anemone (mission 483)
    (45807, new(45962, [], FishTug.Weak, FishHookset.Precise)), // Culter Arsenici (mission 483)
    (45808, new(45962, [], FishTug.Strong, FishHookset.Powerful)), // Lamentorum Regotoise (mission 483)
    (45809, new(45964, [], FishTug.Legendary, FishHookset.Powerful)), // Polypus Sulfuris (mission 483)
    (45841, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Star Pleco (mission 484)
    (45842, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Grass Carp (mission 484)
    (45843, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Moonlit Snakehead (mission 484)
    (45844, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Moonbeam (mission 484)
    (45845, new(45959, [45844], FishTug.Strong, FishHookset.Powerful)), // Moongate Cod (mission 484)
    (45846, new(45959, [45844, 45845], FishTug.Legendary, FishHookset.Powerful)), // Lunar Sturgeon (mission 484)
    (45810, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Bluemoon Loach (mission 485)
    (45811, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Raiamas (mission 485)
    (45812, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Preceptor Betta (mission 485)
    (45813, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Starcrystal Knife (mission 485)
    (45814, new(45959, [], FishTug.Legendary, FishHookset.Powerful)), // Bright Cobalt Eel (mission 485)
    (45847, new(45959, [], FishTug.Weak, FishHookset.Precise, AltBaits: [45960])), // Astacus Lamentorum (mission 486) — isca da missão: Lunar Baitbugs ou Stellar Salmon Roe
    (45848, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Teardrop Knifefish (mission 486)
    (45849, new(45959, [], FishTug.Weak, FishHookset.Precise, AltBaits: [45960])), // Weeping Crab (mission 486) — isca da missão: Lunar Baitbugs ou Stellar Salmon Roe
    (45850, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Silvermoon Tilapia (mission 486)
    (45851, new(45960, [], FishTug.Weak, FishHookset.Precise)), // Weeping Minnow (mission 486)
    (45877, new(45961, [], FishTug.Weak, FishHookset.Precise)), // Moonrock Candy (mission 487)
    (45878, new(45961, [], FishTug.Strong, FishHookset.Powerful)), // Moongill (mission 487)
    (45879, new(45961, [], FishTug.Strong, FishHookset.Powerful)), // Darkside Bass (mission 487)
    (45880, new(45961, [], FishTug.Weak, FishHookset.Precise)), // Opal Guppy (mission 487)
    (45881, new(45961, [], FishTug.Strong, FishHookset.Powerful)), // Harbor Fang (mission 487)
    (45882, new(45961, [], FishTug.Weak, FishHookset.Precise)), // Deepmoon Cabomba (mission 487)
    (45853, new(45960, [], FishTug.Weak, FishHookset.Precise)), // Melancholia (mission 488)
    (45857, new(45960, [], FishTug.Weak, FishHookset.Precise)), // Mooncrystal Perch (mission 488)
    (45854, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Prismfish (mission 488)
    (45855, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Hopping Flounder (mission 488)
    (45858, new(45960, [], FishTug.Weak, FishHookset.Precise)), // Cobalt Fish (mission 488)
    (45856, new(45960, [], FishTug.Legendary, FishHookset.Powerful)), // Galactic Flarefish (mission 488)
    (45883, new(45963, [], FishTug.Weak, FishHookset.Precise)), // Arsenic Axolotl (mission 489)
    (45884, new(45963, [], FishTug.Strong, FishHookset.Powerful)), // Sunny Jellyfish (mission 489)
    (45885, new(45963, [], FishTug.Weak, FishHookset.Precise)), // Universal Darkfin (mission 489)
    (45886, new(45963, [], FishTug.Strong, FishHookset.Powerful)), // Glimmerfish (mission 489)
    (45887, new(45963, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Lepopredator (mission 489)
    (45888, new(45963, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4)), // Soliclymenia (mission 489)
    (45815, new(45964, [], FishTug.Weak, FishHookset.Precise, TimeStart: 360, TimeEnd: 480)), // Lunar Scorpion (mission 490)
    (45816, new(45964, [], FishTug.Weak, FishHookset.Precise, TimeStart: 360, TimeEnd: 480)), // Moonwhip (mission 490)
    (45817, new(45964, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 360, TimeEnd: 480)), // Polypus Arsenici (mission 490)
    (45818, new(45964, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 360, TimeEnd: 480)), // Lunar Tadpole (mission 490)
    (45819, new(45964, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 360, TimeEnd: 480)), // Grand Atopodentatus (mission 490)
    (45859, new(45965, [], FishTug.Weak, FishHookset.Unknown, AltBaits: [45963])), // Lunar Goldfish (mission 491) — isca da missão: Aetherochem Arthrolure ou Cosmic Chimera Worm
    (45860, new(45965, [], FishTug.Strong, FishHookset.Unknown, AltBaits: [45963])), // Lunar Minnow (mission 491) — isca da missão: Aetherochem Arthrolure ou Cosmic Chimera Worm
    (45861, new(45963, [], FishTug.Strong, FishHookset.Powerful)), // Gleamingray (mission 491)
    (45862, new(45965, [], FishTug.Weak, FishHookset.Precise)), // Lunar Butterfly (mission 491)
    (45863, new(45965, [], FishTug.Legendary, FishHookset.Powerful)), // Lunar Seagrapes (mission 491)
    (45864, new(45963, [], FishTug.Legendary, FishHookset.Powerful)), // Fishingway (mission 491)
    (45889, new(45964, [], FishTug.Weak, FishHookset.Precise)), // Ctenophora Lunaris (mission 492) — isca da missão: Cosmic Leech
    (45890, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Protomyke #721 (mission 492) — isca da missão: Cosmic Leech
    (45891, new(45964, [], FishTug.Weak, FishHookset.Precise)), // Argonauta Lunaris (mission 492) — isca da missão: Cosmic Leech
    (45892, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Aetherial Sword (mission 492) — isca da missão: Cosmic Leech
    (45893, new(45964, [], FishTug.Legendary, FishHookset.Powerful)), // Moon Manta (mission 492) — isca da missão: Cosmic Leech
    (45894, new(45964, [], FishTug.Legendary, FishHookset.Powerful)), // Nadir Ambulocetus (mission 492) — isca da missão: Cosmic Leech
    (45907, new(45963, [], FishTug.Weak, FishHookset.Precise)), // Ctenophora Lunaris (mission 493) — isca da missão: Cosmic Chimera Worm
    (45908, new(45963, [], FishTug.Strong, FishHookset.Powerful)), // Protomyke #721 (mission 493) — isca da missão: Cosmic Chimera Worm
    (45909, new(45963, [], FishTug.Weak, FishHookset.Precise)), // Argonauta Lunaris (mission 493) — isca da missão: Cosmic Chimera Worm
    (45910, new(45963, [], FishTug.Strong, FishHookset.Powerful)), // Aetherial Sword (mission 493) — isca da missão: Cosmic Chimera Worm
    (45911, new(45963, [], FishTug.Legendary, FishHookset.Powerful)), // Macropinna (mission 493) — isca da missão: Cosmic Chimera Worm
    (45912, new(45963, [], FishTug.Legendary, FishHookset.Precise, MultiHook: 5)), // Deepmoon Seadragon (mission 493) — isca da missão: Cosmic Chimera Worm
    (45895, new(45964, [], FishTug.Weak, FishHookset.Precise)), // Lunar Scorpion (mission 494) — isca da missão: Cosmic Leech
    (45896, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Arsenical Proto-hropken (mission 494) — isca da missão: Cosmic Leech
    (45897, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Oil Eel (mission 494) — isca da missão: Cosmic Leech
    (45898, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Galactic Noise (mission 494) — isca da missão: Cosmic Leech
    (45899, new(45964, [], FishTug.Strong, FishHookset.Powerful)), // Onychodictyon (mission 494) — isca da missão: Cosmic Leech
    (45900, new(45964, [], FishTug.Weak, FishHookset.Precise, Lure: FishLure.Modest)), // Eolactoria Arsenici (mission 494) — isca da missão: Cosmic Leech
    (45901, new(45962, [], FishTug.Weak, FishHookset.Precise)), // Lunar Goldfish (mission 495) — isca da missão: Stellar Worm
    (45902, new(45962, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Minnow (mission 495) — isca da missão: Stellar Worm
    (45903, new(45962, [], FishTug.Weak, FishHookset.Precise)), // Lunar Glassfish (mission 495) — isca da missão: Stellar Worm
    (45904, new(45962, [], FishTug.Legendary, FishHookset.Powerful)), // Gleaming Deathworm (mission 495) — isca da missão: Stellar Worm
    (45905, new(45962, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Leanchoilia (mission 495) — isca da missão: Stellar Worm
    (45906, new(45962, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(45905, 3), (45903, 1)])), // Harpagofututor (mission 495) — isca da missão: Stellar Worm
    (45913, new(45961, [], FishTug.Weak, FishHookset.Precise)), // Star Pleco (mission 508)
    (45914, new(45961, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Grass Carp (mission 508)
    (45915, new(45961, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Catfish (mission 508)
    (45916, new(45961, [], FishTug.Legendary, FishHookset.Powerful)), // Lunar Longhair (mission 508)
    (45917, new(45961, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4)), // Heavy Ataxite (mission 508)
    (45918, new(45960, [], FishTug.Weak, FishHookset.Precise)), // Bluemoon Loach (mission 509)
    (45919, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Lunar Raiamas (mission 509)
    (45920, new(45960, [], FishTug.Weak, FishHookset.Precise)), // Preceptor Betta (mission 509)
    (45921, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Moonlit Carp (mission 509)
    (45922, new(45960, [], FishTug.Strong, FishHookset.Powerful)), // Hopping Lungfish (mission 509)
    (45923, new(45965, [], FishTug.Weak, FishHookset.Precise)), // Lunar Scorpion (mission 510)
    (45924, new(45965, [], FishTug.Weak, FishHookset.Precise)), // Moonwhip (mission 510)
    (45925, new(45965, [], FishTug.Strong, FishHookset.Powerful)), // Polypus Arsenici (mission 510)
    (45926, new(45965, [], FishTug.Weak, FishHookset.Precise)), // Darkside Shrimp (mission 510)
    (45927, new(45965, [], FishTug.Strong, FishHookset.Powerful)), // Stardust Octopus (mission 510)
    (45928, new(45965, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Raw Moonbright Tourmaline (mission 510)
    (45929, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Moonrock Candy (mission 511)
    (45930, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Moongill (mission 511)
    (45931, new(45959, [], FishTug.Strong, FishHookset.Powerful)), // Waxscale (mission 511)
    (45932, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Corydoras Lunaris (mission 511)
    (45933, new(45959, [], FishTug.Weak, FishHookset.Precise)), // Infinity Eel (mission 511)
    (45934, new(45959, [], FishTug.Legendary, FishHookset.Powerful)), // Hollow Eel (mission 511)
    (45935, new(45966, [], FishTug.Weak, FishHookset.Precise)), // Bluemoon Loach (mission 542)
    (45936, new(45966, [], FishTug.Strong, FishHookset.Powerful)), // Lamentorum Geayi (mission 542)
    (45937, new(45966, [], FishTug.Strong, FishHookset.Powerful)), // Moon Bluetail (mission 542)
    (45938, new(45967, [], FishTug.Weak, FishHookset.Precise)), // Melancholia (mission 543)
    (45939, new(45967, [], FishTug.Strong, FishHookset.Powerful)), // Sunken Drone (mission 543)
    (45945, new(45966, [], FishTug.Strong, FishHookset.Powerful)), // Moonlight Pleco (mission 544)
    (45946, new(45966, [], FishTug.Weak, FishHookset.Precise)), // Lunastone Pleco (mission 544)
    // ──────────────────── Phaenna (7.3x/7.4x, missoes 965-1369) ────────────────────
    (47422, new(47681, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Macrobrachium Phaennense (mission 965)
    (47423, new(47681, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Eelsplorer (mission 965)
    (47424, new(47681, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Lehr Brotula (mission 965)
    (47425, new(47681, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Glass Stitcher (mission 966)
    (47426, new(47681, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Glass Discus (mission 966)
    (47427, new(47681, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Opal Ammonite (mission 966)
    (47428, new(47681, [], FishTug.Weak, FishHookset.Precise)), // Pearl Shell (mission 967)
    (47429, new(47681, [], FishTug.Strong, FishHookset.Powerful)), // Cobalt Bijou (mission 967)
    (47430, new(47681, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Untitled Work No. 33 (mission 967)
    (47431, new(47682, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Macrobrachium Phaennense (mission 968)
    (47432, new(47682, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Eelsplorer (mission 968)
    (47433, new(47682, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Lehr Salamander (mission 968)
    (47434, new(47682, [], FishTug.Weak, FishHookset.Precise)), // Pearl Shell (mission 969)
    (47435, new(47682, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cobalt Bijou (mission 969)
    (47436, new(47682, [], FishTug.Weak, FishHookset.Precise)), // Lampwork Cucumber (mission 969)
    (47437, new(47682, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Glass Stitcher (mission 970)
    (47438, new(47682, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Biodome (mission 970)
    (47439, new(47682, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Roseveil Bijou (mission 970)
    (47440, new(47683, [], FishTug.Weak, FishHookset.Precise)), // Macrobrachium Phaennense (mission 971)
    (47441, new(47683, [], FishTug.Strong, FishHookset.Powerful)), // Eelsplorer (mission 971)
    (47442, new(47683, [], FishTug.Strong, FishHookset.Powerful)), // Dark Expanse Catfish (mission 971)
    (47443, new(47683, [], FishTug.Strong, FishHookset.Powerful)), // Light Expanse Catfish (mission 971)
    (47444, new(47683, [], FishTug.Weak, FishHookset.Precise)), // Glass Stitcher (mission 972)
    (47445, new(47683, [], FishTug.Strong, FishHookset.Powerful)), // Glass Jellyfish (mission 972)
    (47446, new(47683, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Untitled Work No. 11 (mission 972)
    (47447, new(47683, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Glass Ribbon-arm (mission 972)
    (47448, new(47684, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Macrobrachium Phaennense (mission 973)
    (47449, new(47684, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Eelsplorer (mission 973)
    (47450, new(47684, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cosmocaecilian (mission 973)
    (47451, new(47684, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Lehr Carp (mission 973)
    (47452, new(47684, [], FishTug.Weak, FishHookset.Precise)), // Glass Stitcher (mission 974)
    (47453, new(47684, [], FishTug.Weak, FishHookset.Precise)), // Glass Discus (mission 974)
    (47454, new(47684, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Phaenna's Arrow (mission 974)
    (47455, new(47684, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Boro Bead (mission 974)
    (47456, new(47685, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Macrobrachium Phaennense (mission 975)
    (47457, new(47685, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Eelsplorer (mission 975)
    (47458, new(47685, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Gymnarchus (mission 975)
    (47459, new(47685, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Inlay Ray (mission 975)
    (47460, new(47683, [], FishTug.Weak, FishHookset.Precise)), // Pearl Shell (mission 976)
    (47461, new(47683, [], FishTug.Strong, FishHookset.Powerful)), // Cobalt Bijou (mission 976)
    (47462, new(47683, [], FishTug.Weak, FishHookset.Precise)), // Bony Wraithfish (mission 976)
    (47463, new(47683, [], FishTug.Strong, FishHookset.Powerful)), // Emeraldback (mission 976)
    (47464, new(47684, [], FishTug.Weak, FishHookset.Precise, AltBaits: [47685])), // Pearl Shell (mission 977) — isca da missão: Cosmoworm ou Goocrawler
    (47465, new(47684, [], FishTug.Strong, FishHookset.Powerful, AltBaits: [47685])), // Cobalt Bijou (mission 977) — isca da missão: Cosmoworm ou Goocrawler
    (47466, new(47685, [], FishTug.Strong, FishHookset.Powerful)), // Sandblaster (mission 977)
    (47467, new(47685, [], FishTug.Weak, FishHookset.Precise)), // Opal Shell (mission 977)
    (47480, new(47686, [], FishTug.Weak, FishHookset.Precise)), // Frosted Shell (mission 978)
    (47481, new(47686, [], FishTug.Strong, FishHookset.Powerful)), // Untitled Work No. 98 (mission 978)
    (47482, new(47686, [], FishTug.Weak, FishHookset.Precise)), // Pendantfish (mission 978)
    (47483, new(47686, [], FishTug.Strong, FishHookset.Powerful)), // Hammerhead Antiblaster (mission 978)
    (47484, new(47686, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Isosceles Cobalt (mission 978)
    (47485, new(47687, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Glass Dahlia (mission 979)
    (47486, new(47687, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishy Jellyfish (mission 979)
    (47487, new(47687, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Glass Skeleton (mission 979)
    (47488, new(47687, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Blue Pane (mission 979)
    (47489, new(47687, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Crystallized Throwstone (mission 979)
    (47490, new(47689, [], FishTug.Weak, FishHookset.Precise)), // White Starburst (mission 980)
    (47491, new(47689, [], FishTug.Strong, FishHookset.Powerful)), // Skippingway (mission 980)
    (47492, new(47689, [], FishTug.Weak, FishHookset.Precise)), // Glass Coral (mission 980)
    (47493, new(47689, [], FishTug.Strong, FishHookset.Powerful)), // Sun-purpled Tapestry (mission 980)
    (47494, new(47689, [], FishTug.Legendary, FishHookset.Powerful)), // Lime Impesctor (mission 980)
    (47495, new(47687, [], FishTug.Weak, FishHookset.Precise)), // Kissing Counterfeit (mission 981)
    (47496, new(47687, [], FishTug.Weak, FishHookset.Precise)), // Float Cloud (mission 981)
    (47497, new(47687, [], FishTug.Strong, FishHookset.Powerful)), // Navy Coelacanth (mission 981)
    (47498, new(47687, [], FishTug.Strong, FishHookset.Powerful)), // Iceglass Gar (mission 981)
    (47499, new(47687, [], FishTug.Legendary, FishHookset.Powerful)), // Moonstone Mora (mission 981)
    (47500, new(47691, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 288 (mission 982)
    (47501, new(47691, [], FishTug.Weak, FishHookset.Precise)), // Desertingway (mission 982)
    (47502, new(47691, [], FishTug.Strong, FishHookset.Powerful)), // Goldflake Sandfish (mission 982)
    (47503, new(47691, [], FishTug.Weak, FishHookset.Precise)), // Sandglass Glob (mission 982)
    (47504, new(47691, [], FishTug.Strong, FishHookset.Powerful)), // Prismatic Moraine (mission 982)
    (47505, new(47689, [], FishTug.Weak, FishHookset.Precise)), // Glass Stitcher (mission 983)
    (47506, new(47686, [], FishTug.Weak, FishHookset.Precise)), // Glass Discus (mission 983)
    (47507, new(47689, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Isosceles Amethyst (mission 983)
    (47508, new(47686, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Iceglass Floe (mission 983)
    (47509, new(47689, [], FishTug.Strong, FishHookset.Powerful)), // Super Starburst (mission 983)
    (47510, new(47688, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Pearl Shell (mission 984)
    (47511, new(47688, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cobalt Bijou (mission 984)
    (47512, new(47688, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Kintsugi Chip (mission 984)
    (47513, new(47688, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Opalescent Stingship (mission 984)
    (47514, new(47690, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 288 (mission 985)
    (47515, new(47690, [], FishTug.Weak, FishHookset.Precise)), // Desertingway (mission 985)
    (47516, new(47690, [], FishTug.Strong, FishHookset.Powerful)), // Ammochronologist (mission 985)
    (47517, new(47690, [], FishTug.Strong, FishHookset.Powerful)), // Polarized Eel (mission 985)
    (47518, new(47690, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Quicksand Mantaroid (mission 985)
    (47519, new(47693, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Macrobrachium Phaennense (mission 986)
    (47520, new(47693, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Stellar Skink (mission 986)
    (47521, new(47693, [], FishTug.Strong, FishHookset.Powerful)), // Star Crabtain (mission 986)
    (47522, new(47693, [], FishTug.Weak, FishHookset.Precise)), // Lehr Killifish (mission 986)
    (47523, new(47693, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Doomed Voyager (mission 986)
    (47524, new(47693, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(47523, 2)])), // Bottom-layer (mission 986)
    (47525, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Potash Guppish (mission 987)
    (47526, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Aurora Shell (mission 987)
    (47527, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 66 (mission 987)
    (47528, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Imitation Engraver (mission 987)
    (47529, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Isosceles Pearl (mission 987)
    (47530, new(47692, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Pearl Shell (mission 988) — isca da missão: Blue Stardust
    (47531, new(47692, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cobalt Bijou (mission 988) — isca da missão: Blue Stardust
    (47532, new(47692, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Selenium Herring (mission 988) — isca da missão: Blue Stardust
    (47533, new(47692, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Codmonaut (mission 988) — isca da missão: Blue Stardust
    (47534, new(47692, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Opalite Impesctor (mission 988) — isca da missão: Blue Stardust
    (47535, new(47697, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 288 (mission 989)
    (47536, new(47697, [], FishTug.Weak, FishHookset.Precise)), // Desertingway (mission 989)
    (47537, new(47697, [], FishTug.Strong, FishHookset.Powerful)), // Gold Broochback (mission 989)
    (47538, new(47697, [], FishTug.Weak, FishHookset.Precise)), // Nitric Chelid (mission 989)
    (47539, new(47697, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Sunken Kite (mission 989)
    (47540, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Glass Dahlia (mission 990)
    (47541, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Fishy Jellyfish (mission 990)
    (47542, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Suspect Skeletonfish (mission 990)
    (47543, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Cobalt Glass Eel (mission 990)
    (47544, new(47695, [], FishTug.Legendary, FishHookset.Powerful)), // Cast Flowers (mission 990)
    (47556, new(47693, [], FishTug.Weak, FishHookset.Precise)), // White Starburst (mission 991)
    (47557, new(47693, [], FishTug.Strong, FishHookset.Powerful)), // Skippingway (mission 991)
    (47558, new(47693, [], FishTug.Weak, FishHookset.Precise)), // Glass Coral (mission 991)
    (47559, new(47693, [], FishTug.Strong, FishHookset.Powerful)), // Blown Bubble (mission 991)
    (47560, new(47693, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Cobalt Horn (mission 991)
    (47561, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Kissing Counterfeit (mission 992)
    (47562, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Float Cloud (mission 992)
    (47563, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Navy Coelacanth (mission 992)
    (47564, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Obsidian Mussel (mission 992)
    (47565, new(47695, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Glass Sculptor (mission 992)
    (47566, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Prismatic Cluster (mission 992)
    (47609, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Glass Guppish (mission 993) — isca da missão: Freshwater Arthrolure
    (47610, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Nyctichthys (mission 993) — isca da missão: Freshwater Arthrolure
    (47611, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Five-star Bijou (mission 993) — isca da missão: Freshwater Arthrolure
    (47612, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Capsule Castoff (mission 993) — isca da missão: Freshwater Arthrolure
    (47613, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Capsule Amber (mission 993) — isca da missão: Freshwater Arthrolure
    (47632, new(47697, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 288 (mission 994) — isca da missão: Dunefishing Arthrolure
    (47633, new(47697, [], FishTug.Weak, FishHookset.Precise)), // Desertingway (mission 994) — isca da missão: Dunefishing Arthrolure
    (47634, new(47697, [], FishTug.Weak, FishHookset.Precise)), // Sandglass Helm (mission 994) — isca da missão: Dunefishing Arthrolure
    (47635, new(47697, [], FishTug.Strong, FishHookset.Powerful)), // Reluctant Paperweight (mission 994) — isca da missão: Dunefishing Arthrolure
    (47636, new(47697, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Glass Vajrajaw (mission 994) — isca da missão: Dunefishing Arthrolure
    (47637, new(47697, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Saltpeter Rose (mission 994) — isca da missão: Dunefishing Arthrolure
    (47638, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Frosted Shell (mission 995)
    (47639, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Untitled Work No. 98 (mission 995)
    (47640, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Pendantfish (mission 995)
    (47641, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Amethyst Bijou (mission 995)
    (47642, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Frothfish (mission 995)
    (47643, new(47692, [], FishTug.Legendary, FishHookset.Powerful)), // Soda-blue Impesctor (mission 995)
    (47545, new(47694, [], FishTug.Weak, FishHookset.Precise)), // Frosted Shell (mission 996)
    (47546, new(47694, [], FishTug.Strong, FishHookset.Powerful)), // Untitled Work No. 98 (mission 996)
    (47547, new(47694, [], FishTug.Weak, FishHookset.Precise)), // Pendantfish (mission 996)
    (47548, new(47694, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 432 (mission 996)
    (47549, new(47694, [], FishTug.Strong, FishHookset.Powerful)), // Sodiment Licker (mission 996)
    (47550, new(47694, [], FishTug.Strong, FishHookset.Powerful)), // Soda-lime Streamer (mission 996)
    (47567, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Glass Dahlia (mission 997)
    (47568, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Fishy Jellyfish (mission 997)
    (47569, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Decorative Disc (mission 997)
    (47570, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Milky Irisfish (mission 997)
    (47571, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Applebrow (mission 997)
    (47572, new(47692, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Untitled Work No. 765 (mission 997)
    (47551, new(47693, [], FishTug.Weak, FishHookset.Precise)), // Glass Dahlia (mission 998)
    (47552, new(47693, [], FishTug.Strong, FishHookset.Powerful)), // Fishy Jellyfish (mission 998)
    (47553, new(47693, [], FishTug.Weak, FishHookset.Precise)), // Limingway (mission 998)
    (47554, new(47693, [], FishTug.Strong, FishHookset.Powerful)), // Gold Ruby Pansyfin (mission 998)
    (47555, new(47693, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Sinking Crystascute (mission 998)
    (47573, new(47694, [], FishTug.Weak, FishHookset.Precise)), // White Starburst (mission 999) — isca da missão: Stellar Salmon Roe
    (47574, new(47694, [], FishTug.Strong, FishHookset.Powerful)), // Skippingway (mission 999) — isca da missão: Stellar Salmon Roe
    (47575, new(47694, [], FishTug.Weak, FishHookset.Precise)), // Glass Coral (mission 999) — isca da missão: Stellar Salmon Roe
    (47576, new(47694, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Shallnot Shell (mission 999) — isca da missão: Stellar Salmon Roe
    (47577, new(47694, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(47576, 2)])), // Full-blown Bubble (mission 999) — isca da missão: Stellar Salmon Roe
    (47614, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Kissing Counterfeit (mission 1000)
    (47615, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Float Cloud (mission 1000)
    (47616, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Navy Coelacanths (mission 1000)
    (47617, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Filigree Floret (mission 1000)
    (47618, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Soda Mocktail (mission 1000)
    (47619, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Bubbling Impesctor (mission 1000)
    (47579, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Kissing Counterfeit (mission 1001)
    (47580, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Float Cloud (mission 1001)
    (47581, new(47692, [], FishTug.Strong, FishHookset.Powerful)), // Navy Coelacanth (mission 1001)
    (47582, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 345 (mission 1001)
    (47583, new(47692, [], FishTug.Weak, FishHookset.Precise)), // Royal Comet tail (mission 1001)
    (47584, new(47692, [], FishTug.Legendary, FishHookset.Powerful)), // Grim Impesctor (mission 1001)
    (47626, new(47694, [], FishTug.Weak, FishHookset.Precise)), // Bursting Anemone (mission 1002) — isca da missão: Stellar Salmon Roe
    (47627, new(47694, [], FishTug.Weak, FishHookset.Precise)), // Bubble Eater (mission 1002) — isca da missão: Stellar Salmon Roe
    (47628, new(47694, [], FishTug.Weak, FishHookset.Precise)), // Phainofly Fish (mission 1002) — isca da missão: Stellar Salmon Roe
    (47629, new(47694, [], FishTug.Strong, FishHookset.Powerful)), // Bubblegazer (mission 1002) — isca da missão: Stellar Salmon Roe
    (47630, new(47694, [], FishTug.Strong, FishHookset.Powerful)), // Cthonic Tapestry (mission 1002) — isca da missão: Stellar Salmon Roe
    (47631, new(47694, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Chasm Avatar (mission 1002) — isca da missão: Stellar Salmon Roe
    (47650, new(47699, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Shearclaw (mission 1003) — isca da missão: Fused Larva
    (47651, new(47699, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Bellows Crab (mission 1003) — isca da missão: Fused Larva
    (47652, new(47699, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Crimplouse (mission 1003) — isca da missão: Fused Larva
    (47653, new(47699, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Pipetongue (mission 1003) — isca da missão: Fused Larva
    (47654, new(47699, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Specious Shark <- ????? Garnet Seahorse???? (mission 1003) — isca da missão: Fused Larva
    (47655, new(47699, [], FishTug.Legendary, FishHookset.Precise, MultiHook: 4)), // Vent Impesctor (mission 1003) — isca da missão: Fused Larva
    (47668, new(47698, [], FishTug.Weak, FishHookset.Precise)), // Untitled Work No. 288 (mission 1004) — isca da missão: Gold Stardust
    (47669, new(47698, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Desertingway (mission 1004) — isca da missão: Gold Stardust
    (47670, new(47698, [], FishTug.Strong, FishHookset.Powerful)), // Mosaic Bricklayer (mission 1004) — isca da missão: Gold Stardust
    (47671, new(47698, [], FishTug.Legendary, FishHookset.Powerful)), // Sandglass Slasher (mission 1004) — isca da missão: Gold Stardust
    (47672, new(47698, [], FishTug.Strong, FishHookset.Powerful)), // Garbled Gar (mission 1004) — isca da missão: Gold Stardust
    (47673, new(47698, [], FishTug.Legendary, FishHookset.Powerful)), // Sandwyrm (mission 1004) — isca da missão: Gold Stardust
    (47656, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Glass Guppish (mission 1005) — isca da missão: Freshwater Arthrolure
    (47657, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Nyctichthys (mission 1005) — isca da missão: Freshwater Arthrolure
    (47658, new(47695, [], FishTug.Weak, FishHookset.Precise)), // False Tetraform (mission 1005) — isca da missão: Freshwater Arthrolure
    (47659, new(47695, [], FishTug.Strong, FishHookset.Powerful)), // Capsulette (mission 1005) — isca da missão: Freshwater Arthrolure
    (47660, new(47695, [], FishTug.Weak, FishHookset.Precise)), // Glass Nib (mission 1005) — isca da missão: Freshwater Arthrolure
    (47661, new(47695, [], FishTug.Strong, FishHookset.Powerful, Predators: [(47659, 3)])), // Encapsulated Impesctor (mission 1005) — isca da missão: Freshwater Arthrolure
    (47662, new(47699, [], FishTug.Weak, FishHookset.Precise)), // Shearclaw (mission 1006) — isca da missão: Fused Larva
    (47663, new(47699, [], FishTug.Weak, FishHookset.Precise)), // Bellows Crab (mission 1006) — isca da missão: Fused Larva
    (47664, new(47699, [], FishTug.Strong, FishHookset.Powerful)), // Crimplouse (mission 1006) — isca da missão: Fused Larva
    (47665, new(47699, [], FishTug.Strong, FishHookset.Powerful)), // Garnet Seahorse <- Why are u here, perhaps Specious Shark?! Seems to be confusion in fishcord too.... (mission 1006) — isca da missão: Fused Larva
    (47666, new(47699, [], FishTug.Legendary, FishHookset.Powerful)), // Confusing Catfusion (mission 1006) — isca da missão: Fused Larva
    (47667, new(47699, [], FishTug.Legendary, FishHookset.Powerful)), // Fused Animus (mission 1006) — isca da missão: Fused Larva
    (47674, new(47702, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Starfaring Goby (mission 1037)
    (47675, new(47702, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Initiative Trout (mission 1037)
    (47676, new(47702, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Faux Cloudfish (mission 1038) — isca da missão: Etheirys Ball
    (47677, new(47702, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Trailing Snailfish (mission 1038) — isca da missão: Etheirys Ball
    (47678, new(47703, [], FishTug.Weak, FishHookset.Precise)), // Bursting Anemone (mission 1039) — isca da missão: Freshwater Arthrolure
    (47679, new(47703, [], FishTug.Weak, FishHookset.Precise)), // Midnight Impression (mission 1039) — isca da missão: Freshwater Arthrolure
    (47680, new(47703, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Blue Starburst (mission 1039) — isca da missão: Freshwater Arthrolure
    (50090, new(50230, [], FishTug.Weak, FishHookset.Precise)), // Voyaging Loach (mission 1320)
    (50091, new(50230, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Trout (mission 1320)
    (50092, new(50230, [], FishTug.Weak, FishHookset.Precise)), // Inverted Whitefish (mission 1320)
    (50093, new(50230, [], FishTug.Weak, FishHookset.Precise)), // Inverted Skipper (mission 1321)
    (50094, new(50230, [], FishTug.Strong, FishHookset.Powerful)), // Site Sleeper (mission 1321)
    (50095, new(50230, [], FishTug.Strong, FishHookset.Powerful)), // Lithic Megaloach (mission 1321)
    (50096, new(50231, [], FishTug.Weak, FishHookset.Precise)), // Voyaging Loach (mission 1322)
    (50097, new(50231, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Trout (mission 1322)
    (50098, new(50231, [], FishTug.Strong, FishHookset.Powerful)), // Oizytrout (mission 1322)
    (50099, new(50231, [], FishTug.Weak, FishHookset.Precise)), // Inverted Skipper (mission 1323)
    (50100, new(50231, [], FishTug.Strong, FishHookset.Powerful)), // Site Sleeper (mission 1323)
    (50101, new(50231, [], FishTug.Weak, FishHookset.Precise)), // Inverse-eye (mission 1323)
    (50102, new(50232, [], FishTug.Weak, FishHookset.Precise)), // Voyaging Loach (mission 1324)
    (50103, new(50232, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Trout (mission 1324)
    (50104, new(50232, [], FishTug.Strong, FishHookset.Powerful)), // Oizys Catfish (mission 1324)
    (50105, new(50232, [], FishTug.Strong, FishHookset.Powerful)), // Foregone Sturgeon (mission 1324)
    (50106, new(50233, [], FishTug.Weak, FishHookset.Precise)), // Inverted Skipper (mission 1325)
    (50107, new(50233, [], FishTug.Strong, FishHookset.Powerful)), // Site Sleeper (mission 1325)
    (50108, new(50233, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Aoide (mission 1325)
    (50109, new(50233, [], FishTug.Weak, FishHookset.Precise)), // Megalith Axolotl (mission 1325)
    (50110, new(50233, [], FishTug.Weak, FishHookset.Precise)), // Voyaging Loach (mission 1326)
    (50111, new(50233, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Trout (mission 1326)
    (50112, new(50233, [], FishTug.Strong, FishHookset.Powerful)), // Foregone Goby (mission 1326)
    (50113, new(50233, [], FishTug.Strong, FishHookset.Powerful)), // Temporal Staff (mission 1326)
    (50114, new(50232, [], FishTug.Weak, FishHookset.Precise)), // Inverted Skipper (mission 1327)
    (50115, new(50232, [], FishTug.Strong, FishHookset.Powerful)), // Site Sleeper (mission 1327)
    (50116, new(50232, [], FishTug.Weak, FishHookset.Precise)), // Megalith Lithoshell (mission 1327)
    (50117, new(50232, [], FishTug.Strong, FishHookset.Powerful)), // Megalith Bichir (mission 1327)
    (50118, new(50236, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1328)
    (50119, new(50236, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Barracuda (mission 1328)
    (50120, new(50236, [], FishTug.Weak, FishHookset.Precise)), // Geras Crab (mission 1328)
    (50121, new(50236, [], FishTug.Strong, FishHookset.Powerful)), // Pole Shifter (mission 1328)
    (50122, new(50236, [], FishTug.Legendary, FishHookset.Powerful)), // Iron Longnose (mission 1328)
    (50123, new(50235, [], FishTug.Weak, FishHookset.Precise)), // Upside-down Squeaker (mission 1329)
    (50124, new(50235, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Lungfish (mission 1329)
    (50125, new(50235, [], FishTug.Weak, FishHookset.Precise)), // Frayed Wirefish (mission 1329)
    (50126, new(50235, [], FishTug.Strong, FishHookset.Powerful)), // Captivating Cap (mission 1329)
    (50127, new(50235, [], FishTug.Legendary, FishHookset.Powerful)), // Cameroceras (mission 1329)
    (50128, new(50238, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1330)
    (50129, new(50238, [], FishTug.Weak, FishHookset.Precise)), // Magnetic Clam (mission 1330)
    (50130, new(50238, [], FishTug.Strong, FishHookset.Powerful)), // Calciferous Squid (mission 1330)
    (50131, new(50238, [], FishTug.Strong, FishHookset.Powerful)), // Geras Nautilus (mission 1330)
    (50132, new(50238, [], FishTug.Legendary, FishHookset.Powerful)), // Pseudoshark (mission 1330)
    (50133, new(50234, [], FishTug.Weak, FishHookset.Precise)), // Upside-down Squeaker (mission 1331)
    (50134, new(50234, [], FishTug.Weak, FishHookset.Precise)), // Upside-down Minnow (mission 1331)
    (50135, new(50234, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Tilapia (mission 1331)
    (50136, new(50234, [], FishTug.Strong, FishHookset.Powerful)), // Oizyshrimp (mission 1331)
    (50137, new(50234, [], FishTug.Legendary, FishHookset.Powerful)), // Oizys Bullion (mission 1331)
    (50138, new(50237, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1332)
    (50139, new(50237, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Barracuda (mission 1332)
    (50140, new(50237, [], FishTug.Weak, FishHookset.Precise)), // Geras Seahorse (mission 1332)
    (50141, new(50237, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Rocky Sunfish (mission 1332)
    (50142, new(50240, [], FishTug.Weak, FishHookset.Precise)), // Upside-down Squeaker (mission 1333)
    (50143, new(50240, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Lungfish (mission 1333)
    (50144, new(50240, [], FishTug.Strong, FishHookset.Powerful)), // Wronghair Catfish (mission 1333)
    (50145, new(50240, [], FishTug.Weak, FishHookset.Precise)), // Gravity Core (mission 1333)
    (50146, new(50240, [], FishTug.Legendary, FishHookset.Powerful)), // Pseudomander (mission 1333)
    (50147, new(50240, [], FishTug.Legendary, FishHookset.Powerful)), // Collapsed Sucker (mission 1333)
    (50148, new(50239, [], FishTug.Weak, FishHookset.Precise)), // Upside-down Squeaker (mission 1334)
    (50149, new(50239, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Lungfish (mission 1334)
    (50150, new(50239, [], FishTug.Weak, FishHookset.Precise)), // Magnetic Shell (mission 1334)
    (50151, new(50239, [50150], FishTug.Strong, FishHookset.Powerful)), // Pseudogar (mission 1334)
    (50152, new(50239, [50150], FishTug.Legendary, FishHookset.Powerful)), // Magnetite Skink (mission 1334)
    (50153, new(50243, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1335)
    (50154, new(50243, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Barracuda (mission 1335)
    (50155, new(50243, [], FishTug.Weak, FishHookset.Precise)), // Vacuum Worm (mission 1335)
    (50156, new(50243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Pseudocrab (mission 1335)
    (50157, new(50243, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Ancient Oizys Fossil (mission 1335)
    (50158, new(50246, [], FishTug.Weak, FishHookset.Precise)), // Moros Scorpion (mission 1336)
    (50159, new(50246, [], FishTug.Weak, FishHookset.Precise)), // Moros Crab (mission 1336)
    (50160, new(50246, [], FishTug.Strong, FishHookset.Powerful)), // Sky Sniffer (mission 1336)
    (50161, new(50246, [], FishTug.Weak, FishHookset.Precise)), // Unmoored Submariner (mission 1336)
    (50162, new(50246, [], FishTug.Legendary, FishHookset.Powerful)), // Moros Horned Viper (mission 1336)
    (50163, new(50245, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1337)
    (50164, new(50245, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Barracuda (mission 1337)
    (50165, new(50245, [], FishTug.Weak, FishHookset.Precise)), // Oizylouse (mission 1337)
    (50166, new(50245, [], FishTug.Strong, FishHookset.Powerful)), // Pseudoguitar (mission 1337)
    (50167, new(50245, [], FishTug.Legendary, FishHookset.Powerful)), // Steel Longnose (mission 1337)
    (50168, new(50242, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1338)
    (50169, new(50242, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Barracuda (mission 1338)
    (50170, new(50242, [], FishTug.Weak, FishHookset.Precise)), // Geras Trap (mission 1338)
    (50171, new(50242, [], FishTug.Strong, FishHookset.Powerful)), // Pseudolumpsucker (mission 1338)
    (50172, new(50242, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Brindlebass (mission 1338)
    (50173, new(50242, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(50171, 2)])), // Craggy Sunfish (mission 1338)
    (50174, new(50241, [], FishTug.Weak, FishHookset.Precise)), // Upside-down Squeaker (mission 1339)
    (50175, new(50241, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Lungfish (mission 1339)
    (50176, new(50241, [], FishTug.Strong, FishHookset.Powerful)), // Pseudosaucer (mission 1339)
    (50177, new(50241, [], FishTug.Legendary, FishHookset.Powerful)), // Iron Thornytooth (mission 1339)
    (50178, new(50241, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Elongated Cameroceras (mission 1339)
    (50179, new(50248, [], FishTug.Weak, FishHookset.Precise)), // Moros Scorpion (mission 1340)
    (50180, new(50248, [], FishTug.Weak, FishHookset.Precise)), // Moros Crab (mission 1340)
    (50181, new(50248, [], FishTug.Weak, FishHookset.Precise)), // Inverted Hornhelm (mission 1340)
    (50182, new(50248, [], FishTug.Strong, FishHookset.Powerful)), // Stygian Pseudomander (mission 1340)
    (50183, new(50248, [50181], FishTug.Legendary, FishHookset.Powerful)), // Ironsand Lizard (mission 1340)
    (50184, new(50248, [50181], FishTug.Legendary, FishHookset.Powerful)), // Oddweight Ironsand Lizard (mission 1340)
    (50185, new(50241, [], FishTug.Weak, FishHookset.Precise)), // Burrow Shrimp (mission 1341)
    (50186, new(50241, [], FishTug.Strong, FishHookset.Powerful)), // Pseudoturtle (mission 1341)
    (50187, new(50241, [], FishTug.Weak, FishHookset.Precise)), // Burrow Clam (mission 1341)
    (50188, new(50241, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Bass (mission 1341)
    (50189, new(50241, [], FishTug.Strong, FishHookset.Powerful)), // Pseudosnake (mission 1341)
    (50190, new(50241, [], FishTug.Strong, FishHookset.Powerful)), // Ruined Relic (mission 1341)
    (50191, new(50244, [], FishTug.Weak, FishHookset.Precise)), // Oizykelp (mission 1342)
    (50192, new(50244, [], FishTug.Strong, FishHookset.Powerful)), // Geras Cloud (mission 1342)
    (50193, new(50244, [], FishTug.Weak, FishHookset.Precise)), // Magnetic Needler (mission 1342)
    (50194, new(50244, [], FishTug.Strong, FishHookset.Powerful)), // Pseudonautilus (mission 1342)
    (50195, new(50244, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Marine Magnet (mission 1342)
    (50196, new(50249, [], FishTug.Weak, FishHookset.Precise)), // Moros Scorpion (mission 1343)
    (50197, new(50249, [], FishTug.Weak, FishHookset.Precise)), // Moros Crab (mission 1343)
    (50198, new(50249, [], FishTug.Weak, FishHookset.Precise)), // Moros Egg (mission 1343)
    (50199, new(50249, [], FishTug.Strong, FishHookset.Powerful)), // Desert Expanse Catfish (mission 1343)
    (50200, new(50249, [], FishTug.Legendary, FishHookset.Powerful)), // Moros Saw (mission 1343)
    (50201, new(50249, [], FishTug.Legendary, FishHookset.Powerful)), // Moros Sandworm (mission 1343)
    (50202, new(50244, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1344)
    (50203, new(50244, [], FishTug.Strong, FishHookset.Powerful)), // Inverted Barracuda (mission 1344)
    (50204, new(50244, [], FishTug.Weak, FishHookset.Precise)), // Captivating Clam (mission 1344)
    (50205, new(50244, [], FishTug.Strong, FishHookset.Powerful)), // Geras Eel (mission 1344)
    (50206, new(50244, [], FishTug.Legendary, FishHookset.Powerful)), // Mirrorshark (mission 1344)
    (50207, new(50244, [], FishTug.Legendary, FishHookset.Powerful)), // Pseudosaurus (mission 1344)
    (50208, new(50243, [], FishTug.Weak, FishHookset.Precise)), // Oizykelp (mission 1345)
    (50209, new(50243, [], FishTug.Strong, FishHookset.Powerful)), // Geras Cloud (mission 1345)
    (50210, new(50243, [], FishTug.Strong, FishHookset.Powerful)), // Platinum Coral (mission 1345)
    (50211, new(50243, [], FishTug.Weak, FishHookset.Precise)), // Reliqued Bangle (mission 1345)
    (50212, new(50243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Reliqued Ring (mission 1345)
    (50213, new(50243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 5)), // Reliqued Coin (mission 1345)
    (50214, new(50247, [], FishTug.Weak, FishHookset.Precise)), // Moros Scorpion (mission 1346)
    (50215, new(50247, [], FishTug.Strong, FishHookset.Powerful)), // Pseudomonkfish (mission 1346)
    (50216, new(50247, [], FishTug.Weak, FishHookset.Precise)), // Pseudogecko (mission 1346)
    (50217, new(50247, [], FishTug.Strong, FishHookset.Powerful)), // Molten Lamprey (mission 1346)
    (50218, new(50247, [], FishTug.Weak, FishHookset.Precise)), // Oizyhelix (mission 1346)
    (50219, new(50247, [], FishTug.Weak, FishHookset.Precise)), // Reliqued Vessel (mission 1346)
    (50220, new(50239, [], FishTug.Weak, FishHookset.Precise)), // Burrow Shrimp (mission 1347)
    (50221, new(50239, [], FishTug.Strong, FishHookset.Powerful)), // Pseudoturtle (mission 1347)
    (50222, new(50239, [], FishTug.Strong, FishHookset.Powerful)), // Upside-down Aether Eye (mission 1347)
    (50223, new(50239, [], FishTug.Weak, FishHookset.Precise)), // Inverted Carp (mission 1347)
    (50224, new(50239, [], FishTug.Strong, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Burrow Bolo (mission 1347)
    (50225, new(50239, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(50224, 2)])), // Euhedroturtle (mission 1347)
    (50226, new(50237, [], FishTug.Weak, FishHookset.Precise)), // Inverted Anchovy (mission 1368)
    (50227, new(50237, [], FishTug.Strong, FishHookset.Powerful)), // Iron Coral (mission 1368)
    (50228, new(50241, [], FishTug.Weak, FishHookset.Precise)), // Inverted Skipper (mission 1369)
    (50229, new(50241, [], FishTug.Strong, FishHookset.Powerful)), // Oizys Rock (mission 1369)
    // ──────────────────── Oizys (7.5x, missoes 1650-1699) ────────────────────
    (52096, new(52236, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Timberpond Skipper (mission 1650)
    (52097, new(52236, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Highwood Leaffish (mission 1650)
    (52098, new(52236, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Prochilodus Cosmica (mission 1650)
    (52099, new(52236, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Fishform: Modulight (mission 1651)
    (52100, new(52236, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // New Growth Leaffish (mission 1651)
    (52101, new(52236, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Auxesian Peacock Bass (mission 1651)
    (52102, new(52237, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Timberpond Skipper (mission 1652)
    (52103, new(52237, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Highwood Leaffish (mission 1652)
    (52104, new(52237, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Pioneering Pondfish (mission 1652)
    (52105, new(52237, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Fishform: Modulight (mission 1653)
    (52106, new(52237, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // New Growth Leaffish (mission 1653)
    (52107, new(52237, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Timberlouse (mission 1653)
    (52108, new(52238, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Timberpond Skipper (mission 1654)
    (52109, new(52238, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Highwood Leaffish (mission 1654)
    (52110, new(52238, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquaclear (mission 1654)
    (52111, new(52238, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cosmic Belonesox (mission 1654)
    (52112, new(52239, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Fishform: Modulight (mission 1655)
    (52113, new(52239, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // New Growth Carp (mission 1655)
    (52114, new(52239, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Alluviscoop (mission 1655)
    (52115, new(52239, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Verdant Dancer (mission 1655)
    (52116, new(52239, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Timberpond Skipper (mission 1656)
    (52117, new(52239, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Highwood Leaffish (mission 1656)
    (52118, new(52239, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Stargazy Perch (mission 1656)
    (52119, new(52239, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Timberpond Muskellunge (mission 1656)
    (52120, new(52238, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Fishform: Modulight (mission 1657)
    (52121, new(52238, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // New Growth Leaffish (mission 1657)
    (52122, new(52238, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Gallivanting Croppie (mission 1657)
    (52123, new(52238, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Nervure Stalk (mission 1657)
    (52124, new(52240, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Mossy Globule (mission 1658)
    (52125, new(52240, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Greatfrond Turtle (mission 1658)
    (52126, new(52240, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Towerling Stemling (mission 1658)
    (52127, new(52240, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Crenicichla Cosmica (mission 1658)
    (52128, new(52240, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Timberland Camofin (mission 1658)
    (52129, new(52241, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmic Hedgemole Cricket (mission 1659)
    (52130, new(52241, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquaflow (mission 1659)
    (52131, new(52241, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Fatleaf Frog (mission 1659)
    (52132, new(52241, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Trailing Tendril (mission 1659)
    (52133, new(52241, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Roaming Pipira (mission 1659)
    (52134, new(52242, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Mossy Globule (mission 1660)
    (52135, new(52242, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Sproutfin (mission 1660)
    (52136, new(52242, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Radial Cichlid (mission 1660)
    (52137, new(52242, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Pseudohedron (mission 1660)
    (52138, new(52242, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Topiary Gar (mission 1660)
    (52139, new(52240, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmic Hedgemole Cricket (mission 1661)
    (52140, new(52240, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Flourishing Guppy (mission 1661)
    (52141, new(52240, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cosmic Piraputanga (mission 1661)
    (52142, new(52240, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Green Guppy (mission 1661)
    (52143, new(52240, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquacleanse (mission 1661)
    (52144, new(52241, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Mossy Globule (mission 1662)
    (52145, new(52241, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Greatfrond Turtle (mission 1662)
    (52146, new(52241, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Soil Stirrer (mission 1662)
    (52147, new(52241, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Glade Platter (mission 1662)
    (52148, new(52244, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Mossy Globule (mission 1663)
    (52149, new(52244, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Greatfrond Turtle (mission 1663)
    (52150, new(52244, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cosmocarp (mission 1663)
    (52151, new(52244, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Netroot Tortoise (mission 1663)
    (52152, new(52244, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Arowana Analog (mission 1663)
    (52153, new(52244, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 1, Predators: [(52152, 5)])), // Topiary Megagar (mission 1663)
    (52154, new(52246, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmic Hedgemole Cricket (mission 1664)
    (52155, new(52246, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquaflow (mission 1664)
    (52156, new(52246, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Eriocaulon Auxesicum (mission 1664)
    (52157, new(52246, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Aquagrapes (mission 1664)
    (52158, new(52246, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmoss (mission 1664)
    (52159, new(52246, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Perchsplorer (mission 1665)
    (52160, new(52246, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Nervure Driftwood (mission 1665)
    (52161, new(52246, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Auxesian Marjoram (mission 1665)
    (52162, new(52246, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Fishform: Aquamotion (mission 1665)
    (52163, new(52246, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Nervure Corntail (mission 1665)
    (52164, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Mossy Globule (mission 1666)
    (52165, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Mossy Spongescale (mission 1666)
    (52166, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Family Netweaver (mission 1666)
    (52167, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Autumn's Garb (mission 1666)
    (52168, new(52243, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Eupseudohedron (mission 1666)
    (52169, new(52244, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmic Hedgemole Cricket (mission 1667)
    (52170, new(52244, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquaflow (mission 1667)
    (52171, new(52244, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Stacks Foliafin (mission 1667)
    (52172, new(52244, [52171], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Sylvan Strand (mission 1667)
    (52173, new(52244, [52171], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquapure (mission 1667)
    (52174, new(52244, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Perchsplorer (mission 1668)
    (52175, new(52244, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Nervure Driftwood (mission 1668)
    (52176, new(52244, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Chlorotic Smelt (mission 1668)
    (52177, new(52244, [52176], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Barkscale (mission 1668)
    (52178, new(52244, [52176], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Nervure Taproot (mission 1668)
    (52179, new(52244, [52176], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Orchidelirium Principal (mission 1668)
    (52180, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmic Hedgemole Cricket (mission 1669)
    (52181, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquaflow (mission 1669)
    (52182, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Sylvan Swell (mission 1669)
    (52183, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Resinwhisker (mission 1669)
    (52184, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Predators: [(52182, 3)])), // Grand Green Guppy (mission 1669)
    (52185, new(52245, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Perchsplorer (mission 1670)
    (52186, new(52245, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Nervure Driftwood (mission 1670)
    (52187, new(52245, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Fishform: Aquacycle (mission 1670)
    (52188, new(52245, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Ripe Citrusfish (mission 1670)
    (52189, new(52245, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Fishform: Vegiclean (mission 1670)
    (52190, new(52245, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Topiary Carp (mission 1670)
    (52191, new(52245, [], FishTug.Weak, FishHookset.Precise)), // Fishform: Alluvimix (mission 1671)
    (52192, new(52245, [], FishTug.Weak, FishHookset.Precise)), // Soaking Betta (mission 1671)
    (52193, new(52245, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Alluvimark (mission 1671)
    (52194, new(52245, [], FishTug.Strong, FishHookset.Powerful)), // Indicoresin Trahira (mission 1671)
    (52195, new(52245, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3, Lure: FishLure.Ambitious)), // Turquoise Vine (mission 1671)
    (52196, new(52245, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmic Hedgemole Cricket (mission 1672)
    (52197, new(52245, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishform: Aquaflow (mission 1672)
    (52198, new(52245, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Sylvan Herald (mission 1672)
    (52199, new(52245, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Chlorotic Pleco (mission 1672)
    (52200, new(52245, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Blooming Characin (mission 1672)
    (52201, new(52245, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 1, Predators: [(52200, 1)])), // Topiary Pirarucu (mission 1672)
    (52202, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Perchsplorer (mission 1673)
    (52203, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Nervure Driftwood (mission 1673)
    (52204, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Autumn's Wealth (mission 1673)
    (52205, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Chlorotic Butterfly (mission 1673)
    (52206, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Pileus Corn Dace (mission 1673)
    (52207, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 5)), // Verdant Veil (mission 1673)
    (52208, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Skylit Petal (mission 1674)
    (52209, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Indigo Pulpscale (mission 1674)
    (52210, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Sylvan Core (mission 1674)
    (52211, new(52243, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Fishform: Aquameter (mission 1674)
    (52212, new(52243, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Bluebloom (mission 1674)
    (52213, new(52243, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Crabby Indicolite (mission 1674)
    (52214, new(52247, [], FishTug.Weak, FishHookset.Precise)), // Topiary Gibal (mission 1675)
    (52215, new(52247, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Botanitrout (mission 1675)
    (52216, new(52247, [], FishTug.Weak, FishHookset.Precise)), // Peachpetal Shell (mission 1675)
    (52217, new(52247, [], FishTug.Strong, FishHookset.Powerful)), // Chlorotic Pike (mission 1675)
    (52218, new(52247, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Riotous Dianthus (mission 1675)
    (52219, new(52247, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 5, Predators: [(52218, 3)])), // Wisteria Jellyfish (mission 1675)
    (52220, new(52248, [], FishTug.Weak, FishHookset.Precise)), // Topiary Gibal (mission 1676)
    (52221, new(52251, [], FishTug.Strong, FishHookset.Powerful)), // Botanitrout (mission 1676)
    (52222, new(52251, [52221], FishTug.Strong, FishHookset.Powerful)), // Cotyledon Grouper (mission 1676)
    (52223, new(52251, [52221], FishTug.Legendary, FishHookset.Powerful)), // Greater Petalwing (mission 1676)
    (52224, new(52248, [], FishTug.Weak, FishHookset.Precise)), // Shroud in a Bottle (mission 1676)
    (52225, new(52251, [52221], FishTug.Legendary, FishHookset.Powerful)), // Topiary Cetacean (mission 1676)
    (52226, new(52252, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Topiary Gibal (mission 1677)
    (52227, new(52249, [], FishTug.Weak, FishHookset.Precise)), // Fishform: Nutrigrowth (mission 1677)
    (52228, new(52252, [], FishTug.Strong, FishHookset.Powerful)), // Drifting Dragon (mission 1677)
    (52229, new(52249, [], FishTug.Strong, FishHookset.Powerful)), // Auroral Petalfish (mission 1677)
    (52230, new(52252, [], FishTug.Legendary, FishHookset.Powerful)), // Fishform: Aqualevel (mission 1677)
    (52231, new(52252, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 1, Predators: [(52226, 2), (52228, 1), (52230, 1)])), // Topiary Serpent (mission 1677)
    (52232, new(52253, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Perchsplorer (mission 1698)
    (52233, new(52253, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Auxesian Core (mission 1698)
    (52234, new(52253, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Cosmic Hedgemole Cricket (mission 1699)
    (52235, new(52253, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Auxesian Cabomba (mission 1699)
    // ──────────────────── sem missao Cosmic — 7.0 ────────────────────
    (43664, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Mosquito Fish
    (43665, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Pel Frog
    (43666, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Petticoat Tetra
    (43667, new(43850, [], FishTug.Weak, FishHookset.Precise)), // Reasonscale Silverside
    (43668, new(43850, [], FishTug.Weak, FishHookset.Precise)), // Stardust Shrimp
    (43669, new(43850, [], FishTug.Weak, FishHookset.Precise)), // Shallows Sot
    (43670, new(43850, [], FishTug.Strong, FishHookset.Powerful)), // Ghostfish
    (43671, new(43859, [], FishTug.Strong, FishHookset.Powerful)), // Permit
    (43672, new(43850, [], FishTug.Strong, FishHookset.Powerful)), // Floating Fife
    (43673, new(43850, [], FishTug.Strong, FishHookset.Powerful)), // Blue Purse
    (43674, new(43850, [], FishTug.Strong, FishHookset.Powerful)), // Goldfin Cavalli
    (43675, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Sea Alpaca
    (43676, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Marbled Hatchetfish
    (43677, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Starsnipper
    (43678, new(43851, [], FishTug.Strong, FishHookset.Powerful)), // Urqotrout
    (43679, new(43851, [], FishTug.Strong, FishHookset.Powerful)), // Yok Huy Stonecutter
    (43680, new(43851, [], FishTug.Weak, FishHookset.Precise)), // Chirwagur Loach
    (43681, new(43851, [], FishTug.Strong, FishHookset.Powerful)), // Alright Alright Alright
    (43682, new(43851, [], FishTug.Strong, FishHookset.Powerful)), // Zorlortor
    (43683, new(43851, [], FishTug.Strong, FishHookset.Powerful)), // Shooting Starscale
    (43684, new(43852, [], FishTug.Weak, FishHookset.Precise)), // First Feastfish
    (43685, new(43858, [], FishTug.Weak, FishHookset.Precise, Lure: FishLure.Modest, TimeStart: 1200, TimeEnd: 1440)), // Urqofrog
    (43686, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Zeh Tortoh
    (43687, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Morsel Trout
    (43688, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Deepwarden
    (43689, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Kozama'uka Skipper
    (43690, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Bopo'u Sleeper
    (43691, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Poison Dyefrog
    (43692, new(43849, [43691], FishTug.Strong, FishHookset.Powerful)), // Pleated Matamata
    (43693, new(43849, [43691], FishTug.Strong, FishHookset.Powerful)), // Uyuy Xage
    (43694, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Plattershell
    (43695, new(43849, [], FishTug.Strong, FishHookset.Powerful)), // Candiru
    (43696, new(43849, [], FishTug.Strong, FishHookset.Powerful)), // Trahira
    (43697, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Driftwood Catfish
    (43698, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Oho Hunu
    (43699, new(43849, [], FishTug.Strong, FishHookset.Powerful)), // Bronze Pleco
    (43700, new(43849, [], FishTug.Strong, FishHookset.Powerful)), // Crenicichla
    (43701, new(43849, [], FishTug.Strong, FishHookset.Powerful)), // Hunu Peacock Bass
    (43702, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Pelubane
    (43703, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Giant Trahira
    (43704, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Ku'uxage Bitterling
    (43705, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Tonguesnatcher
    (43706, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Corn Dace
    (43707, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Ka Puyhu
    (43708, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Ligaka Guppy
    (43709, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Dumplingfish
    (43710, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Banded Candiru
    (43711, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Oxydoras
    (43712, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Spotted Stingray
    (43713, new(43849, [43709], FishTug.Strong, FishHookset.Powerful, TimeStart: 720, TimeEnd: 780)), // Yellow Peacock Bass
    (43714, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Shovelnose Catfish
    (43715, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Shimmering Shadow
    (43716, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Ut'ohmu Dawnfish
    (43717, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Belonesox
    (43718, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Xd'aa Talat Cichlid
    (43719, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Iq Br'aax Sailfin
    (43720, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Hunmu Ob
    (43721, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Apoda
    (43722, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Mirror Carp
    (43723, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Tsoly Mu
    (43724, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Iq Rrax Leaffish
    (43725, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Archmatron Angelfish
    (43726, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Yak T'el Salamander
    (43727, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Shadowtongue
    (43728, new(43849, [], FishTug.Weak, FishHookset.Precise)), // Cloud-eye Carp
    (43729, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Xobr'it Lobster
    (43730, new(43849, [43728], FishTug.Strong, FishHookset.Powerful)), // Sunbright Axolotl
    (43731, new(43849, [43728], FishTug.Strong, FishHookset.Powerful, TimeStart: 0, TimeEnd: 120)), // Horned Frog
    (43732, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Mudfish
    (43733, new(43855, [], FishTug.Weak, FishHookset.Precise)), // Turali Beaded Lizard
    (43734, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Yak T'el Catfish
    (43735, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Ankledeep Catfish
    (43736, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Checkered Cichlid
    (43737, new(43852, [], FishTug.Strong, FishHookset.Powerful)), // Moxutural Gar
    (43738, new(43852, [], FishTug.Weak, FishHookset.Precise)), // Variatus
    (43739, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Welkin Catfish
    (43740, new(43858, [], FishTug.Strong, FishHookset.Powerful)), // Flawless Saucer
    (43741, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Glittergill
    (43742, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Twig Catfish
    (43743, new(43858, [], FishTug.Weak, FishHookset.Precise)), // Blind Brotula
    (43744, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Yak T'el Caiman
    (43745, new(43850, [], FishTug.Weak, FishHookset.Precise)), // Ut'ohmu Tiika
    (43746, new(43850, [], FishTug.Weak, FishHookset.Precise)), // Sharknose Goby
    (43747, new(43850, [43746], FishTug.Strong, FishHookset.Powerful)), // Yak T'el Crab
    (43748, new(43850, [], FishTug.Strong, FishHookset.Powerful)), // Xty'iinbek Sleeper
    (43749, new(43850, [43746, 43747], FishTug.Strong, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 1200)), // Chain Shark
    (43750, new(43855, [], FishTug.Weak, FishHookset.Precise)), // Bonytail Chub
    (43751, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Niikwerepi Trout
    (43752, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Pyariyoanaan Cichlid
    (43753, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Shaaloani Salmon
    (43754, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Trailtrout
    (43755, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Toari Sucker
    (43756, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Turali Paddlefish
    (43757, new(43857, [], FishTug.Weak, FishHookset.Precise)), // Zorgor Core
    (43758, new(43853, [], FishTug.Weak, FishHookset.Precise)), // Cloudribbon
    (43759, new(43853, [], FishTug.Strong, FishHookset.Powerful)), // Zorgor Scorpion
    (43760, new(43853, [], FishTug.Strong, FishHookset.Powerful)), // Vagrant Cascade
    (43761, new(43853, [], FishTug.Strong, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Zorgor Condor
    (43762, new(43857, [], FishTug.Weak, FishHookset.Precise, Lure: FishLure.Modest)), // Cloud Wasp
    (43763, new(43857, [], FishTug.Weak, FishHookset.Precise)), // Azure Glider
    (43764, new(43857, [], FishTug.Strong, FishHookset.Powerful)), // Hellsnow Shark
    (43765, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Heritage Loach
    (43766, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Outskirts Sniffer
    (43767, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Pumpkin Perch
    (43768, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Tiger Muskellunge
    (43769, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Moon Croppie
    (43770, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Driftdowns Trout
    (43771, new(43855, [], FishTug.Weak, FishHookset.Precise)), // Electrobetta
    (43772, new(43855, [], FishTug.Weak, FishHookset.Precise)), // Thundering Redbelly
    (43773, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Yyasulani Bowfin
    (43774, new(43855, [], FishTug.Strong, FishHookset.Powerful)), // Crackling Flounder
    (43775, new(43858, [], FishTug.Strong, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Goldgrouper
    (43776, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Everkeep Yabby
    (43777, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Stickleback
    (43778, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Custodian Carp
    (43779, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Mosaic Loach
    (43780, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Rosebud Frog
    (43781, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Knight Goby
    (43782, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Windspath Eel
    (43783, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Harlequin Lancer
    (43784, new(29717, [], FishTug.Strong, FishHookset.Powerful, Lure: FishLure.Ambitious)), // Cleyran Carp
    (43785, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Giant Snakehead
    (43786, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Datnioides
    (43787, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Neo Arowana
    (43788, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Canal Bream
    (43789, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Iris Wrasse
    (43790, new(43859, [], FishTug.Strong, FishHookset.Powerful)), // Canal Drum
    (43791, new(43859, [], FishTug.Strong, FishHookset.Powerful)), // Butterfly Ray
    (43792, new(43859, [], FishTug.Strong, FishHookset.Powerful)), // Hydro Louvar
    (43793, new(43856, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Devotion Clam
    (43794, new(43859, [], FishTug.Strong, FishHookset.Powerful)), // Forgotten One
    (43795, new(43859, [], FishTug.Strong, FishHookset.Powerful, Lure: FishLure.Ambitious, Weathers: [3, 4])), // Copper Shark
    (43796, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Golden Day
    (43797, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Starglass Gibel
    (43798, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Scarlet Queen
    (43799, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Ultimoat Carp
    // ──────────────────── sem missao Cosmic — 7.1 ────────────────────
    (44339, new(43858, [], FishTug.Legendary, FishHookset.Precise, Weathers: [4])), // Icuvlo's Barter
    (44340, new(43854, [], FishTug.Legendary, FishHookset.Precise, Lure: FishLure.Modest, TimeStart: 720, TimeEnd: 840)), // Moongripper
    (44341, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1200, Weathers: [3, 4])), // Cazuela Crab
    (44342, new(43850, [43746, 43747], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440)), // Stardust Sleeper
    (44343, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [1])), // Ilyon Asoh Cichlid
    (44344, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240, Weathers: [2])), // Pixel Loach
    (44345, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 480, Weathers: [1, 2])), // Hwittayoanaan Cichlid
    (44346, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious, TimeStart: 540, TimeEnd: 660)), // Thunderswift Trout
    (44347, new(43853, [], FishTug.Strong, FishHookset.Powerful)), // Cloudsail
    (44334, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Oily Ropefish
    (44336, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Yak Awak Core / Inktopus
    (44337, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Honeycomb Sponge
    (44338, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Cenote Oyster
    (44335, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Yak Awak Core
    // ──────────────────── sem missao Cosmic — 7.2 ────────────────────
    (47988, new(43859, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 300, TimeEnd: 420)), // Cabinkeep Permit
    (47989, new(43849, [43691], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 840, Weathers: [1])), // Muttering Matamata
    (47990, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240, Weathers: [3], PreviousWeathers: [2])), // Riverlong Candiru
    (47991, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 720)), // Deep Canopy
    (47992, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [3, 4])), // Awaksbane Apoda
    (47993, new(43855, [43751], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440, Weathers: [11], PreviousWeathers: [2])), // Ttokatoa
    (47994, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [7])), // Thunderous Flounder
    (47995, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious, TimeStart: 960, TimeEnd: 1080, Weathers: [2])), // Harlequin Queen
    // ──────────────────── sem missao Cosmic — 7.3 ────────────────────
    (46188, new(43858, [], FishTug.Strong, FishHookset.Powerful)), // Goldentail
    (46189, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960, Weathers: [4], PreviousWeathers: [2])), // Prime Adjudicator
    (46190, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious, TimeStart: 360, TimeEnd: 480, Weathers: [7])), // Crenicichla Miyaka
    (46191, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1080, Weathers: [7])), // Iron Shadowtongue
    (46192, new(43849, [43728], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240, Weathers: [3], PreviousWeathers: [2])), // Lotl-in-waiting
    (46193, new(43857, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1080, TimeEnd: 1440, Weathers: [6], PreviousWeathers: [1, 2])), // Azure Diver
    (46194, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440, Weathers: [10])), // Sprouting Perch
    (46195, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(43781, 3)], TimeStart: 240, TimeEnd: 360, Weathers: [7])), // Gigagiant Snakehead
    (46196, new(43859, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720, Weathers: [2], PreviousWeathers: [7])), // Gondola Louvar
    (46249, new(43858, [], FishTug.Strong, FishHookset.Powerful)), // Purple Palate
    (46779, new(43857, [], FishTug.Legendary, FishHookset.Powerful)), // Sunray Ray
    // ──────────────────── sem missao Cosmic — 7.4 ────────────────────
    (49794, new(43859, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1080, Weathers: [7], PreviousWeathers: [3])), // Purse of Riches
    (49795, new(43849, [43701], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720, Weathers: [7], PreviousWeathers: [3])), // Punutiy Pain
    (49796, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 360, Weathers: [7])), // Shuckfin Dace
    (49797, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(43735, 3)], TimeStart: 0, TimeEnd: 120, Weathers: [4])), // Shin Snuffler
    (49798, new(43852, [43736], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1320, Weathers: [7])), // Moxutural Greatgar
    (49799, new(43855, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960, Weathers: [2], PreviousWeathers: [4])), // Heirloom Goldgrouper
    (49800, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious, TimeStart: 120, TimeEnd: 240, Weathers: [7], PreviousWeathers: [4])), // Datnioides Aeroplanos
    (49801, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(43796, 3), (43798, 3)], TimeStart: 1320, TimeEnd: 1440, Weathers: [3], PreviousWeathers: [7])), // Esperance Carp
    // ──────────────────── sem missao Cosmic — 7.5 ────────────────────
    (51999, new(43854, [], FishTug.Legendary, FishHookset.Powerful, Lure: FishLure.Ambitious, TimeStart: 0, TimeEnd: 120, Weathers: [15], PreviousWeathers: [3])), // Ole Ole Ole
    (52000, new(43849, [43709], FishTug.Legendary, FishHookset.Powerful, TimeStart: 780, TimeEnd: 900, Weathers: [4], PreviousWeathers: [3])), // Iron Oxydoras
    (52001, new(43855, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 360, Weathers: [3], PreviousWeathers: [7])), // Excavator Catfish
    (52002, new(43858, [43740], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1260, Weathers: [7], PreviousWeathers: [1])), // Moonmarking Saucer
    (52003, new(43858, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1080, Weathers: [4], PreviousWeathers: [7])), // Autarch's Supper
    (52004, new(43858, [43743], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1080, Weathers: [1], PreviousWeathers: [4])), // Bitterbark Caiman
    (52005, new(43857, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(43760, 3)], TimeStart: 360, TimeEnd: 480, Weathers: [3], PreviousWeathers: [6])), // Vagrant Keeper
    (52006, new(43859, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 780, Weathers: [4], PreviousWeathers: [3])), // Shined Copper Shark
    (52007, new(43858, [], FishTug.Legendary, FishHookset.Precise, Lure: FishLure.Modest, TimeStart: 900, TimeEnd: 960, Weathers: [5], PreviousWeathers: [4])), // Ner Lar Dor
    (52008, new(43855, [43697], FishTug.Legendary, FishHookset.Powerful, Predators: [(43697, 6)], TimeStart: 780, TimeEnd: 900, Weathers: [8], PreviousWeathers: [3])), // Xehabopo'u
    (52009, new(43858, [43740], FishTug.Legendary, FishHookset.Powerful, Predators: [(52002, 1), (43740, 3)], TimeStart: 960, TimeEnd: 1260, Weathers: [7], PreviousWeathers: [1])), // Skyfrond
    (52010, new(43855, [43751, 47993], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 1440, Weathers: [11], PreviousWeathers: [2])), // Rroneek Bichir
    (52297, new(43858, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(43775, 1)], TimeStart: 120, TimeEnd: 240, Weathers: [50], PreviousWeathers: [10])), // Great Ball of Lightning
    (52011, new(43859, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(52006, 1), (43795, 2)], TimeStart: 480, TimeEnd: 780, Weathers: [4], PreviousWeathers: [3])), // Triple Threat
    (52012, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Pote'uka
    (52013, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Harbor Cloud
    (52014, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Iq Ebaji
    (52015, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Yowekwa Inkhead
    (52016, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Burst Lungfish
    (51209, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // First Mate's Finger
    (51210, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Specterfish
    (51211, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Rhotano Permit
    (51212, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Rhotano Dahlia
    (51213, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 7])), // Lodesmate's Pen
    (51214, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 7, 8])), // Rhotano Roosterfish
    (51215, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Rhotanosaurus
    (51216, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Royal Handmaiden
    (51217, new(29714, [], FishTug.Legendary, FishHookset.Precise, Weathers: [2, 3, 4, 7, 8])), // Spectral Starfish
    (51218, new(29714, [], FishTug.Legendary, FishHookset.Precise, Predators: [(51212, 3)])), // Frolicsome Fish
    (51219, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Captain's Finger
    (51220, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Bright Red Coral
    (51221, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Royal Favorite
    (51222, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Night)), // Pirate's Purse
    (51223, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Captain's Pen
    (51224, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Tylosaurus
    (51225, new(29715, [51223], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Cieldalaes Roosterfish
    (51226, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Sunset)), // Renegade Rhotanosaurus
    (51227, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Red Boarfish
    (51228, new(29715, [51223, 51225], FishTug.Legendary, FishHookset.Powerful, Predators: [(51225, 2)], OceanTime: FishOceanTime.Sunset)), // Akupara
    (51229, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Red Mantis
    (51230, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Datli Gwl
    (51231, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Agama's Strand
    (51232, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4, 7])), // Palaka's Blade
    (51233, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 7, 8])), // Parjanya Wrasse
    (51234, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Simolestes
    (51235, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Thavnasaurus
    (51237, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 7, 8])), // Spectral Grouper
    (51238, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(51229, 3)])), // Silkfin
    (51239, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Great Red Mantis
    (51240, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Guzel Gwl
    (51241, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Darpana
    (51242, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Silverdart
    (51243, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Satrapsaurus
    (51244, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Sunset | FishOceanTime.Night)), // Tiger Mantis
    (51245, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Mehi-mahi
    (51246, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Day)), // Pliosaurus
    (51247, new(2591, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(51243, 3)], OceanTime: FishOceanTime.Night)), // Manasvin
    (51687, new(29715, [], FishTug.Weak, FishHookset.Precise, AltBaits: [29716])), // Junior Jinbei — isca: Krill (normal) ou Plump Worm (espectral), Teamcraft (MIT)
    ];
}
