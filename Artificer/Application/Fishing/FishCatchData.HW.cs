// Dados de captura derivados do GatherBuddy (Apache License 2.0)
// https://github.com/Ottermandias/GatherBuddy — GatherBuddy.GameData/Data/Fish/Data3.0.cs..Data3.5.cs
// Extraído em 2026-10-12 (referência: patch 7.5). Manter via diff desses arquivos a cada patch.
// BaitItemId 0 = isca desconhecida na fonte GB (lacuna comunitária); sem .Bite na fonte => Tug/Hookset Unknown.
// Spearfishing fora do escopo (blocos .Spear não entram). Peixes de Ocean Fishing incluídos (chamadas .Ocean ignoradas);
// só os PONTOS de oceano são excluídos da detecção de ponto (FishingSpots).
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public static partial class FishCatchData
{
    private static (uint Id, FishCatchInfo Info)[] EntriesHW() => [
    // ──────────────────── 3.0 ────────────────────
    (12713, new(12706, [], FishTug.Weak, FishHookset.Precise)), // Icepick
    (12714, new(2609, [], FishTug.Weak, FishHookset.Precise)), // Cloud Coral
    (12715, new(12705, [], FishTug.Weak, FishHookset.Precise)), // Ice Faerie
    (12716, new(12712, [], FishTug.Weak, FishHookset.Precise)), // Skyworm
    (12718, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Coerthan Crab
    (12719, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Fanged Clam
    (12720, new(12711, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Lake Urchin
    (12721, new(12707, [], FishTug.Strong, FishHookset.Powerful, Weathers: [3, 4, 11])), // Whilom Catfish
    (12722, new(12704, [], FishTug.Weak, FishHookset.Precise)), // Blueclaw Shrimp
    (12723, new(12708, [], FishTug.Weak, FishHookset.Precise, Weathers: [2, 1])), // Starflower
    (12724, new(12708, [], FishTug.Weak, FishHookset.Precise, Weathers: [16, 15])), // Glacier Core
    (12725, new(12704, [], FishTug.Weak, FishHookset.Precise)), // Ogre Horn Snail
    (12726, new(2599, [4937], FishTug.Strong, FishHookset.Powerful, TimeStart: 480, TimeEnd: 1200)), // Sorcerer Fish
    (12727, new(12705, [12715], FishTug.Strong, FishHookset.Powerful, Weathers: [15, 16])), // Hotrod
    (12728, new(12704, [], FishTug.Weak, FishHookset.Precise)), // Maiboi
    (12729, new(12707, [], FishTug.Strong, FishHookset.Powerful)), // Three-lip Carp
    (12730, new(12707, [], FishTug.Weak, FishHookset.Precise)), // Bullfrog
    (12731, new(12704, [], FishTug.Weak, FishHookset.Precise)), // Cloudfish
    (12732, new(12708, [], FishTug.Weak, FishHookset.Precise)), // Mahu Wai
    (12733, new(12706, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Rock Mussel
    (12734, new(12708, [], FishTug.Weak, FishHookset.Precise)), // Buoyant Oviform
    (12735, new(12708, [], FishTug.Weak, FishHookset.Precise)), // Whiteloom
    (12736, new(12708, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Blue Cloud Coral
    (12737, new(12706, [], FishTug.Strong, FishHookset.Powerful)), // Seema Patrician
    (12738, new(12706, [], FishTug.Strong, FishHookset.Powerful)), // Ammonite
    (12739, new(12711, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 600, TimeEnd: 1080)), // Bubble Eye
    (12740, new(12707, [], FishTug.Strong, FishHookset.Powerful, Weathers: [11, 3, 4])), // Grass Carp
    (12741, new(12706, [], FishTug.Strong, FishHookset.Powerful, Weathers: [11, 4, 3])), // Pipira Pira
    (12742, new(12704, [], FishTug.Weak, FishHookset.Precise, TimeStart: 960, TimeEnd: 1095)), // Dravanian Squeaker
    (12743, new(12711, [], FishTug.Weak, FishHookset.Precise, TimeStart: 540, TimeEnd: 0)), // Kissing Fish
    (12744, new(12708, [], FishTug.Weak, FishHookset.Precise)), // Mitre Slug
    (12745, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Lava Crab
    (12746, new(12708, [], FishTug.Weak, FishHookset.Precise, Weathers: [3, 4, 5])), // Storm Core
    (12747, new(12706, [], FishTug.Strong, FishHookset.Powerful)), // Scholar Sculpin
    (12748, new(12706, [], FishTug.Strong, FishHookset.Powerful)), // Gigant Grouper
    (12749, new(12707, [], FishTug.Strong, FishHookset.Powerful, Weathers: [1, 2])), // Vanuhead
    (12750, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Marble Oscar
    (12751, new(12711, [], FishTug.Strong, FishHookset.Powerful, Weathers: [3])), // Lungfish
    (12752, new(12707, [12730], FishTug.Strong, FishHookset.Powerful)), // Tigerfish
    (12753, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Sky Faerie
    (12754, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Granite Crab
    (12755, new(12709, [], FishTug.Weak, FishHookset.Precise)), // Aithon's Colt
    (12756, new(12706, [], FishTug.Weak, FishHookset.Precise)), // Shipworm
    (12757, new(12705, [], FishTug.Weak, FishHookset.Precise)), // Hedgemole Cricket
    (12758, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Mogpom
    (12759, new(12709, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Magma Tree
    (12760, new(12708, [], FishTug.Strong, FishHookset.Powerful)), // Cloud Rider
    (12761, new(12704, [12722], FishTug.Strong, FishHookset.Powerful, TimeStart: 0, TimeEnd: 360, Weathers: [11, 3, 4])), // Dravanian Bass
    (12762, new(12705, [], FishTug.Weak, FishHookset.Precise, Weathers: [15, 16])), // Coerthan Puffer
    (12763, new(2607, [12715], FishTug.Strong, FishHookset.Powerful, Weathers: [15, 16])), // Snowcaller
    (12764, new(12706, [], FishTug.Weak, FishHookset.Precise)), // Dragonhead
    (12765, new(12711, [], FishTug.Strong, FishHookset.Powerful, Weathers: [15, 16])), // Mercy Staff
    (12766, new(12708, [12724], FishTug.Weak, FishHookset.Precise, Weathers: [15, 16])), // Rime Eater
    (12767, new(12711, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1260, TimeEnd: 180)), // Warmwater Bichir
    (12768, new(12711, [], FishTug.Strong, FishHookset.Powerful)), // Noontide Oscar
    (12769, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Shadowhisker
    (12770, new(12712, [], FishTug.Weak, FishHookset.Precise)), // Gobbie Mask
    (12771, new(28634, [12753], FishTug.Weak, FishHookset.Precise)), // Blue Medusa
    (12772, new(12709, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Cindersmith
    (12773, new(12710, [], FishTug.Strong, FishHookset.Powerful)), // Bullwhip
    (12774, new(12711, [], FishTug.Weak, FishHookset.Precise, TimeStart: 1260, TimeEnd: 1440)), // Tiny Axolotl
    (12775, new(12710, [12776], FishTug.Strong, FishHookset.Powerful)), // High Allagan Helmet
    (12776, new(12710, [], FishTug.Weak, FishHookset.Precise)), // Platinum Fish
    (12777, new(12705, [], FishTug.Weak, FishHookset.Precise)), // Aether Eye
    (12778, new(12710, [], FishTug.Weak, FishHookset.Precise)), // Azysfish
    (12779, new(12707, [], FishTug.Weak, FishHookset.Precise)), // Crystalfin
    (12780, new(12706, [], FishTug.Strong, FishHookset.Powerful)), // Sweetfish
    (12781, new(12711, [], FishTug.Strong, FishHookset.Powerful)), // Orn Butterfly
    (12782, new(12706, [], FishTug.Strong, FishHookset.Powerful)), // Hundred Fin
    (12783, new(12705, [], FishTug.Weak, FishHookset.Precise)), // Autumn Leaf
    (12784, new(28634, [12753, 12805], FishTug.Strong, FishHookset.Powerful, TimeStart: 600, TimeEnd: 840, Weathers: [1, 2])), // Manasail
    (12785, new(28634, [12753], FishTug.Strong, FishHookset.Powerful)), // Sky Sweeper
    (12786, new(12709, [12754], FishTug.Strong, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 360)), // Magma Louse
    (12787, new(28634, [12754], FishTug.Strong, FishHookset.Powerful)), // Cometoise
    (12788, new(12710, [12776], FishTug.Weak, FishHookset.Precise)), // Aetherochemical Compound #123
    (12789, new(12708, [], FishTug.Strong, FishHookset.Powerful, Weathers: [3])), // Brown Bolo
    (12790, new(12707, [], FishTug.Weak, FishHookset.Precise)), // Philosopher's Stone
    (12791, new(12706, [], FishTug.Strong, FishHookset.Powerful)), // Fountfish
    (12792, new(12706, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 480, TimeEnd: 700)), // Weston Bowfin
    (12793, new(12712, [], FishTug.Strong, FishHookset.Powerful)), // Letter Puffer
    (12794, new(12712, [12805], FishTug.Weak, FishHookset.Precise)), // Star Faerie
    (12795, new(12708, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Gloaming Coral
    (12796, new(28634, [12715], FishTug.Strong, FishHookset.Powerful, TimeStart: 480, TimeEnd: 1080)), // Albino Octopus
    (12797, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Dragon's Soul
    (12798, new(12712, [], FishTug.Strong, FishHookset.Powerful)), // Tornado Shark
    (12799, new(12712, [12716], FishTug.Weak, FishHookset.Precise, Weathers: [2, 1])), // Warballoon
    (12800, new(12709, [], FishTug.Strong, FishHookset.Powerful)), // Fossiltongue
    (12801, new(12710, [12776], FishTug.Strong, FishHookset.Powerful)), // Proto-hropken
    (12802, new(12707, [12730], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 1230)), // Caiman
    (12803, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 180, Weathers: [3])), // Euphotic Pirarucu
    (12804, new(12704, [12757], FishTug.Strong, FishHookset.Powerful)), // Illuminati Perch
    (12805, new(12712, [], FishTug.Strong, FishHookset.Powerful)), // Rudderfish
    (12806, new(12708, [], FishTug.Strong, FishHookset.Powerful)), // Bomb Puffer
    (12807, new(12710, [12776], FishTug.Strong, FishHookset.Powerful)), // Mucous Minnow
    (12808, new(12708, [], FishTug.Weak, FishHookset.Precise)), // Unidentified Flying Biomass
    (12809, new(12705, [], FishTug.Weak, FishHookset.Precise)), // Hospitalier Fish
    (12810, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Scorpionfly
    (12811, new(12707, [], FishTug.Weak, FishHookset.Precise)), // Rockclimber
    (12812, new(12710, [], FishTug.Strong, FishHookset.Powerful, Weathers: [9])), // Blood Skipper
    (12813, new(12712, [12805], FishTug.Strong, FishHookset.Powerful)), // Cobrafish
    (12814, new(12712, [], FishTug.Strong, FishHookset.Powerful)), // Moogle Spirit
    (12815, new(30136, [12776], FishTug.Strong, FishHookset.Powerful, Weathers: [9])), // Oil Eel
    (12816, new(30136, [12776], FishTug.Weak, FishHookset.Precise, TimeStart: 1200, TimeEnd: 180)), // Jeweled Jellyfish
    (12817, new(12705, [12715], FishTug.Legendary, FishHookset.Powerful)), // Battle Galley
    (12818, new(12711, [], FishTug.Strong, FishHookset.Powerful)), // Yalm Lobster
    (12819, new(28634, [], FishTug.Legendary, FishHookset.Powerful)), // Hinterlands Perch
    (12820, new(28634, [12754], FishTug.Strong, FishHookset.Powerful)), // Oven Catfish
    (12821, new(12712, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 990)), // Pteranodon
    (12822, new(12712, [], FishTug.Strong, FishHookset.Powerful)), // Winged Gurnard
    (12823, new(12711, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Spring Urchin
    (12824, new(12707, [], FishTug.Strong, FishHookset.Powerful)), // Cherry Trout
    (12825, new(12712, [12805], FishTug.Legendary, FishHookset.Powerful)), // Stupendemys
    (12826, new(12709, [12754], FishTug.Strong, FishHookset.Powerful)), // Black Magefish
    (12827, new(30136, [12776], FishTug.Strong, FishHookset.Powerful, Weathers: [9])), // Barreleye
    (12828, new(12704, [12722], FishTug.Strong, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 200)), // Thunderbolt Eel
    (12829, new(12711, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 1])), // Catkiller
    (12830, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 780, TimeEnd: 1200)), // Loosetongue
    (12831, new(12707, [12730], FishTug.Legendary, FishHookset.Powerful, TimeStart: 900, TimeEnd: 1080)), // Thaliak Caiman
    (12832, new(28634, [12754], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 1020, Weathers: [2, 1])), // Lavalord
    (12833, new(12708, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 900, TimeEnd: 1080)), // Tupuxuara
    (12834, new(12712, [], FishTug.Strong, FishHookset.Powerful)), // Vampiric Tapestry
    (12835, new(12712, [], FishTug.Legendary, FishHookset.Powerful)), // Storm Chaser
    (12836, new(12711, [], FishTug.Strong, FishHookset.Powerful, Weathers: [2, 1])), // Berserker Betta
    (12837, new(12711, [], FishTug.Weak, FishHookset.Precise, TimeStart: 0, TimeEnd: 360)), // Capelin
    // ──────────────────── 3.1 ────────────────────
    (13727, new(12710, [], FishTug.Strong, FishHookset.Powerful, Weathers: [9])), // Functional Proto-hropken
    (13728, new(12711, [], FishTug.Weak, FishHookset.Precise, TimeStart: 0, TimeEnd: 240, Weathers: [16])), // Coerthan Clione
    (13729, new(12711, [], FishTug.Weak, FishHookset.Precise)), // Dravanian Smelt
    (13730, new(12712, [], FishTug.Weak, FishHookset.Precise, TimeStart: 0, TimeEnd: 360, Weathers: [1, 2], Snagging: true)), // Heavens Coral
    (13731, new(12712, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 930, TimeEnd: 1020, Weathers: [2, 1])), // Sunsail
    (13732, new(12711, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 0, TimeEnd: 360, Weathers: [3, 4])), // Goblin Bass
    (14211, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 360, TimeEnd: 720)), // Amber Salamander
    (14212, new(12705, [], FishTug.Weak, FishHookset.Precise)), // Gnomefish
    (14213, new(12712, [], FishTug.Strong, FishHookset.Powerful, Weathers: [2, 1])), // Fleece Stingray
    (14214, new(12712, [], FishTug.Legendary, FishHookset.Powerful)), // Nyctosaur
    (14215, new(12709, [], FishTug.Weak, FishHookset.Precise, Weathers: [1, 2], Snagging: true)), // Lava Snail
    (14216, new(12711, [], FishTug.Strong, FishHookset.Powerful)), // Priestfish
    (14217, new(12711, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Coerthan Oyster
    (14218, new(12710, [], FishTug.Weak, FishHookset.Precise, TimeStart: 1080, TimeEnd: 1440, Weathers: [9])), // Oliphant's Trunk
    (14219, new(12711, [], FishTug.Legendary, FishHookset.Powerful)), // Mountain Kraken
    (14220, new(12711, [], FishTug.Strong, FishHookset.Powerful, Weathers: [4, 3])), // Armored Catfish
    // ──────────────────── 3.3 ────────────────────
    (15439, new(29717, [], FishTug.Legendary, FishHookset.Powerful, Snagging: true)), // Magic Bucket
    (15626, new(12711, [], FishTug.Legendary, FishHookset.Precise)), // Fat Purse
    (15627, new(12711, [], FishTug.Legendary, FishHookset.Precise, Snagging: true)), // The Impaler
    (15628, new(12711, [], FishTug.Legendary, FishHookset.Powerful)), // La Reale
    (15629, new(12711, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [11, 4, 3])), // Scaleripper
    (15630, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 120, Weathers: [11, 4, 3])), // The Dreamweaver
    (15631, new(12709, [12754], FishTug.Legendary, FishHookset.Powerful)), // Meteortoise
    (15632, new(12707, [12780], FishTug.Legendary, FishHookset.Powerful)), // The Ewer King
    (15633, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 600)), // Vidofnir
    (15634, new(12712, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 240, TimeEnd: 360, Weathers: [1, 2])), // The Soul of the Martyr
    (15635, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 840, TimeEnd: 960)), // Inkfish
    (15636, new(12712, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [5])), // The Second One
    (15637, new(12710, [12776], FishTug.Legendary, FishHookset.Powerful)), // Augmented High Allagan Helmet
    (15638, new(12705, [12777], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1260, TimeEnd: 120, Weathers: [3])), // Aphotic Pirarucu
    // ──────────────────── 3.4 ────────────────────
    (16742, new(12712, [12805], FishTug.Legendary, FishHookset.Powerful, Weathers: [6], PreviousWeathers: [1])), // Dimorphodon
    (16743, new(28634, [12753], FishTug.Legendary, FishHookset.Powerful, Weathers: [1], PreviousWeathers: [4])), // Basking Shark
    (16744, new(30136, [12776], FishTug.Legendary, FishHookset.Powerful, Weathers: [9], PreviousWeathers: [3])), // Allagan Bladeshark
    (16745, new(12708, [12724], FishTug.Legendary, FishHookset.Precise, Weathers: [16], PreviousWeathers: [16, 15])), // Hailfinder
    (16746, new(28634, [12715], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 1080, Weathers: [16])), // Flarefish
    (16747, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960, Weathers: [1], PreviousWeathers: [3, 4, 11])), // Twin-tongued Carp
    (16748, new(12705, [12757], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1260, TimeEnd: 120, Weathers: [1])), // Madam Butterfly
    (16749, new(12711, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 600, TimeEnd: 780, Weathers: [1], PreviousWeathers: [6])), // Moggle Mogpom
    (16750, new(12712, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 780, Weathers: [2, 1])), // Cirrostratus
    (16751, new(12709, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 120, TimeEnd: 360)), // Hraesvelgr's Tear
    (16752, new(12710, [12776], FishTug.Legendary, FishHookset.Precise)), // Aetherochemical Compound #666
    (16753, new(12705, [12777], FishTug.Legendary, FishHookset.Precise, TimeStart: 360, TimeEnd: 600)), // Hundred-eyed Axolotl
    (16754, new(12706, [12780], FishTug.Legendary, FishHookset.Powerful, TimeStart: 120, TimeEnd: 360, Weathers: [8], PreviousWeathers: [7])), // Bobgoblin Bass
    (16756, new(2607, [12715], FishTug.Legendary, FishHookset.Powerful, Weathers: [16], PreviousWeathers: [15, 16])), // Merciless
    // ──────────────────── 3.5 ────────────────────
    (17562, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Thavnairian Leaf
    (17563, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Ghost Faerie
    (17564, new(28634, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Red Sky Coral
    (17565, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Lovers' Clam
    (17566, new(28634, [], FishTug.Weak, FishHookset.Precise)), // River Shrimp
    (17577, new(12711, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 840, Weathers: [1])), // Bishopfish
    (17578, new(12711, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [16], PreviousWeathers: [15])), // Captain Nemo
    (17579, new(12707, [12730], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720, Weathers: [1], PreviousWeathers: [4])), // Paikiller
    (17580, new(12710, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1080, TimeEnd: 1320, Weathers: [9], PreviousWeathers: [3])), // Ceti
    (17581, new(12712, [12805], FishTug.Legendary, FishHookset.Powerful, Weathers: [9], PreviousWeathers: [2])), // Crystal Pigeon
    (17582, new(12704, [12722], FishTug.Legendary, FishHookset.Powerful, TimeStart: 360, TimeEnd: 480, Weathers: [9], PreviousWeathers: [11, 3, 4])), // Thunderscale
    (17583, new(12709, [12754], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960, Weathers: [1], PreviousWeathers: [1])), // Riddle
    (17584, new(28634, [12754], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960, Weathers: [1, 2], PreviousWeathers: [4, 11, 3])), // The Lord of Lords
    (17585, new(12704, [12757], FishTug.Legendary, FishHookset.Powerful, Weathers: [8], PreviousWeathers: [3, 4])), // The Speaker
    (17586, new(12711, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [6], PreviousWeathers: [3])), // Thousand Fin
    (17587, new(12712, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [6], PreviousWeathers: [1])), // Bloodchaser
    (17588, new(28634, [12754], FishTug.Legendary, FishHookset.Powerful, Predators: [(12800, 3), (12754, 5)], TimeStart: 600, TimeEnd: 900, Weathers: [1, 2])), // Problematicus
    (17589, new(30136, [12776], FishTug.Legendary, FishHookset.Precise, Predators: [(13727, 3)], Weathers: [9])), // Opabinia
    (17590, new(12705, [12757], FishTug.Legendary, FishHookset.Precise, Predators: [(12757, 6)], TimeStart: 60, TimeEnd: 240, Weathers: [1])), // Armor Fish
    (17591, new(12712, [], FishTug.Legendary, FishHookset.Precise, Predators: [(12810, 3), (12753, 3)], TimeStart: 300, TimeEnd: 420, Weathers: [1])), // Sea Butterfly
    (17592, new(12705, [12715], FishTug.Legendary, FishHookset.Precise, Predators: [(12715, 5)], TimeStart: 0, TimeEnd: 180, Weathers: [16])), // Charibenet
    (17593, new(12712, [12805], FishTug.Legendary, FishHookset.Powerful, Predators: [(12805, 5)], TimeStart: 300, TimeEnd: 480, Weathers: [6])), // Raimdellopterus
    ];
}
