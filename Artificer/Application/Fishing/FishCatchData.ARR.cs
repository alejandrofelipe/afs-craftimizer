// Dados de captura derivados do GatherBuddy (Apache License 2.0)
// https://github.com/Ottermandias/GatherBuddy — GatherBuddy.GameData/Data/Fish/Data2.0.cs..Data2.5.cs
// Extraído em 2026-10-12 (referência: patch 7.5). Manter via diff desses arquivos a cada patch.
// BaitItemId 0 = isca desconhecida na fonte GB (lacuna comunitária); sem .Bite na fonte => Tug/Hookset Unknown.
// Spearfishing fora do escopo (blocos .Spear não entram). Peixes de Ocean Fishing incluídos (chamadas .Ocean ignoradas);
// só os PONTOS de oceano são excluídos da detecção de ponto (FishingSpots).
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public static partial class FishCatchData
{
    private static (uint Id, FishCatchInfo Info)[] EntriesARR() => [
    // ──────────────────── 2.0 ────────────────────
    (4776, new(2585, [], FishTug.Weak, FishHookset.Precise)), // Malm Kelp
    (4869, new(2585, [], FishTug.Weak, FishHookset.Precise)), // Merlthor Goby
    (4870, new(2585, [], FishTug.Weak, FishHookset.Precise)), // Lominsan Anchovy
    (4871, new(2585, [], FishTug.Weak, FishHookset.Precise)), // Finger Shrimp
    (4872, new(2587, [], FishTug.Weak, FishHookset.Precise)), // Ocean Cloud
    (4873, new(2589, [], FishTug.Weak, FishHookset.Precise)), // Sea Cucumber
    (4874, new(2587, [], FishTug.Strong, FishHookset.Powerful)), // Harbor Herring
    (4875, new(2606, [], FishTug.Weak, FishHookset.Precise)), // Vongola Clam
    (4876, new(2587, [], FishTug.Strong, FishHookset.Powerful)), // Coral Butterfly
    (4877, new(2628, [], FishTug.Strong, FishHookset.Powerful)), // Moraby Flounder
    (4878, new(2628, [], FishTug.Weak, FishHookset.Precise)), // Pebble Crab
    (4879, new(2591, [], FishTug.Strong, FishHookset.Powerful)), // Tiger Cod
    (4880, new(2591, [], FishTug.Weak, FishHookset.Precise)), // Helmet Crab
    (4881, new(2591, [], FishTug.Weak, FishHookset.Precise)), // Rothlyt Oyster
    (4882, new(2628, [], FishTug.Strong, FishHookset.Powerful)), // Navigator's Dagger
    (4883, new(2616, [], FishTug.Strong, FishHookset.Powerful)), // Angeldata
    (4884, new(2591, [], FishTug.Weak, FishHookset.Precise)), // Razor Clam
    (4885, new(2585, [4869], FishTug.Strong, FishHookset.Powerful)), // Blue Octopus
    (4886, new(2606, [], FishTug.Strong, FishHookset.Powerful)), // Blowdata
    (4887, new(2619, [], FishTug.Strong, FishHookset.Powerful)), // Saber Sardine
    (4888, new(2587, [4874], FishTug.Strong, FishHookset.Powerful)), // Ogre Barracuda
    (4889, new(2619, [], FishTug.Strong, FishHookset.Powerful)), // Monkdata
    (4890, new(2613, [], FishTug.Weak, FishHookset.Precise)), // Sea Bo
    (4891, new(2619, [], FishTug.Strong, FishHookset.Powerful)), // Bianaq Bream
    (4892, new(2598, [], FishTug.Strong, FishHookset.Powerful)), // Black Sole
    (4893, new(2616, [], FishTug.Strong, FishHookset.Powerful)), // Hammerhead Shark
    (4894, new(2598, [], FishTug.Weak, FishHookset.Precise)), // Sea Pickle
    (4895, new(2596, [], FishTug.Strong, FishHookset.Powerful)), // Indigo Herring
    (4896, new(2596, [], FishTug.Strong, FishHookset.Powerful)), // Ash Tuna
    (4897, new(2606, [], FishTug.Weak, FishHookset.Precise)), // Leafy Seadragon
    (4898, new(2596, [], FishTug.Weak, FishHookset.Precise, TimeStart: 1080, TimeEnd: 360)), // Fullmoon Sardine
    (4899, new(2619, [], FishTug.Strong, FishHookset.Powerful)), // Haraldr Haddock
    (4900, new(2598, [], FishTug.Weak, FishHookset.Precise)), // Whitelip Oyster
    (4901, new(2619, [], FishTug.Strong, FishHookset.Powerful)), // Lavender Remora
    (4902, new(2619, [], FishTug.Strong, FishHookset.Powerful)), // Balloonfish
    (4903, new(2585, [4869], FishTug.Strong, FishHookset.Powerful)), // Silver Shark
    (4904, new(2585, [4869], FishTug.Strong, FishHookset.Powerful)), // Wahoo
    (4905, new(2601, [], FishTug.Strong, FishHookset.Powerful, Weathers: [7, 15])), // Raincaller
    (4906, new(2616, [4898], FishTug.Strong, FishHookset.Powerful)), // Nautilus
    (4907, new(2628, [], FishTug.Strong, FishHookset.Powerful)), // Pike Eel
    (4908, new(2628, [], FishTug.Strong, FishHookset.Powerful)), // Mummer Wrasse
    (4909, new(2628, [], FishTug.Strong, FishHookset.Powerful)), // Plaice
    (4910, new(2628, [], FishTug.Strong, FishHookset.Powerful)), // Sea Devil
    (4911, new(2606, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 1320)), // Rock Lobster
    (4912, new(2585, [4869, 4904], FishTug.Strong, FishHookset.Powerful)), // Goosefish
    (4913, new(2606, [], FishTug.Strong, FishHookset.Powerful, Weathers: [7, 8])), // Little Thalaos
    (4914, new(2606, [], FishTug.Strong, FishHookset.Powerful)), // Shall Shell
    (4915, new(2628, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 1080)), // Mahi-mahi
    (4916, new(2606, [], FishTug.Legendary, FishHookset.Powerful)), // Halibut
    (4917, new(2587, [4874, 4888], FishTug.Legendary, FishHookset.Powerful)), // Mazlaya Marlin
    (4918, new(2616, [4898], FishTug.Strong, FishHookset.Powerful)), // Coelacanth
    (4919, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful)), // Giant Squid
    (4920, new(2587, [4874, 4888], FishTug.Legendary, FishHookset.Powerful)), // Gigant Octopus
    (4921, new(2587, [4872], FishTug.Strong, FishHookset.Powerful)), // Sunfish
    (4922, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful)), // Dinichthys
    (4923, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful)), // Megalodon
    (4924, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 900, Weathers: [1, 2])), // Titanic Sawdata
    (4925, new(2586, [], FishTug.Weak, FishHookset.Precise)), // Craydata
    (4926, new(2586, [], FishTug.Weak, FishHookset.Precise)), // Chub
    (4927, new(2586, [], FishTug.Weak, FishHookset.Precise)), // Striped Goby
    (4928, new(2586, [], FishTug.Weak, FishHookset.Precise)), // Dwarf Catdata
    (4929, new(2586, [], FishTug.Weak, FishHookset.Precise)), // Bone Craydata
    (4930, new(2588, [], FishTug.Weak, FishHookset.Precise)), // Princess Trout
    (4931, new(2588, [], FishTug.Weak, FishHookset.Precise)), // Dusk Goby
    (4932, new(2588, [], FishTug.Weak, FishHookset.Precise)), // Pipira
    (4933, new(2588, [], FishTug.Weak, FishHookset.Precise)), // Crimson Craydata
    (4934, new(2588, [], FishTug.Weak, FishHookset.Precise)), // Gudgeon
    (4935, new(2623, [], FishTug.Weak, FishHookset.Precise)), // Brass Loach
    (4936, new(2590, [], FishTug.Strong, FishHookset.Powerful)), // Maiden Carp
    (4937, new(2599, [], FishTug.Weak, FishHookset.Precise)), // Abalathian Smelt
    (4938, new(2597, [], FishTug.Weak, FishHookset.Precise)), // Blinddata
    (4939, new(2592, [], FishTug.Weak, FishHookset.Precise)), // Mudskipper
    (4940, new(2618, [], FishTug.Strong, FishHookset.Powerful)), // Rainbow Trout
    (4941, new(2590, [], FishTug.Weak, FishHookset.Precise)), // River Crab
    (4942, new(2592, [], FishTug.Weak, FishHookset.Precise)), // Ala Mhigan Fighting Fish
    (4943, new(2592, [], FishTug.Strong, FishHookset.Powerful)), // Faerie Bass
    (4944, new(2592, [], FishTug.Weak, FishHookset.Precise)), // Acorn Snail
    (4945, new(2592, [], FishTug.Weak, FishHookset.Precise, TimeStart: 900, TimeEnd: 600)), // Dark Sleeper
    (4946, new(2611, [], FishTug.Strong, FishHookset.Powerful)), // La Noscean Perch
    (4947, new(2614, [], FishTug.Weak, FishHookset.Precise)), // Moat Carp
    (4948, new(2594, [], FishTug.Weak, FishHookset.Precise)), // Copperdata
    (4949, new(2611, [], FishTug.Strong, FishHookset.Powerful)), // Bluebell Salmon
    (4950, new(2599, [], FishTug.Weak, FishHookset.Precise)), // Mudcrab
    (4951, new(2594, [], FishTug.Strong, FishHookset.Powerful)), // Tri-colored Carp
    (4952, new(2594, [4948], FishTug.Weak, FishHookset.Precise)), // Eunuch Craydata
    (4953, new(2594, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 600)), // Jade Eel
    (4954, new(2594, [], FishTug.Weak, FishHookset.Precise)), // Pond Mussel
    (4955, new(2614, [], FishTug.Strong, FishHookset.Powerful)), // Warmwater Trout
    (4956, new(2610, [], FishTug.Strong, FishHookset.Powerful)), // Glass Perch
    (4957, new(2626, [], FishTug.Strong, FishHookset.Powerful)), // Four-eyed Fish
    (4958, new(2594, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 600)), // Black Eel
    (4959, new(2614, [], FishTug.Strong, FishHookset.Powerful)), // Dark Bass
    (4960, new(2595, [], FishTug.Weak, FishHookset.Precise)), // Aegis Shrimp
    (4961, new(2611, [], FishTug.Weak, FishHookset.Precise)), // Five-ilm Pleco
    (4962, new(2595, [], FishTug.Weak, FishHookset.Precise)), // Climbing Perch
    (4963, new(2586, [4927], FishTug.Strong, FishHookset.Powerful)), // Shadow Catdata
    (4964, new(2592, [4942], FishTug.Strong, FishHookset.Powerful)), // Black Ghost
    (4965, new(2594, [4948], FishTug.Weak, FishHookset.Precise)), // Lamprey
    (4966, new(2610, [], FishTug.Weak, FishHookset.Precise)), // Plaguedata
    (4967, new(2595, [], FishTug.Strong, FishHookset.Powerful)), // Yugr'am Salmon
    (4968, new(2597, [], FishTug.Strong, FishHookset.Powerful)), // Spotted Pleco
    (4969, new(2615, [], FishTug.Strong, FishHookset.Powerful)), // Ropedata
    (4970, new(2610, [], FishTug.Weak, FishHookset.Precise)), // Grip Killidata
    (4971, new(2597, [], FishTug.Weak, FishHookset.Precise)), // Bone Cleaner
    (4972, new(2597, [], FishTug.Weak, FishHookset.Precise)), // Root Skipper
    (4973, new(2627, [], FishTug.Strong, FishHookset.Powerful)), // Bonytongue
    (4974, new(2599, [], FishTug.Weak, FishHookset.Precise)), // Mitten Crab
    (4975, new(2592, [4942], FishTug.Weak, FishHookset.Precise)), // Monke Onke
    (4976, new(2623, [], FishTug.Strong, FishHookset.Powerful)), // Seema
    (4977, new(27591, [], FishTug.Weak, FishHookset.Precise)), // Sanddata
    (4978, new(2599, [], FishTug.Weak, FishHookset.Precise)), // Silverdata
    (4979, new(2599, [], FishTug.Weak, FishHookset.Precise)), // Clown Loach
    (4980, new(2599, [], FishTug.Strong, FishHookset.Powerful)), // Armored Pleco
    (4981, new(2599, [], FishTug.Strong, FishHookset.Powerful)), // Giant Bass
    (4982, new(2627, [], FishTug.Strong, FishHookset.Powerful)), // Velodyna Carp
    (4983, new(2599, [], FishTug.Weak, FishHookset.Precise)), // Spotted Puffer
    (4984, new(2599, [], FishTug.Weak, FishHookset.Precise)), // Golden Loach
    (4985, new(2599, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 600)), // Trader Eel
    (4986, new(2620, [], FishTug.Strong, FishHookset.Powerful)), // Crimson Trout
    (4987, new(2599, [], FishTug.Strong, FishHookset.Powerful)), // Discus
    (4988, new(2626, [], FishTug.Strong, FishHookset.Powerful)), // Bronze Lake Trout
    (4989, new(2601, [], FishTug.Weak, FishHookset.Precise)), // Ignus Snail
    (4990, new(2601, [], FishTug.Strong, FishHookset.Powerful)), // Loyal Pleco
    (4991, new(2620, [], FishTug.Strong, FishHookset.Powerful, Weathers: [7, 8])), // Thunderbolt Sculpin
    (4992, new(2594, [4948], FishTug.Strong, FishHookset.Powerful)), // Fall Jumper
    (4993, new(2603, [], FishTug.Strong, FishHookset.Powerful)), // Knifedata
    (4994, new(2601, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 600)), // Oakroot
    (4995, new(2626, [], FishTug.Weak, FishHookset.Precise)), // Common Sculpin
    (4996, new(2624, [], FishTug.Strong, FishHookset.Powerful)), // Southern Pike
    (4997, new(2624, [], FishTug.Strong, FishHookset.Powerful)), // Northern Pike
    (4998, new(2626, [], FishTug.Weak, FishHookset.Precise)), // Kobold Puffer
    (4999, new(2618, [], FishTug.Weak, FishHookset.Precise, Weathers: [1, 2, 3, 4])), // Archerdata
    (5000, new(2599, [4978], FishTug.Strong, FishHookset.Powerful)), // Goblin Perch
    (5001, new(2618, [], FishTug.Strong, FishHookset.Powerful)), // Agelyss Carp
    (5002, new(2599, [4978], FishTug.Strong, FishHookset.Powerful)), // Assassin Betta
    (5003, new(2601, [], FishTug.Weak, FishHookset.Precise)), // Sludgeskipper
    (5004, new(2599, [4978], FishTug.Strong, FishHookset.Powerful)), // Boltdata
    (5005, new(2599, [4978], FishTug.Strong, FishHookset.Powerful)), // Garpike
    (5006, new(2624, [], FishTug.Strong, FishHookset.Powerful)), // Ilsabardian Bass
    (5007, new(2603, [], FishTug.Strong, FishHookset.Powerful, Weathers: [14, 2, 1])), // Paglth'an Discus
    (5008, new(2603, [], FishTug.Strong, FishHookset.Powerful)), // Boxing Pleco
    (5009, new(2586, [4927], FishTug.Strong, FishHookset.Powerful)), // Kissing Trout
    (5010, new(2599, [4937], FishTug.Strong, FishHookset.Powerful)), // Angry Pike
    (5011, new(2599, [4978], FishTug.Weak, FishHookset.Precise)), // Golddata
    (5012, new(2599, [4978], FishTug.Strong, FishHookset.Powerful)), // Vampire Lampern
    (5013, new(2607, [], FishTug.Strong, FishHookset.Powerful)), // Wandering Sculpin
    (5014, new(2586, [4927], FishTug.Strong, FishHookset.Powerful)), // Cave Cherax
    (5015, new(2626, [4995], FishTug.Legendary, FishHookset.Powerful)), // Coeurldata
    (5016, new(2626, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 240, TimeEnd: 540)), // Giant Donko
    (5017, new(2607, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 600, TimeEnd: 900, Weathers: [1, 2])), // Sundisc
    (5018, new(2626, [4995], FishTug.Legendary, FishHookset.Powerful)), // Alligator Gardata
    (5019, new(2599, [4978, 5011], FishTug.Strong, FishHookset.Powerful)), // Wootz Knifedata
    (5020, new(2599, [4978], FishTug.Strong, FishHookset.Powerful)), // Giant Catdata
    (5021, new(2625, [], FishTug.Strong, FishHookset.Powerful, Weathers: [17])), // Cadaver Carp
    (5022, new(2620, [4995], FishTug.Strong, FishHookset.Powerful, Weathers: [4, 3])), // Mushroom Crab
    (5023, new(2607, [], FishTug.Strong, FishHookset.Powerful, Weathers: [9, 10])), // Judgment Staff
    (5024, new(2599, [4978, 5011], FishTug.Strong, FishHookset.Powerful)), // Poxpike
    (5025, new(2586, [4927], FishTug.Strong, FishHookset.Powerful)), // Emperor fish
    (5026, new(2599, [4978, 5011], FishTug.Strong, FishHookset.Powerful)), // Bowfin
    (5027, new(2607, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 540)), // Heliobatis
    (5028, new(2627, [], FishTug.Strong, FishHookset.Powerful)), // Takitaro
    (5029, new(2627, [], FishTug.Strong, FishHookset.Powerful)), // Pirarucu
    (5030, new(2599, [4978, 5011], FishTug.Legendary, FishHookset.Powerful)), // Morinabaligi
    (5031, new(2599, [4978, 5011], FishTug.Strong, FishHookset.Powerful)), // Jungle Catdata
    (5032, new(2604, [], FishTug.Strong, FishHookset.Powerful)), // Sand Bream
    (5033, new(2604, [], FishTug.Strong, FishHookset.Powerful)), // Desert Catdata
    (5034, new(27591, [], FishTug.Strong, FishHookset.Powerful)), // Dustdata
    (5035, new(2600, [], FishTug.Strong, FishHookset.Powerful)), // Storm Rider
    (5036, new(2602, [], FishTug.Strong, FishHookset.Powerful)), // Antlion Slug
    (5037, new(2600, [5035], FishTug.Strong, FishHookset.Powerful)), // Dune Manta
    (5038, new(2609, [], FishTug.Weak, FishHookset.Precise)), // Cloud Jellydata
    (5039, new(2609, [], FishTug.Weak, FishHookset.Precise)), // Skydata
    (5040, new(2605, [], FishTug.Strong, FishHookset.Powerful)), // Cloud Cutter
    (5041, new(2605, [5040], FishTug.Strong, FishHookset.Powerful)), // Blind Manta
    (5042, new(2609, [], FishTug.Weak, FishHookset.Precise)), // Rift Sailor
    (5043, new(27591, [4977], FishTug.Strong, FishHookset.Powerful)), // Sagolii Monkdata
    (5044, new(2605, [5040], FishTug.Weak, FishHookset.Precise)), // Saucerdata
    (5045, new(2600, [5035], FishTug.Legendary, FishHookset.Powerful)), // Caravan Eel
    (5046, new(2605, [5040, 5044], FishTug.Legendary, FishHookset.Powerful)), // Rhamphorhynchus
    (5460, new(2587, [], FishTug.Weak, FishHookset.Precise)), // White Coral
    (5461, new(2613, [], FishTug.Weak, FishHookset.Precise)), // Blue Coral
    (5462, new(2598, [], FishTug.Weak, FishHookset.Precise)), // Red Coral
    (5466, new(2621, [], FishTug.Weak, FishHookset.Precise)), // Blacklip Oyster
    (5544, new(2610, [], FishTug.Weak, FishHookset.Precise)), // Lamp Marimo
    // ──────────────────── 2.1 ────────────────────
    (6185, new(2628, [], FishTug.Legendary, FishHookset.Powerful)), // Tiny Tortoise
    (6191, new(2624, [], FishTug.Legendary, FishHookset.Powerful)), // Gigantpole
    // ──────────────────── 2.2 ────────────────────
    (7678, new(2591, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 540, TimeEnd: 840)), // Zalera
    (7679, new(2586, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 540, TimeEnd: 840)), // Beguiler Chub
    (7680, new(2589, [], FishTug.Legendary, FishHookset.Powerful)), // Oschon's Print
    (7681, new(2586, [], FishTug.Legendary, FishHookset.Precise)), // Caterwauler
    (7682, new(2594, [], FishTug.Legendary, FishHookset.Precise, Weathers: [4, 3, 5])), // Crystal Perch
    (7683, new(2592, [4942], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 120)), // Moldva
    (7684, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 120)), // Junkmonger
    (7685, new(2587, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 540, TimeEnd: 840)), // Goldenfin
    (7686, new(2611, [4874], FishTug.Legendary, FishHookset.Powerful, Weathers: [1, 2])), // Gigantshark
    (7687, new(2606, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1140, TimeEnd: 180)), // Armorer
    (7688, new(2588, [], FishTug.Legendary, FishHookset.Precise)), // Great Gudgeon
    (7689, new(2614, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4, 3, 11])), // Dark Knight
    (7690, new(2628, [], FishTug.Legendary, FishHookset.Powerful)), // Silver Sovereign
    (7691, new(2589, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1320)), // Sabertooth Cod
    (7692, new(2588, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1020, TimeEnd: 180)), // Dream Goby
    (7693, new(2628, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 840, Weathers: [1, 2])), // Navigator's Brand
    (7694, new(2586, [4927], FishTug.Legendary, FishHookset.Precise, TimeStart: 1260, TimeEnd: 180)), // Dark Ambusher
    (7695, new(2623, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 1260)), // Judgeray
    (7696, new(2588, [], FishTug.Legendary, FishHookset.Powerful)), // Bloody Brewer
    (7697, new(2626, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4, 3, 5])), // Faerie Queen
    (7698, new(2588, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1140, TimeEnd: 1440)), // Slime King
    (7699, new(2611, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 840)), // Blue Widow
    (7700, new(2594, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1260, TimeEnd: 180, Weathers: [7])), // Ghost Carp
    (7701, new(2614, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 540, TimeEnd: 840, Weathers: [4, 3])), // Carp Diem
    (7702, new(2592, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 420, Weathers: [7, 8])), // Mud Pilgrim
    (7703, new(2590, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1020, TimeEnd: 1260)), // Old Softie
    (7704, new(2597, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 180, Weathers: [7, 8])), // Marrow Sucker
    (7705, new(2586, [4927], FishTug.Legendary, FishHookset.Precise)), // Chirurgeon
    (7706, new(2594, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1260, TimeEnd: 180)), // Mud Golem
    (7707, new(2587, [4874], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 1020)), // Octomammoth
    (7708, new(2590, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 900, TimeEnd: 1260)), // Matron Carp
    (7709, new(2617, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 300, TimeEnd: 480)), // High Perch
    (7710, new(2596, [], FishTug.Legendary, FishHookset.Precise, Weathers: [7])), // Syldra
    (7711, new(2619, [], FishTug.Legendary, FishHookset.Powerful)), // Rivet Oyster
    (7712, new(2589, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1260, TimeEnd: 180)), // Jacques the Snipper
    (7713, new(2601, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 120, Weathers: [7, 15])), // Stormdancer
    (7714, new(2594, [], FishTug.Legendary, FishHookset.Precise, Weathers: [1, 2])), // Glimmerscale
    // ──────────────────── 2.3 ────────────────────
    (7902, new(2597, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1020, TimeEnd: 1110)), // Cupfish
    (7903, new(2591, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 180, TimeEnd: 300, Weathers: [3, 4, 5])), // Meteor Survivor
    (7904, new(2614, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 360)), // Joan of Trout
    (7905, new(2620, [4995], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 1170, Weathers: [4, 3])), // Toramafish
    (7906, new(2606, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1050, TimeEnd: 1080)), // Fingers
    (7907, new(2594, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1260, TimeEnd: 1380)), // The Assassin
    (7908, new(2594, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 1140)), // Vip Viper
    (7909, new(2613, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1380)), // The Greatest Bream in the World
    (7910, new(2606, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1320)), // Dirty Herry
    (7911, new(2592, [4948], FishTug.Legendary, FishHookset.Powerful, Weathers: [4])), // Old Hollow Eyes
    (7912, new(2594, [4948], FishTug.Legendary, FishHookset.Powerful, Weathers: [7])), // Sylphsbane
    (7913, new(2595, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 480, Weathers: [4, 3])), // Floating Boulder
    (7914, new(2597, [], FishTug.Legendary, FishHookset.Powerful)), // The Grinner
    (7915, new(2596, [4898], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1140, TimeEnd: 1260, Weathers: [1, 2])), // Shark Tuna
    (7916, new(2594, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1140, TimeEnd: 1320)), // Worm of Nym
    (7917, new(2596, [4898], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 360, Weathers: [1, 2])), // Twitchbeard
    (7918, new(2599, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1050, TimeEnd: 1200, Weathers: [1])), // The Warden's Wand
    (7919, new(2607, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1260, TimeEnd: 1440, Weathers: [4, 3])), // Spearnose
    (7920, new(2597, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1080, TimeEnd: 1380)), // Levinlight
    (7921, new(2617, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1290, TimeEnd: 180, Weathers: [1, 2])), // The Sinker
    (7922, new(2599, [4978], FishTug.Legendary, FishHookset.Powerful, Weathers: [9, 10])), // The Gobfather
    (7923, new(2592, [4942], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1380, TimeEnd: 240, Weathers: [4])), // Sweetnewt
    (7924, new(2598, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 900, Weathers: [1])), // Bombardfish
    (7925, new(2599, [], FishTug.Weak, FishHookset.Precise, TimeStart: 1020, TimeEnd: 1200)), // The Salter
    (7926, new(2619, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [6])), // The Lone Ripper
    (7927, new(2626, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1125)), // King of the Spring
    (7928, new(2603, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 1080, Weathers: [14])), // Discobolus
    (7929, new(2620, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4])), // Iron Noose
    (7930, new(2600, [5035], FishTug.Legendary, FishHookset.Powerful, Weathers: [14])), // Olgoi-Khorkhoi
    (7931, new(2600, [5035], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 960, Weathers: [14])), // Magic Carpet
    (7932, new(2623, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [16])), // Daniffen's Mark
    (7933, new(2603, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1320, TimeEnd: 240)), // Charon's Lantern
    (7934, new(2599, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 1260)), // The Green Jester
    (7935, new(2599, [4978], FishTug.Legendary, FishHookset.Powerful, Weathers: [9])), // Bloodbath
    (7936, new(2607, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [10])), // Son of Levin
    (7937, new(2601, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1170, TimeEnd: 165, Weathers: [7])), // Thundergut
    (7938, new(2618, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [1, 2])), // The Drowned Sniper
    (7939, new(2599, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4])), // The Terpsichorean
    (7940, new(2592, [4948], FishTug.Legendary, FishHookset.Precise, TimeStart: 540, TimeEnd: 960, Weathers: [1, 2])), // Mirrorscale
    (7941, new(2587, [4872], FishTug.Legendary, FishHookset.Powerful, TimeStart: 540, TimeEnd: 900, Weathers: [4, 3, 5])), // Helmsman's Hand
    (7942, new(2601, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4])), // The Thousand-year Itch
    (7943, new(2626, [4995], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 240, Weathers: [4])), // Hannibal
    (7944, new(2623, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 300, TimeEnd: 420, Weathers: [1, 2])), // Dawn Maiden
    (7945, new(2597, [4937], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 240, Weathers: [1, 2])), // Starbright
    (7946, new(2599, [4937], FishTug.Legendary, FishHookset.Precise)), // The Matriarch
    (7947, new(2624, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 270, TimeEnd: 600, Weathers: [4])), // Shadowstreak
    (7948, new(2616, [4898], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1410, TimeEnd: 65)), // The Captain's Chalice
    (7949, new(2605, [5040], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 900, Weathers: [1, 2])), // Anomalocaris
    (7950, new(2585, [4869, 4904, 4919], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 180, Weathers: [4, 3, 5])), // Frilled Shark
    (7951, new(2603, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 180, TimeEnd: 780, Weathers: [17])), // Aetherlouse
    // ──────────────────── 2.4 ────────────────────
    (8752, new(2599, [4978], FishTug.Legendary, FishHookset.Powerful, Predators: [(5031, 3)])), // Imperial Goldfish
    (8753, new(2587, [4874, 4888], FishTug.Legendary, FishHookset.Powerful, Weathers: [1], PreviousWeathers: [7, 8])), // The Old Man in the Sea
    (8754, new(2606, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(4913, 3)], Weathers: [7, 8])), // Nepto Dragon
    (8755, new(2596, [4898], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1320, TimeEnd: 180, Weathers: [4, 3, 5])), // Coelacanthus
    (8756, new(2596, [4898], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 240, Weathers: [4, 3, 5], PreviousWeathers: [1, 2])), // Endoceras
    (8757, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1140, TimeEnd: 120, Weathers: [1, 2])), // Seahag
    (8758, new(2603, [], FishTug.Legendary, FishHookset.Precise, Weathers: [1, 2], PreviousWeathers: [17])), // Ignus Horn
    (8759, new(2603, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [17], PreviousWeathers: [1, 2])), // Void Bass
    (8760, new(2625, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(5008, 5)])), // Cornelia
    (8761, new(2592, [4942, 5002], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 540, Weathers: [17])), // Ninja Betta
    (8762, new(2599, [4978, 5011], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 1080, Weathers: [17])), // Canavan
    (8763, new(2599, [4978, 5002], FishTug.Legendary, FishHookset.Powerful, Predators: [(8762, 1)])), // Kuno the Killer
    (8764, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful, Predators: [(4904, 6)])), // Pirate's Bane
    (8765, new(2599, [4978, 5002], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1080, TimeEnd: 300, Weathers: [4])), // Ndendecki
    (8766, new(2599, [4978], FishTug.Legendary, FishHookset.Powerful, Weathers: [4, 3, 1, 2], PreviousWeathers: [7])), // Bat-o'-Nine-Tails
    (8767, new(2599, [4978], FishTug.Legendary, FishHookset.Powerful, TimeStart: 60, TimeEnd: 200, Weathers: [4], PreviousWeathers: [1, 2])), // Wootz Knifefish Zenith
    (8768, new(2600, [5035], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 1200, Weathers: [14], PreviousWeathers: [4, 3])), // Helicoprion
    (8769, new(2599, [4937], FishTug.Legendary, FishHookset.Powerful, Predators: [(5544, 5)], TimeStart: 1140, TimeEnd: 240, Weathers: [16, 15])), // Darkstar
    (8770, new(2607, [], FishTug.Legendary, FishHookset.Precise, Weathers: [1, 2], PreviousWeathers: [16, 15])), // Blue Corpse
    (8771, new(2605, [5040], FishTug.Legendary, FishHookset.Powerful, Weathers: [16], PreviousWeathers: [1, 2])), // Mahar
    (8772, new(2605, [5040, 8771], FishTug.Legendary, FishHookset.Powerful)), // Shonisaurus
    (8773, new(2620, [4995], FishTug.Legendary, FishHookset.Powerful, Weathers: [4, 3], PreviousWeathers: [7, 9])), // Magicked Mushroom
    (8774, new(2603, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [9, 10])), // Giant Takitaro
    (8775, new(2624, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(8774, 1)])), // Namitaro
    (8776, new(2599, [4978], FishTug.Legendary, FishHookset.Powerful, TimeStart: 270, TimeEnd: 690, Weathers: [4], PreviousWeathers: [1, 2])), // Blood Red Bonytongue
    // ──────────────────── 2.5 ────────────────────
    (10123, new(2619, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1380, TimeEnd: 120)), // Gigant Clam
    ];
}
