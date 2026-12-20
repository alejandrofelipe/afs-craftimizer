// Dados de captura derivados do GatherBuddy (Apache License 2.0)
// https://github.com/Ottermandias/GatherBuddy — GatherBuddy.GameData/Data/Fish/Data6.0.cs..Data6.5.cs
// Extraído em 2026-10-12 (referência: patch 7.5). Manter via diff desses arquivos a cada patch.
// BaitItemId 0 = isca desconhecida na fonte GB (lacuna comunitária); sem .Bite na fonte => Tug/Hookset Unknown.
// Spearfishing fora do escopo (blocos .Spear não entram). Peixes de Ocean Fishing incluídos (.Ocean → OceanTime);
// só os PONTOS de oceano são excluídos da detecção de ponto (FishingSpots).
// OceanTime: .Ocean do GB (extraído 2026-12-19); sem .Ocean = Always.
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public static partial class FishCatchData
{
    private static (uint Id, FishCatchInfo Info)[] EntriesEW() => [
    // ──────────────────── 6.0 ────────────────────
    (35604, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Giant Aetherlouse
    (35605, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Garjana Wrasse
    (35606, new(36589, [], FishTug.Weak, FishHookset.Precise)), // Garlean Clam
    (35607, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Smaragdos
    (36385, new(36592, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Pecten
    (36386, new(36592, [], FishTug.Weak, FishHookset.Precise)), // Northern Herring
    (36387, new(36592, [], FishTug.Weak, FishHookset.Precise)), // Dog-faced Puffer
    (36388, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Cobalt Chromis
    (36389, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Guitarfish
    (36390, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Astacus
    (36392, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Peacock Bass
    (36393, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Academician
    (36394, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Swordspine Snook
    (36395, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Ponderer
    (36396, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Tidal Dahlia
    (36397, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Butterfly Fry
    (36398, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Xenocypris
    (36399, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Topminnow
    (36400, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Tessera
    (36402, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Fat Snook
    (36403, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Prochilodus Luminosus
    (36404, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Mesonauta
    (36405, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Greengill Salmon
    (36407, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Raiamas
    (36408, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Red Bowfin
    (36409, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Macrobrachium Lar
    (36410, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Blowgun
    (36411, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Darksteel Knifefish
    (36412, new(36591, [], FishTug.Strong, FishHookset.Powerful)), // Astacus Aetherius
    (36414, new(36589, [36412], FishTug.Strong, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960, Weathers: [2])), // Labyrinthos Tilapia
    (36415, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Trunkblessed
    (36417, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Seema Duta
    (36418, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Longear Sunfish
    (36419, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Silver Characin
    (36420, new(36592, [], FishTug.Weak, FishHookset.Precise)), // Thavnairian Goby
    (36421, new(36592, [], FishTug.Weak, FishHookset.Precise)), // Qeyiq Sole
    (36422, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Gwl Crab
    (36423, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Pantherscale Grouper
    (36425, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Fate's Design
    (36426, new(36593, [], FishTug.Strong, FishHookset.Powerful)), // Shadowdart Sardine
    (36427, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Paksa Fish
    (36430, new(36592, [], FishTug.Strong, FishHookset.Powerful)), // Golden Barramundi
    (36431, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Kadjaya's Castaway
    (36432, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Marid Frog
    (36434, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Bluegill
    (36435, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Bronze Pipira
    (36436, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Green Swordtail
    (36438, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Ksirapayin
    (36439, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Wakeful Watcher
    (36440, new(36591, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1440, Weathers: [2])), // Red Drum
    (36441, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Forgeflame
    (36442, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Bicuda
    (36443, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Radzbalik
    (36444, new(36589, [], FishTug.Weak, FishHookset.Precise)), // Half-moon Betta
    (36446, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Banana Eel
    (36447, new(36590, [], FishTug.Weak, FishHookset.Precise)), // Handy Hamsa
    (36448, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Flowerhorn
    (36449, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Thavnairian Caiman
    (36450, new(36592, [], FishTug.Weak, FishHookset.Precise)), // Fiery Goby
    (36451, new(36593, [], FishTug.Weak, FishHookset.Precise)), // Puff-paya
    (36452, new(36593, [], FishTug.Strong, FishHookset.Powerful)), // Narunnairian Octopus
    (36453, new(36593, [36451], FishTug.Strong, FishHookset.Powerful)), // Roosterfish
    (36454, new(36593, [36451], FishTug.Legendary, FishHookset.Powerful, Weathers: [2])), // Basilosaurus
    (36456, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Eblan Trout
    (36457, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Animulus
    (36458, new(36591, [], FishTug.Strong, FishHookset.Powerful)), // Cerule Core
    (36459, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Icepike
    (36460, new(36589, [], FishTug.Weak, FishHookset.Precise)), // Dark Crown
    (36461, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Imperial Pleco
    (36462, new(36589, [], FishTug.Strong, FishHookset.Powerful)), // Bluetail
    (36463, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Star-blue Guppy
    (36465, new(36589, [], FishTug.Weak, FishHookset.Precise)), // Lunar Cichlid
    (36466, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Teareye
    (36467, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Replipirarucu
    (36468, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Feverfish
    (36470, new(36595, [], FishTug.Weak, FishHookset.Precise)), // Calicia
    (36471, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Protomyke #987
    (36472, new(36595, [36470], FishTug.Legendary, FishHookset.Powerful, Weathers: [2])), // Lunar Deathworm
    (36473, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Fleeting Brand
    (36475, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Regotoise
    (36476, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Isle Skipper
    (36477, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Iribainion
    (36478, new(36591, [], FishTug.Weak, FishHookset.Precise)), // Albino Loach
    (36479, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Golden Shiner
    (36480, new(36591, [36478], FishTug.Strong, FishHookset.Powerful, Weathers: [3])), // Mangar
    (36481, new(36589, [], FishTug.Weak, FishHookset.Precise)), // Dermogenys
    (36484, new(36590, [], FishTug.Weak, FishHookset.Precise)), // Antheia
    (36485, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Colossoma
    (36487, new(36594, [], FishTug.Weak, FishHookset.Precise)), // Superstring
    (36488, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Star Eater
    (36489, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Vacuum Shrimp
    (36491, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Cosmic Noise
    (36492, new(36594, [], FishTug.Weak, FishHookset.Precise)), // Glassfish
    (36494, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Foun Myhk
    (36495, new(36594, [], FishTug.Weak, FishHookset.Precise)), // Dragonscale
    (36496, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Ypupîara
    (36497, new(36594, [], FishTug.Strong, FishHookset.Powerful)), // Eehs Forhnesh
    (36499, new(36588, [], FishTug.Strong, FishHookset.Powerful)), // Katoptron
    (36501, new(36590, [], FishTug.Weak, FishHookset.Precise)), // Comet Tail
    (36502, new(36590, [], FishTug.Strong, FishHookset.Powerful)), // Aoide
    (36503, new(36588, [], FishTug.Weak, FishHookset.Precise)), // Protoflesh
    (36505, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Wandering Starscale
    (36506, new(36596, [], FishTug.Weak, FishHookset.Precise)), // Wormhole Worm
    (36507, new(36596, [], FishTug.Weak, FishHookset.Precise)), // Unidentified Flying Biomass II
    (36508, new(36596, [], FishTug.Strong, FishHookset.Powerful)), // Triaina
    (36509, new(36596, [], FishTug.Weak, FishHookset.Precise)), // Sophos Deka-okto
    (36510, new(36596, [], FishTug.Strong, FishHookset.Powerful)), // Class Twenty-four
    (36511, new(36596, [], FishTug.Strong, FishHookset.Powerful)), // Terrifyingway
    (36512, new(36596, [], FishTug.Strong, FishHookset.Powerful)), // Alien Mertone
    (36513, new(36597, [], FishTug.Strong, FishHookset.Powerful)), // Monster Carrot
    (36514, new(36596, [], FishTug.Weak, FishHookset.Precise)), // Argonaut
    (36515, new(36596, [], FishTug.Strong, FishHookset.Powerful)), // Echinos
    (36516, new(36596, [], FishTug.Strong, FishHookset.Powerful)), // Space Bishop
    (36517, new(36597, [], FishTug.Strong, FishHookset.Powerful)), // Alyketos
    (36518, new(36597, [], FishTug.Strong, FishHookset.Powerful)), // Horizon Event
    (36519, new(36596, [], FishTug.Strong, FishHookset.Powerful)), // E.B.E.-9318
    (36520, new(36596, [36518], FishTug.Strong, FishHookset.Powerful)), // Unbegotten
    (36521, new(36597, [36518], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240)), // Phallaina
    // ──────────────────── 6.1 ────────────────────
    (36679, new(36593, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440)), // Aetherolectric Guitarfish
    (36680, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 1320, Weathers: [3])), // Jumbo Snook
    (36681, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 480)), // Earful
    (36682, new(36591, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [8])), // Hippo Frog
    (36683, new(36589, [36458], FishTug.Legendary, FishHookset.Powerful, Weathers: [15])), // Rimepike
    (36684, new(36595, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 840, Weathers: [49])), // Foun Ahlm
    (36685, new(36597, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720, Weathers: [149])), // Forbiddingway
    (36686, new(36593, [], FishTug.Strong, FishHookset.Powerful)), // Thavnairian Calamari
    (36660, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Seedtoad
    (36662, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Holier-than Mogpom
    (36663, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Chalky Coral
    // ──────────────────── 6.2 ────────────────────
    (37697, new(36591, [36447], FishTug.Strong, FishHookset.Powerful, TimeStart: 180, TimeEnd: 360)), // Mayashell
    (37845, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1200, Weathers: [15])), // Greatsword Snook
    (37846, new(36590, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960, Weathers: [3], PreviousWeathers: [1, 2])), // Swampsucker Bowfin
    (37847, new(36592, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4], PreviousWeathers: [1, 2])), // Lale Crab
    (37848, new(36590, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960, Weathers: [7, 8], PreviousWeathers: [1, 2])), // Bigcuda
    (37849, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 120, TimeEnd: 480, Weathers: [15], PreviousWeathers: [3, 4])), // Sovereign Shadow
    (37850, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 120)), // Disappirarucu
    (37851, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 120, TimeEnd: 240, Weathers: [149])), // Starscryer
    (37852, new(36597, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 120, TimeEnd: 240, Weathers: [49])), // Argonauta argo
    (37853, new(29717, [36478], FishTug.Legendary, FishHookset.Powerful, Weathers: [49])), // Planetes
    // ──────────────────── 6.3 ────────────────────
    (38810, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Ondo Kelp
    (38812, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Purpure Cod
    (38814, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Il Lydha
    (38830, new(36591, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 480, TimeEnd: 840, Weathers: [1], PreviousWeathers: [2])), // Catastrophizer
    (38831, new(36590, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [7], PreviousWeathers: [3])), // Mossgill Salmon
    (38832, new(36592, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440, Weathers: [1], PreviousWeathers: [3])), // Vidyutvat Wrasse
    (38833, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 120, Weathers: [7])), // Browned Banana Eel
    (38834, new(36595, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 780, Weathers: [49])), // Frozen Regotoise
    (38835, new(36594, [36489], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 240, Weathers: [149])), // Cosmic Haze
    (38836, new(36591, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 240, TimeEnd: 600, Weathers: [1], PreviousWeathers: [3])), // Antheian Dahlia
    (38935, new(36593, [], FishTug.Weak, FishHookset.Precise)), // Jhinga
    (39240, new(36591, [], FishTug.Weak, FishHookset.Precise, TimeStart: 300, TimeEnd: 480)), // Phyllinos
    (38792, new(38808, [], FishTug.Weak, FishHookset.Precise)), // Platinum Seahorse
    (38793, new(38808, [], FishTug.Strong, FishHookset.Powerful)), // Clavekeeper
    (38798, new(38808, [], FishTug.Weak, FishHookset.Precise)), // Mirror Image
    (38799, new(38808, [], FishTug.Strong, FishHookset.Powerful)), // Spangled Pirarucu
    // ──────────────────── 6.4 ────────────────────
    (39809, new(38808, [], FishTug.Weak, FishHookset.Precise)), // Gold Dustfish
    (39810, new(38808, [], FishTug.Strong, FishHookset.Powerful)), // Forgiven Melancholy
    (39815, new(38808, [], FishTug.Weak, FishHookset.Precise)), // Oil Slick
    (39816, new(38808, [], FishTug.Weak, FishHookset.Precise)), // Gonzalo's Grace
    (39879, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 120, Weathers: [2], PreviousWeathers: [7])), // Onyx Knifefish
    (39880, new(36589, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [3], PreviousWeathers: [4])), // Wakeful Warden
    (39881, new(36593, [36451, 36454], FishTug.Legendary, FishHookset.Powerful, Weathers: [2])), // Basilosaurus Rex
    (39882, new(36595, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 1200, Weathers: [49], PreviousWeathers: [149])), // Eehs Fan
    (39883, new(36590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1200, TimeEnd: 1320, Weathers: [1, 2], PreviousWeathers: [49])), // Gilt Dermogenys
    (39912, new(36589, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1140)), // The Fury's Aegis
    (40521, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Pink Shrimp
    (40522, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Sirensong Mussel
    (40523, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Arrowhead
    (40524, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Deepshade Sardine
    (40525, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 7])), // Sirensong Mullet
    (40526, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, Weathers: [1, 2, 7, 10])), // Selkie Puffer
    (40527, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Poet's Pipe
    (40528, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Marine Matanga
    (40529, new(29716, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 7, 10])), // Spectral Coelacanth
    (40530, new(29716, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(40527, 2)])), // Dusk Shark
    (40531, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Mermaid Scale
    (40532, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Sunset | FishOceanTime.Day)), // Broadhead
    (40533, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Night)), // Vivid Pink Shrimp
    (40534, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Sunken Coelacanth
    (40535, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Siren's Sigh
    (40536, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Night)), // Black-jawed Helicoprion
    (40537, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Impostopus
    (40538, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Jade Mantis Shrimp
    (40539, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Nymeia's Wheel
    (40540, new(36593, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(40534, 3)], OceanTime: FishOceanTime.Day)), // Taniwha
    (40541, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Ruby Herring
    (40542, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Whirlpool Turban
    (40543, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Leopard Prawn
    (40544, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Spear Squid
    (40545, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 7])), // Floating Lantern
    (40546, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 7, 8])), // Rubescent Tatsunoko
    (40547, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Hatatate
    (40548, new(29714, [40543], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Silent Shark
    (40549, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 7, 8])), // Spectral Wrasse
    (40550, new(29714, [], FishTug.Legendary, FishHookset.Precise, Predators: [(40548, 2)])), // Mizuhiki
    (40551, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Snapping Koban
    (40552, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Silkweft Prawn
    (40553, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Stingfin Trevally
    (40554, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Swordtip Squid
    (40555, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Mailfish
    (40556, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Idaten's Bolt
    (40557, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Sunset | FishOceanTime.Day)), // Maelstrom Turban
    (40558, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Shoshitsuki
    (40559, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Spadefish
    (40560, new(29715, [40551], FishTug.Legendary, FishHookset.Powerful, Predators: [(40558, 2)], OceanTime: FishOceanTime.Night)), // Glass Dragon
    (40561, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Crimson Kelp
    (40562, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Reef Squid
    (40563, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4, 9])), // Pinebark Flounder
    (40564, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 5, 6])), // Mantle Moray
    (40565, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Shisui Goby
    (40566, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 5, 9])), // Sanbaso
    (40567, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Barded Lobster
    (40568, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Violet Sentry
    (40569, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 5, 6, 9])), // Spectral Snake Eel
    (40570, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(40561, 3)])), // Heavensent Shark
    (40571, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Fleeting Squid
    (40572, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Bowbarb Lobster
    (40573, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Pitch Pickle
    (40574, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Senbei Octopus
    (40575, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Tentacle Thresher
    (40576, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Night)), // Bekko Rockhugger
    (40577, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Yellow Iris
    (40578, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Night)), // Crimson Sentry
    (40579, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Flying Squid
    (40580, new(27590, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(40571, 2), (40579, 1)], OceanTime: FishOceanTime.Sunset)), // Hells' Claw
    (40581, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Catching Carp
    (40582, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Garlean Bluegill
    (40583, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Yanxian Softshell
    (40584, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 7, 8])), // Princess Salmon
    (40585, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 7])), // Calligraph
    (40586, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Singular Shrimp
    (40587, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Brocade Carp
    (40588, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Yanxian Sturgeon
    (40589, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 7, 8])), // Spectral Kotsu Zetsu
    (40590, new(29716, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(40581, 3)])), // Fishy Shark
    (40591, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Gensui Shrimp
    (40592, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Yato-no-kami
    (40593, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Heron's Eel
    (40594, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Crowshadow Mussel
    (40595, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Yanxian Goby
    (40596, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Iridescent Trout
    (40597, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Night)), // Un-Namazu
    (40598, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Night)), // Gakugyo
    (40599, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Ginrin Goshiki
    (40600, new(12704, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(40595, 2), (40591, 1)], OceanTime: FishOceanTime.Day)), // Jewel of Plum Spring
    // ──────────────────── 6.5 ────────────────────
    (41058, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Ossicula
    (41059, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Kitty Herring
    (41061, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Sarikuyruk
    (41401, new(36591, [36412], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720, Weathers: [2], PreviousWeathers: [3])), // Circuit Tilapia
    (41402, new(36593, [36426], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240, Weathers: [1], PreviousWeathers: [2])), // Durdina Fish
    (41403, new(36591, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(36449, 5)], TimeStart: 240, TimeEnd: 480, Weathers: [2], PreviousWeathers: [3])), // Mayaman
    (41404, new(36595, [36470], FishTug.Legendary, FishHookset.Powerful, TimeStart: 120, TimeEnd: 480, Weathers: [148], PreviousWeathers: [2])), // Chlorophos Deathworm
    (41405, new(36591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 1320, Weathers: [2], PreviousWeathers: [149])), // Starscale Ephemeris
    (41406, new(36597, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960, Weathers: [49], PreviousWeathers: [2])), // E.B.E.-852738
    (41419, new(36594, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1140, TimeEnd: 1320)), // Stargilt Lobster
    (41298, new(38808, [], FishTug.Strong, FishHookset.Powerful)), // Deadwood Shadow
    (41299, new(38808, [41302], FishTug.Strong, FishHookset.Powerful)), // Ronkan Bullion
    (41300, new(38808, [], FishTug.Weak, FishHookset.Precise)), // Little Bounty
    (41301, new(38808, [], FishTug.Strong, FishHookset.Powerful, Predators: [(41300, 3)])), // Saint Fathric's Face
    (41302, new(38808, [], FishTug.Weak, FishHookset.Precise)), // Golding
    (41407, new(36591, [36412], FishTug.Legendary, FishHookset.Powerful, Predators: [(36412, 3)], TimeStart: 540, TimeEnd: 720, Weathers: [2], PreviousWeathers: [1])), // Hyphalosaurus
    (41408, new(36593, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(36454, 12)], TimeStart: 840, TimeEnd: 960, Weathers: [2], PreviousWeathers: [8])), // Gharlichthys
    (41409, new(36591, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(36458, 3)], TimeStart: 960, TimeEnd: 1440, Weathers: [15], PreviousWeathers: [2])), // Snowy Parexus
    (41410, new(36590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 930, TimeEnd: 990, Weathers: [49], PreviousWeathers: [2])), // Furcacauda
    (41411, new(36595, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 600, Weathers: [2], PreviousWeathers: [148])), // Lopoceras Elegans
    (41412, new(36597, [36518], FishTug.Legendary, FishHookset.Powerful, Predators: [(36521, 1), (36520, 2), (36519, 3)], TimeStart: 0, TimeEnd: 480, Weathers: [149], PreviousWeathers: [49])), // Sidereal Whale
    ];
}
