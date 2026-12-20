// Dados de captura derivados do GatherBuddy (Apache License 2.0)
// https://github.com/Ottermandias/GatherBuddy — GatherBuddy.GameData/Data/Fish/Data5.0.cs..Data5.5.cs
// Extraído em 2026-10-12 (referência: patch 7.5). Manter via diff desses arquivos a cada patch.
// BaitItemId 0 = isca desconhecida na fonte GB (lacuna comunitária); sem .Bite na fonte => Tug/Hookset Unknown.
// Spearfishing fora do escopo (blocos .Spear não entram). Peixes de Ocean Fishing incluídos (.Ocean → OceanTime);
// só os PONTOS de oceano são excluídos da detecção de ponto (FishingSpots).
// OceanTime: .Ocean do GB (extraído 2026-12-19); sem .Ocean = Always.
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public static partial class FishCatchData
{
    private static (uint Id, FishCatchInfo Info)[] EntriesShB() => [
    // ──────────────────── 5.0 ────────────────────
    (26746, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Eighteyes Eel
    (26747, new(27583, [], FishTug.Weak, FishHookset.Precise)), // Creamy Oyster
    (26748, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Brightmirror Clam
    (26749, new(27584, [], FishTug.Strong, FishHookset.Powerful)), // Amber Monkfish
    (27410, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Crystarium Tetra
    (27411, new(27582, [], FishTug.Strong, FishHookset.Powerful)), // Laxan Carp
    (27412, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Asteroidea
    (27413, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Jacketed Snail
    (27414, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Lover's Flower
    (27415, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Sinspitter
    (27416, new(27589, [], FishTug.Weak, FishHookset.Precise)), // Wandering Catfish
    (27417, new(27582, [], FishTug.Strong, FishHookset.Powerful)), // Crystal Knife
    (27418, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Skeletonfish
    (27419, new(27583, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Milky Coral
    (27420, new(27583, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Gravel Mussel
    (27421, new(27583, [], FishTug.Weak, FishHookset.Precise)), // Crimson Sea Spider
    (27422, new(27583, [], FishTug.Weak, FishHookset.Precise)), // Bonefish
    (27423, new(27583, [], FishTug.Weak, FishHookset.Precise)), // Eulmore Butterfly
    (27424, new(27590, [], FishTug.Strong, FishHookset.Powerful)), // Red Hammerhead
    (27425, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Hard Candy
    (27426, new(27589, [], FishTug.Weak, FishHookset.Precise)), // Water Ball
    (27427, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Abyssal Snail
    (27428, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Clean Saucer
    (27429, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Rabbit Skipper
    (27430, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Xanthic Bass
    (27431, new(27587, [], FishTug.Strong, FishHookset.Powerful)), // Albino Caiman
    (27432, new(27589, [], FishTug.Weak, FishHookset.Precise, Weathers: [1])), // Platinum Guppy
    (27433, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Misty Killifish
    (27434, new(27589, [], FishTug.Weak, FishHookset.Precise)), // Albino Rock Crab
    (27435, new(27589, [], FishTug.Weak, FishHookset.Precise)), // Snakeskin Discus
    (27436, new(27585, [], FishTug.Strong, FishHookset.Powerful)), // Albino Garfish
    (27437, new(27589, [], FishTug.Legendary, FishHookset.Powerful)), // Vicejaw
    (27438, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Skulleater
    (27439, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Toffee Snail
    (27440, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Watts Trout
    (27441, new(27589, [], FishTug.Strong, FishHookset.Powerful)), // Hucho Taimen
    (27442, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Winged Hatchetfish
    (27443, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Noble's Fan
    (27444, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Zebra Catfish
    (27445, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Sepia Sole
    (27446, new(27583, [], FishTug.Weak, FishHookset.Precise)), // Shellfracture Kelp
    (27447, new(27583, [], FishTug.Strong, FishHookset.Powerful)), // Blood Cloud
    (27448, new(27583, [], FishTug.Weak, FishHookset.Precise)), // Kholusian Flounder
    (27449, new(27583, [], FishTug.Weak, FishHookset.Precise)), // South Kholusian Cod
    (27450, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Razorfish
    (27451, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Rose Shrimp
    (27452, new(27583, [], FishTug.Weak, FishHookset.Precise)), // Shapeshifter
    (27453, new(27588, [], FishTug.Strong, FishHookset.Powerful)), // Minstrelfish
    (27454, new(27588, [27457], FishTug.Strong, FishHookset.Powerful)), // Kholusian Wrasse
    (27455, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Weedy Seadragon
    (27456, new(27588, [27457], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1440, Weathers: [4, 3])), // Henodus
    (27457, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Spearhead Squid
    (27458, new(27584, [], FishTug.Weak, FishHookset.Precise)), // Shadow Crab
    (27459, new(27584, [], FishTug.Weak, FishHookset.Precise)), // Desert Dustfish
    (27460, new(27584, [], FishTug.Strong, FishHookset.Powerful)), // Hornhelm
    (27461, new(27584, [], FishTug.Weak, FishHookset.Precise)), // Web-footed Sand Gecko
    (27462, new(27584, [], FishTug.Weak, FishHookset.Precise)), // Sand Egg
    (27463, new(27584, [], FishTug.Strong, FishHookset.Powerful)), // Amber Lamprey
    (27464, new(27586, [], FishTug.Legendary, FishHookset.Powerful)), // Desert Saw
    (27465, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Garik Crab
    (27466, new(27584, [27461], FishTug.Strong, FishHookset.Powerful)), // Nabaath Manta
    (27467, new(27584, [27461], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 1080, Weathers: [14, 1, 2])), // Thorned Lizard
    (27468, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Spotted Blue-eye
    (27469, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Official Ball
    (27470, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Grey Skipper
    (27471, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Pixie Fish
    (27472, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Blood-eyed Frog
    (27473, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Cherry Herring
    (27474, new(27589, [], FishTug.Weak, FishHookset.Precise)), // Wimple Carp
    (27475, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Lemonfish
    (27476, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Rebel
    (27477, new(27589, [], FishTug.Weak, FishHookset.Precise)), // Wild Red Betta
    (27478, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Spotted Ctenopoma
    (27479, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Cerulean Loach
    (27480, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Golden Lobster
    (27481, new(27589, [], FishTug.Weak, FishHookset.Precise, Weathers: [1])), // Toadhead
    (27482, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Clawbow
    (27483, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Black Tri-star
    (27484, new(27585, [], FishTug.Weak, FishHookset.Precise)), // Robber Crab
    (27485, new(27587, [], FishTug.Strong, FishHookset.Powerful)), // Darkroot
    (27486, new(27582, [], FishTug.Weak, FishHookset.Precise)), // Yellow Pipira
    (27487, new(27585, [], FishTug.Strong, FishHookset.Powerful)), // Oathfish
    (27488, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Night's Bass
    (27489, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Rak'tika Trout
    (27490, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Clown Tetra
    (27491, new(27587, [27490], FishTug.Strong, FishHookset.Powerful)), // Eryops
    (27492, new(27587, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 720, TimeEnd: 1200)), // Diamond Pipira
    (27493, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Silver Kitten
    (27494, new(27589, [], FishTug.Weak, FishHookset.Precise, TimeStart: 0, TimeEnd: 480, Weathers: [4])), // Darkdweller
    (27495, new(27588, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Deep Purple Coral
    (27496, new(27588, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Sycorax
    (27497, new(27583, [], FishTug.Strong, FishHookset.Powerful)), // Stormfish
    (27498, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Azure Sea Spider
    (27499, new(27583, [], FishTug.Strong, FishHookset.Powerful)), // Caliban
    (27500, new(27588, [], FishTug.Strong, FishHookset.Powerful, Weathers: [2])), // Hoodwinker
    (27501, new(27590, [], FishTug.Weak, FishHookset.Precise)), // Bubble Angler
    (27502, new(27590, [], FishTug.Strong, FishHookset.Powerful)), // Ondo Harpoon
    (27503, new(27590, [], FishTug.Strong, FishHookset.Powerful)), // Ondobane
    (27504, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Stippled Eel
    (27505, new(27590, [], FishTug.Weak, FishHookset.Precise)), // Seatrap
    (27506, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Ancient Shrimp
    (27507, new(27588, [27506], FishTug.Weak, FishHookset.Precise)), // Yeti Crab
    (27508, new(27588, [27506], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960, Weathers: [1])), // Aapoak
    (27509, new(27588, [], FishTug.Strong, FishHookset.Powerful)), // Cyan Sea Devil
    (27510, new(27590, [], FishTug.Weak, FishHookset.Precise)), // Pancake Octopus
    (27511, new(27588, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Maneater Clam
    (27512, new(27590, [], FishTug.Weak, FishHookset.Precise)), // Stargazer
    (27513, new(27588, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Sweetflesh Oyster
    (27514, new(27588, [], FishTug.Weak, FishHookset.Precise)), // Rainbow Shrimp
    (27515, new(27590, [], FishTug.Strong, FishHookset.Powerful)), // Predator
    // ──────────────────── 5.1 ────────────────────
    (28065, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1080, TimeEnd: 1320)), // Loose Pendant
    (28066, new(27590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 720, TimeEnd: 1200, Weathers: [1])), // Winged Dame
    (28067, new(27589, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4])), // The Unforgiven
    (28068, new(27585, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [7])), // Bronze Sole
    (28069, new(27586, [27460], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 360, Weathers: [11])), // The Horned King
    (28070, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1200, TimeEnd: 1440, Weathers: [2, 1])), // The Sound of Fury
    (28071, new(27587, [27490, 27491], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 720)), // Priest of Yx'Lokwa
    (28072, new(27590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 360, TimeEnd: 600, Weathers: [3])), // Starchaser
    (28189, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Laxan Inkhorn
    (28190, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // White Oil Perch
    (28191, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Faeshine Clam
    (28192, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Areng Dire
    (28193, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Kholusian King Crab
    (28719, new(27590, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Sweetmeat Mussel
    // ──────────────────── 5.2 ────────────────────
    (28925, new(27589, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1440, Weathers: [3, 4], PreviousWeathers: [1, 2])), // The Jaws of Undeath
    (28926, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 0, TimeEnd: 120)), // White Ronso
    (28927, new(27584, [27461], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960, Weathers: [1])), // Ambling Caltrop
    (28928, new(27585, [], FishTug.Legendary, FishHookset.Precise, Weathers: [4], PreviousWeathers: [2, 1])), // Fae Rainbow
    (28929, new(27587, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 120, TimeEnd: 720, Weathers: [1, 2], PreviousWeathers: [3, 4])), // Black Jet
    (28930, new(27590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 720, TimeEnd: 840, Weathers: [2, 1])), // Ondo Sigh
    (28937, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Galadion Goby
    (28938, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Galadion Chovy
    (28939, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Rosy Bream
    (28940, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 15, 16])), // Tripod Fish
    (28941, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Sunfly
    (28942, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 7])), // Tarnished Shark
    (29673, new(30136, [], FishTug.Weak, FishHookset.Precise)), // Thinker's Coral
    (29678, new(30136, [], FishTug.Weak, FishHookset.Precise)), // Dragonspine
    (29718, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4, 15])), // Tossed Dagger
    (29719, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 7, 8])), // Jasperhead
    (29720, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Merlthor Lobster
    (29721, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Heavenswimmer
    (29722, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Ghoul Barracuda
    (29723, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Leopard Eel
    (29724, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Marine Bomb
    (29725, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Momora Mora
    (29726, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Merlthor Butterfly
    (29727, new(29715, [29722], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Gladius
    (29728, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 11])), // Rhotano Wahoo
    (29729, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Rhotano Sardine
    (29730, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Deep Plaice
    (29731, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 3)), // Crimson Monkfish
    (29732, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Lampfish
    (29733, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 11, 26])), // Ogre Eel
    (29734, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Cyan Octopus
    (29735, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4)), // Chrome Hammerhead
    (29736, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Floefish
    (29737, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Megasquid
    (29738, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Oschon's Stone
    (29739, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // La Noscean Jelly
    (29740, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, Weathers: [1, 2, 5, 6])), // Shaggy Seadragon
    (29741, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Net Crawler
    (29742, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Dark Nautilus
    (29743, new(29714, [29718], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Elder Dinichthys
    (29744, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(28938, 3)])), // Drunkfish
    (29745, new(29716, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(29727, 1)])), // Little Leviathan
    (29746, new(29715, [], FishTug.Legendary, FishHookset.Precise, Predators: [(29731, 2)])), // Sabaton
    (29747, new(29714, [], FishTug.Legendary, FishHookset.Precise, Predators: [(29743, 1)])), // Shooting Star
    (29748, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Hammerclaw
    (29749, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Heavenskey
    (29750, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Ghost Shark
    (29751, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Quicksilver Blade
    (29752, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Navigator's Print
    (29753, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Casket Oyster
    (29754, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Fishmonger
    (29755, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Mythril Sovereign
    (29756, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Nimble Dancer
    (29757, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Sunset)), // Sea Nettle
    (29758, new(29714, [29761], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Great Grandmarlin
    (29759, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Shipwreck's Sail
    (29760, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Azeyma's Sleeve
    (29761, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Hi-aetherlouse
    (29762, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Night)), // Floating Saucer
    (29763, new(29714, [29761], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Night)), // Aetheric Seadragon
    (29764, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Sunset)), // Coral Seadragon
    (29765, new(29714, [29761], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Roguesaurus
    (29766, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Merman's Mane
    (29767, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Sweeper
    (29768, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Silencer
    (29769, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Deep-sea Eel
    (29770, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Day)), // Executioner
    (29771, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Wild Urchin
    (29772, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // True Barramundi
    (29773, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Night)), // Mopbeard
    (29774, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, OceanTime: FishOceanTime.Night)), // Slipsnail
    (29775, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Aronnax
    (29776, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Coccosteus
    (29777, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Night)), // Bartholomew the Chopper
    (29778, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Prowler
    (29779, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Charlatan Survivor
    (29780, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Prodigal Son
    (29781, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 3)), // Gugrusaurus
    (29782, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Sunset)), // Funnel Shark
    (29783, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // The Fallen One
    (29784, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 7, 8])), // Spectral Megalodon
    (29785, new(29715, [], FishTug.Legendary, FishHookset.Precise, Weathers: [2, 3, 4, 5, 6])), // Spectral Discus
    (29786, new(29714, [], FishTug.Legendary, FishHookset.Precise, Weathers: [2, 3, 4, 15, 16])), // Spectral Sea Bo
    (29787, new(29716, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 11, 26])), // Spectral Bass
    (29788, new(2603, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(29749, 2), (29752, 1)], OceanTime: FishOceanTime.Night)), // Sothis
    (29789, new(2613, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(29758, 2)], OceanTime: FishOceanTime.Night)), // Coral Manta
    (29790, new(2591, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(29769, 1), (29768, 1)], OceanTime: FishOceanTime.Sunset)), // Stonescale
    (29791, new(2619, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(29781, 3)], OceanTime: FishOceanTime.Day)), // Elasmosaurus
    (29994, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Cloudskipper — isca desconhecida na fonte GB
    (29995, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Meditator — isca desconhecida na fonte GB
    (29996, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Coeurlfish — isca desconhecida na fonte GB
    (29997, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Garpike — isca desconhecida na fonte GB
    (29998, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Pirarucu — isca desconhecida na fonte GB
    (29999, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Brown Bolo — isca desconhecida na fonte GB
    (30000, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Bitterling — isca desconhecida na fonte GB
    (30001, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Caiman — isca desconhecida na fonte GB
    (30002, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Cloud Cutter — isca desconhecida na fonte GB
    (30003, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Vampiric Tapestry — isca desconhecida na fonte GB
    (30004, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Tupuxuara — isca desconhecida na fonte GB
    (30005, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Skybuilders' Blind Manta — isca desconhecida na fonte GB
    (30006, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Rhomaleosaurus — isca desconhecida na fonte GB
    (30007, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Gobbie Mask — isca desconhecida na fonte GB
    (30008, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Pterodactyl — isca desconhecida na fonte GB
    (30009, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Skyfish — isca desconhecida na fonte GB
    (30010, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Cometfish — isca desconhecida na fonte GB
    (30011, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Anomalocaris — isca desconhecida na fonte GB
    (30012, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Rhamphorhynchus — isca desconhecida na fonte GB
    (30013, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 2 Artisanal Skybuilders' Dragon's Soul — isca desconhecida na fonte GB
    // ──────────────────── 5.3 ────────────────────
    (30432, new(27582, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1350, TimeEnd: 1410, Weathers: [1, 2])), // The Sinsteeped
    (30433, new(27589, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [1, 2], PreviousWeathers: [4])), // Sweetheart
    (30434, new(27589, [], FishTug.Legendary, FishHookset.Powerful)), // Giant Taimen
    (30435, new(27585, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 360, TimeEnd: 480, Weathers: [7])), // Leannisg
    (30436, new(27589, [], FishTug.Legendary, FishHookset.Precise, Weathers: [1], PreviousWeathers: [1, 2])), // Gold Hammer
    (30437, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1080, TimeEnd: 1440, Weathers: [4], PreviousWeathers: [1, 2])), // Recordkiller
    (30438, new(27590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 0, TimeEnd: 180, Weathers: [1], PreviousWeathers: [3])), // The Mother of All Pancakes
    (30439, new(27590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1080, TimeEnd: 1200, Weathers: [1])), // Opal Shrimp
    (30487, new(27590, [], FishTug.Weak, FishHookset.Precise)), // Blue Crab
    (30488, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Hoplite
    (30489, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Hook Fish
    (30490, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Cloudweed
    (30491, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Fatty Herring
    (30492, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Inkshell
    (30593, new(27587, [], FishTug.Weak, FishHookset.Precise)), // Fuchsia Bloom
    (31129, new(30136, [], FishTug.Weak, FishHookset.Precise)), // Petal Shell
    (31134, new(30136, [], FishTug.Strong, FishHookset.Powerful)), // Allagan Hunter
    (31578, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Thunderbolt Sculpin — isca desconhecida na fonte GB
    (31579, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Alligator Snapping Turtle — isca desconhecida na fonte GB
    (31580, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Bonytongue — isca desconhecida na fonte GB
    (31581, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Hermit Goby — isca desconhecida na fonte GB
    (31582, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Mudskipper — isca desconhecida na fonte GB
    (31583, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Steppe Bullfrog — isca desconhecida na fonte GB
    (31584, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Golden Loach — isca desconhecida na fonte GB
    (31585, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Bass — isca desconhecida na fonte GB
    (31586, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Cherax — isca desconhecida na fonte GB
    (31587, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Marimo — isca desconhecida na fonte GB
    (31588, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Catfish — isca desconhecida na fonte GB
    (31589, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Ricefish — isca desconhecida na fonte GB
    (31590, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Scorpionfly — isca desconhecida na fonte GB
    (31591, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Whiteloom — isca desconhecida na fonte GB
    (31592, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Pteranodon — isca desconhecida na fonte GB
    (31593, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' King's Mantle — isca desconhecida na fonte GB
    (31594, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Blue Medusa — isca desconhecida na fonte GB
    (31595, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Skybuilders' Gurnard — isca desconhecida na fonte GB
    (31596, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Oscar — isca desconhecida na fonte GB
    (31597, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Blind Manta — isca desconhecida na fonte GB
    (31598, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Mosasaur — isca desconhecida na fonte GB
    (31599, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Storm Chaser — isca desconhecida na fonte GB
    (31600, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Archaeopteryx — isca desconhecida na fonte GB
    (31601, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Wyvern — isca desconhecida na fonte GB
    (31602, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Cloudshark — isca desconhecida na fonte GB
    (31603, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 3 Artisanal Skybuilders' Helicoprion — isca desconhecida na fonte GB
    // ──────────────────── 5.4 ────────────────────
    (31770, new(30136, [], FishTug.Strong, FishHookset.Powerful)), // Flintstrike
    (31771, new(30136, [], FishTug.Weak, FishHookset.Precise)), // Pickled Pom
    (32049, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 360, TimeEnd: 480, Weathers: [2], PreviousWeathers: [1])), // Moonlight Guppy
    (32050, new(27585, [], FishTug.Legendary, FishHookset.Precise, Weathers: [4], PreviousWeathers: [3, 4])), // Steel Fan
    (32051, new(27588, [27457], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 1440, Weathers: [3])), // Henodus Grandis
    (32052, new(27585, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 720, TimeEnd: 960, Weathers: [10], PreviousWeathers: [2])), // Sunken Tome
    (32053, new(27587, [27492], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 1200, Weathers: [4])), // Pearl Pipira
    (32054, new(27590, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 600, Weathers: [3], PreviousWeathers: [1])), // The Ondotaker
    (32055, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Tortoiseshell Crab
    (32056, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Lady's Cameo
    (32057, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Metallic Boxfish
    (32058, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Goobbue Ray
    (32059, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4, 9])), // Watermoura
    (32060, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 9, 10])), // King Cobrafish
    (32061, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Mamahi-mahi
    (32062, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Lavandin Remora
    (32063, new(29714, [], FishTug.Legendary, FishHookset.Precise, Weathers: [2, 3, 4, 9, 10])), // Spectral Butterfly
    (32064, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(32057, 3)])), // Cieldalaes Geode
    (32065, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Titanshell Crab
    (32066, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Mythril Boxfish
    (32067, new(27590, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Mistbeard's Cup
    (32068, new(27590, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Anomalocaris Saron
    (32069, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Flaming Eel
    (32070, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 4)), // Jetborne Manta
    (32071, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Devil's Sting
    (32072, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Day)), // Callichthyid
    (32073, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, OceanTime: FishOceanTime.Sunset)), // Meandering Mora
    (32074, new(27590, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(32070, 2), (32067, 1)], OceanTime: FishOceanTime.Night)), // Hafgufa
    (32075, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Thaliak Crab
    (32076, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Star of the Destroyer
    (32077, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // True Scad
    (32078, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 7])), // Blooded Wrasse
    (32079, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Bloodpolish Crab
    (32080, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2, Weathers: [1, 2, 7, 8])), // Blue Stitcher
    (32081, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Bloodfresh Tuna
    (32082, new(29714, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Sunken Mask
    (32083, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 7, 8])), // Spectral Eel
    (32084, new(29715, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(32082, 1)])), // Bareface
    (32085, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Day)), // Oracular Crab
    (32086, new(29715, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Dravanian Bream
    (32087, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Night)), // Skaldminni
    (32088, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Serrated Clam
    (32089, new(2587, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4)), // Beatific Vision
    (32090, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Day)), // Exterminator
    (32091, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Gory Tuna
    (32092, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Ticinepomis
    (32093, new(29716, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Quartz Hammerhead
    (32094, new(2587, [], FishTug.Legendary, FishHookset.Precise, Predators: [(32089, 3)], OceanTime: FishOceanTime.Day)), // Seafaring Toad
    (32095, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Crow Puffer
    (32096, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 3)), // Rothlyt Kelp
    (32097, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4])), // Living Lantern
    (32098, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4)), // Honeycomb Fish
    (32099, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 9, 10])), // Godsbed
    (32100, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2, Weathers: [1, 2, 3, 4, 9])), // Lansquenet
    (32101, new(29715, [], FishTug.Legendary, FishHookset.Powerful, MultiHook: 2)), // Thavnairian Shark
    (32102, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Nephrite Eel
    (32103, new(29716, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 3, 4, 9, 10])), // Spectresaur
    (32104, new(29714, [], FishTug.Legendary, FishHookset.Precise, Predators: [(32096, 3)])), // Ginkgo Fin
    (32105, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 4, OceanTime: FishOceanTime.Night | FishOceanTime.Day)), // Garum Jug
    (32106, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Smooth Jaguar
    (32107, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Rothlyt Mussel
    (32108, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Levi Elver
    (32109, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Night | FishOceanTime.Day)), // Pearl Bombfish
    (32110, new(29714, [32107], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Trollfish
    (32111, new(29716, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 4, OceanTime: FishOceanTime.Day)), // Panoptes
    (32112, new(29714, [], FishTug.Weak, FishHookset.Precise, MultiHook: 2)), // Crepe Sole
    (32113, new(29715, [], FishTug.Strong, FishHookset.Powerful, MultiHook: 2)), // Knifejaw
    (32114, new(29714, [32107], FishTug.Legendary, FishHookset.Powerful, Predators: [(32110, 1)], OceanTime: FishOceanTime.Sunset)), // Placodus
    (32882, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Zagas Khaal — isca desconhecida na fonte GB
    (32883, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Goldsmith Crab — isca desconhecida na fonte GB
    (32884, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Common Bitterling — isca desconhecida na fonte GB
    (32885, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Skyloach — isca desconhecida na fonte GB
    (32886, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Glacier Core — isca desconhecida na fonte GB
    (32887, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Kissing Fish — isca desconhecida na fonte GB
    (32888, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Cavalry Catfish — isca desconhecida na fonte GB
    (32889, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Manasail — isca desconhecida na fonte GB
    (32890, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Starflower — isca desconhecida na fonte GB
    (32891, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Cyan Crab — isca desconhecida na fonte GB
    (32892, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Fickle Krait — isca desconhecida na fonte GB
    (32893, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Proto-hropken — isca desconhecida na fonte GB
    (32894, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Ghost Faerie — isca desconhecida na fonte GB
    (32895, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Ashfish — isca desconhecida na fonte GB
    (32896, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Whitehorse — isca desconhecida na fonte GB
    (32897, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Ocean Cloud — isca desconhecida na fonte GB
    (32898, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Black Fanfish — isca desconhecida na fonte GB
    (32899, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Skybuilders' Sunfish — isca desconhecida na fonte GB
    (32900, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Sweatfish — isca desconhecida na fonte GB
    (32901, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Sculptor — isca desconhecida na fonte GB
    (32902, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Little Thalaos — isca desconhecida na fonte GB
    (32903, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Lightning Chaser — isca desconhecida na fonte GB
    (32904, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Marrella — isca desconhecida na fonte GB
    (32905, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Crimson Namitaro — isca desconhecida na fonte GB
    (32906, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Griffin — isca desconhecida na fonte GB
    (32907, new(0, [], FishTug.Unknown, FishHookset.Unknown)), // Grade 4 Artisanal Skybuilders' Meganeura — isca desconhecida na fonte GB
    // ──────────────────── 5.5 ────────────────────
    (33219, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Dravanian Scallop
    (33220, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Cloud Kelp
    (33221, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Scarlet Frog
    (33222, new(28634, [], FishTug.Weak, FishHookset.Precise)), // White Clam
    (33223, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Fragrant Sweetfish
    (33239, new(27589, [28925], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1440, Weathers: [4], PreviousWeathers: [1, 2])), // Listracanthus
    (33240, new(27588, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(33319, 1), (27452, 5)], TimeStart: 600, TimeEnd: 960)), // Aquamaton
    (33241, new(27584, [], FishTug.Legendary, FishHookset.Precise, Predators: [(27462, 10)], TimeStart: 0, TimeEnd: 120, Weathers: [14], PreviousWeathers: [11])), // Cinder Surprise
    (33242, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1410, TimeEnd: 1440, Weathers: [1], PreviousWeathers: [10])), // Ealad Skaan
    (33243, new(27587, [27490, 27491, 28071], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 720)), // Greater Serpent of Ronka
    (33244, new(27590, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(33325, 2)], TimeStart: 0, TimeEnd: 120, Weathers: [3], PreviousWeathers: [2])), // Lancetfish
    (33316, new(27585, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1320, TimeEnd: 1440, Weathers: [1], PreviousWeathers: [1])), // Aster Trivi
    (33317, new(27582, [], FishTug.Legendary, FishHookset.Precise, Weathers: [10], PreviousWeathers: [7])), // Python Discus
    (33318, new(27583, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 360, TimeEnd: 480)), // Steel Razor
    (33319, new(27590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 600, TimeEnd: 840, Weathers: [6], PreviousWeathers: [1, 2])), // Shadeshifter
    (33320, new(27586, [27464], FishTug.Legendary, FishHookset.Powerful, TimeStart: 360, TimeEnd: 600, Weathers: [14], PreviousWeathers: [1, 2, 14])), // Nabaath Saw
    (33321, new(27589, [], FishTug.Legendary, FishHookset.Precise)), // Dammroen Herring
    (33322, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 420, TimeEnd: 1020, Weathers: [1], PreviousWeathers: [10])), // Celestial
    (33323, new(27589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 120, TimeEnd: 360, Weathers: [4], PreviousWeathers: [3])), // Deephaunt
    (33324, new(27587, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 360, TimeEnd: 420)), // Golden Pipira
    (33325, new(27588, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 1440, Weathers: [2])), // Mora Tecta
    (33326, new(27588, [27506], FishTug.Legendary, FishHookset.Precise, TimeStart: 960, TimeEnd: 1200, Weathers: [3])), // Maru Crab
    ];
}
