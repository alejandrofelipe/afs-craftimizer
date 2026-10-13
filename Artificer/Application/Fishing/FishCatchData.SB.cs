// Dados de captura derivados do GatherBuddy (Apache License 2.0)
// https://github.com/Ottermandias/GatherBuddy — GatherBuddy.GameData/Data/Fish/Data4.0.cs..Data4.5.cs
// Extraído em 2026-10-12 (referência: patch 7.5). Manter via diff desses arquivos a cada patch.
// BaitItemId 0 = isca desconhecida na fonte GB (lacuna comunitária); sem .Bite na fonte => Tug/Hookset Unknown.
// Spearfishing fora do escopo (blocos .Spear não entram). Peixes de Ocean Fishing incluídos (chamadas .Ocean ignoradas);
// só os PONTOS de oceano são excluídos da detecção de ponto (FishingSpots).
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public static partial class FishCatchData
{
    private static (uint Id, FishCatchInfo Info)[] EntriesSB() => [
    // ──────────────────── 4.0 ────────────────────
    (20018, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful, Weathers: [9])), // Liopleurodon
    (20019, new(20675, [], FishTug.Weak, FishHookset.Precise)), // Ala Mhigan Ribbon
    (20020, new(20675, [], FishTug.Legendary, FishHookset.Powerful)), // Yanxian Barramundi
    (20021, new(20675, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1440)), // Seraphim
    (20022, new(20676, [], FishTug.Strong, FishHookset.Powerful)), // Blackfin Snake Eel
    (20023, new(20614, [20127], FishTug.Weak, FishHookset.Precise)), // Tail Mountains Minnow
    (20024, new(20675, [], FishTug.Weak, FishHookset.Precise)), // Sweatfish
    (20025, new(20616, [], FishTug.Strong, FishHookset.Powerful)), // Rock Saltfish
    (20026, new(20614, [], FishTug.Strong, FishHookset.Powerful)), // Comet Minnow
    (20027, new(20615, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 240)), // Doman Grass Carp
    (20028, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Samurai Fish
    (20029, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Golden Cichlid
    (20030, new(20675, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240, Weathers: [7])), // Hak Bitterling
    (20031, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Yat Goby
    (20032, new(20676, [], FishTug.Strong, FishHookset.Powerful)), // Ruby Meagre
    (20033, new(20614, [], FishTug.Strong, FishHookset.Powerful)), // Greenstream Loach
    (20034, new(20676, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 600, TimeEnd: 1080, Weathers: [1])), // Tawny Wench Shark
    (20035, new(20616, [], FishTug.Weak, FishHookset.Precise)), // Whitehorse
    (20036, new(20615, [], FishTug.Weak, FishHookset.Precise, Weathers: [1])), // Killifish
    (20037, new(20618, [], FishTug.Strong, FishHookset.Powerful)), // Coeurl Snake Eel
    (20038, new(20676, [], FishTug.Strong, FishHookset.Powerful)), // Zekki Grouper
    (20039, new(20616, [], FishTug.Legendary, FishHookset.Powerful)), // Saltshield Snapper
    (20040, new(20616, [20025], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 1080, Weathers: [10])), // Sculptor
    (20041, new(20616, [20025], FishTug.Legendary, FishHookset.Powerful)), // Pearl-eye
    (20042, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Abalathian Bitterling
    (20043, new(20675, [], FishTug.Weak, FishHookset.Precise, Weathers: [1])), // Steelshark
    (20044, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Tao Bitterling
    (20045, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Idle Goby
    (20046, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // River Barramundi
    (20047, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Mirage Chub
    (20048, new(20676, [], FishTug.Strong, FishHookset.Powerful)), // Harutsuge
    (20049, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Steelhead Trout
    (20050, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Heather Charr
    (20051, new(20675, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [7])), // Silken Koi
    (20052, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Yellow Prismfish
    (20053, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Blue Prismfish
    (20054, new(20617, [20112], FishTug.Strong, FishHookset.Powerful)), // Hanatatsu
    (20055, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Broken Crab
    (20056, new(20615, [], FishTug.Strong, FishHookset.Powerful)), // Gyr Abanian Trout
    (20057, new(20615, [20056], FishTug.Weak, FishHookset.Precise)), // Bloodsipper
    (20058, new(20614, [20064], FishTug.Strong, FishHookset.Powerful, Weathers: [3, 4])), // Miounnefish
    (20059, new(20615, [20056], FishTug.Weak, FishHookset.Precise)), // Monk Betta
    (20060, new(20614, [], FishTug.Strong, FishHookset.Powerful)), // Electric Catfish
    (20061, new(20615, [20056], FishTug.Strong, FishHookset.Powerful)), // Pagan Pirarucu
    (20062, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Temple Carp
    (20063, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Gilfish
    (20064, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Balloon Frog
    (20065, new(20619, [], FishTug.Weak, FishHookset.Precise)), // Lantern Marimo
    (20066, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Death Loach
    (20067, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Grymm Crab
    (20068, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Enid Shrimp
    (20069, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Invisible Crayfish
    (20070, new(20614, [], FishTug.Strong, FishHookset.Powerful)), // Rapids Jumper
    (20071, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Abalathian Salamander
    (20072, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Adamantite Bichir
    (20073, new(20675, [], FishTug.Strong, FishHookset.Powerful, Weathers: [3, 5, 4, 11])), // Meditator
    (20074, new(20675, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [5])), // Deemster
    (20075, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Stonytongue
    (20076, new(20615, [], FishTug.Strong, FishHookset.Powerful, Weathers: [4, 5, 3, 11])), // Bull's Bite
    (20077, new(20615, [], FishTug.Strong, FishHookset.Powerful)), // Peeping Pisces
    (20078, new(20615, [20056], FishTug.Strong, FishHookset.Powerful)), // Scimitarfish
    (20079, new(20615, [20056], FishTug.Strong, FishHookset.Powerful)), // Gigant Bass
    (20080, new(20615, [], FishTug.Strong, FishHookset.Powerful)), // Nhaama's Boon
    (20081, new(20619, [], FishTug.Weak, FishHookset.Precise)), // Cave Killifish
    (20082, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Bone Melter
    (20083, new(20619, [], FishTug.Weak, FishHookset.Precise)), // Fallen Leaf
    (20084, new(28634, [], FishTug.Weak, FishHookset.Precise, Weathers: [3, 4])), // Falling Star
    (20085, new(20613, [], FishTug.Weak, FishHookset.Precise, TimeStart: 960, TimeEnd: 1095)), // Capsized Squeaker
    (20086, new(20619, [], FishTug.Strong, FishHookset.Powerful, Weathers: [3, 4])), // Nirvana Crab
    (20087, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Velodyna Grass Carp
    (20088, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Black Velodyna Carp
    (20089, new(20613, [], FishTug.Strong, FishHookset.Powerful)), // Rhalgr's Bolt
    (20090, new(20613, [], FishTug.Strong, FishHookset.Powerful)), // Highland Perch
    (20091, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Gravel Gudgeon
    (20092, new(20617, [], FishTug.Weak, FishHookset.Precise)), // Grinning Anchovy
    (20093, new(20618, [], FishTug.Strong, FishHookset.Powerful)), // Glass Herring
    (20094, new(20617, [], FishTug.Weak, FishHookset.Precise)), // Hellyfish
    (20095, new(20618, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Ruby Coral
    (20096, new(20618, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Sapphire Coral
    (20097, new(20618, [], FishTug.Weak, FishHookset.Precise, Snagging: true)), // Bone Coral
    (20098, new(20676, [], FishTug.Strong, FishHookset.Powerful)), // Butterfly Fish
    (20099, new(20618, [], FishTug.Strong, FishHookset.Powerful)), // Dafu
    (20100, new(20676, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960, Weathers: [3, 5])), // Swordfish
    (20101, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Leaf Tatsunoko
    (20102, new(20618, [], FishTug.Strong, FishHookset.Powerful)), // Glass Flounder
    (20103, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful)), // Zekki Gator
    (20104, new(20618, [], FishTug.Legendary, FishHookset.Powerful)), // Daio Squid
    (20105, new(20618, [], FishTug.Legendary, FishHookset.Powerful)), // Koromo Octopus
    (20106, new(20618, [], FishTug.Strong, FishHookset.Powerful)), // Gliding Fish
    (20107, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Globefish
    (20108, new(20617, [], FishTug.Strong, FishHookset.Powerful, Snagging: true)), // Fan Clam
    (20109, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful)), // Blockhead
    (20110, new(20617, [20112], FishTug.Strong, FishHookset.Powerful)), // Glass Tuna
    (20111, new(20675, [], FishTug.Weak, FishHookset.Precise)), // Doman Crayfish
    (20112, new(20617, [], FishTug.Weak, FishHookset.Precise)), // Ruby Shrimp
    (20113, new(20617, [20112], FishTug.Strong, FishHookset.Powerful)), // Striped Fugu
    (20114, new(20619, [], FishTug.Strong, FishHookset.Powerful, Weathers: [7, 8])), // Raitonfish
    (20115, new(20615, [], FishTug.Strong, FishHookset.Powerful)), // Blank Oscar
    (20116, new(20615, [], FishTug.Strong, FishHookset.Powerful)), // Dragonfish
    (20117, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Lordly Salmon
    (20118, new(20675, [], FishTug.Strong, FishHookset.Powerful)), // Yanxian Koi
    (20119, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Kotsu Zetsu
    (20120, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Longhair Catfish
    (20121, new(20615, [], FishTug.Strong, FishHookset.Powerful)), // Plum Gazer
    (20122, new(20615, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 600, TimeEnd: 1080)), // Pandamoth
    (20123, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Doman Trout
    (20124, new(29717, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1020, TimeEnd: 600)), // Doman Eel
    (20125, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Brassfish
    (20126, new(20614, [20127], FishTug.Strong, FishHookset.Powerful)), // Othardian Trout
    (20127, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Zagas Khaal
    (20128, new(20615, [], FishTug.Weak, FishHookset.Precise)), // Steppe Skipper
    (20129, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Dry Steppe Skipper
    (20130, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Sun Bass
    (20131, new(29717, [], FishTug.Weak, FishHookset.Precise)), // Skytear
    (20132, new(20614, [20127], FishTug.Weak, FishHookset.Precise)), // Dawn Crayfish
    (20133, new(20613, [], FishTug.Weak, FishHookset.Precise)), // Dusk Crayfish
    (20134, new(29717, [], FishTug.Strong, FishHookset.Powerful)), // Bowfish
    (20135, new(20619, [], FishTug.Weak, FishHookset.Precise)), // Jade Sculpin
    (20136, new(20675, [], FishTug.Strong, FishHookset.Powerful)), // Padjali Loach
    (20137, new(20614, [], FishTug.Strong, FishHookset.Powerful)), // Nogoi
    (20138, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Curtain Pleco
    (20140, new(20619, [], FishTug.Strong, FishHookset.Powerful)), // Hardscale
    (20141, new(20619, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [1, 2])), // Eastern Pike
    (20142, new(20675, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240, Weathers: [4])), // Wraithfish
    (20143, new(2585, [4869, 4904], FishTug.Strong, FishHookset.Powerful, Weathers: [7, 8])), // Little Perykos
    (20524, new(2585, [4869, 4904], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960)), // Castaway Chocobo Chick
    // ──────────────────── 4.1 ────────────────────
    (20785, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Gyr Abanian Chub
    (20786, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Coral Horse
    (20787, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Maiden's Heart
    (20788, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Velodyna Salmon
    (20789, new(20615, [], FishTug.Strong, FishHookset.Powerful)), // Purple Buckler
    (21174, new(20619, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 1140, TimeEnd: 1380, Weathers: [3, 4])), // Cardinalfish
    (21175, new(20619, [], FishTug.Weak, FishHookset.Precise, TimeStart: 720, TimeEnd: 960, Weathers: [3, 4, 5, 11])), // Rockfish
    (21176, new(20676, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720, Weathers: [5])), // Ukiki
    (21177, new(20675, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 0, TimeEnd: 240)), // Violet Prismfish
    (21178, new(20675, [], FishTug.Weak, FishHookset.Precise, TimeStart: 960, TimeEnd: 1200, Weathers: [2, 1])), // Guppy
    // ──────────────────── 4.2 ────────────────────
    (22389, new(20675, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 480)), // Mirage Mahi
    (22390, new(20676, [], FishTug.Weak, FishHookset.Precise, TimeStart: 300, TimeEnd: 420)), // Triplespine
    (22391, new(20619, [], FishTug.Strong, FishHookset.Powerful, Weathers: [2, 1])), // Alligator Snapping Turtle
    (22392, new(20613, [20064], FishTug.Legendary, FishHookset.Powerful, Weathers: [3, 4])), // Redtail
    (22393, new(20617, [], FishTug.Legendary, FishHookset.Powerful)), // Usuginu Octopus
    (22394, new(20616, [20025], FishTug.Legendary, FishHookset.Powerful, Weathers: [3, 4])), // Saltmill
    (22395, new(20614, [], FishTug.Weak, FishHookset.Precise)), // Bonsai Fish
    (22396, new(20617, [20112], FishTug.Weak, FishHookset.Precise)), // Ribbon Eel
    (22397, new(20675, [], FishTug.Strong, FishHookset.Powerful, TimeStart: 240, TimeEnd: 480)), // Red Prismfish
    (22398, new(20614, [20127], FishTug.Strong, FishHookset.Powerful, Weathers: [3, 4, 5])), // Elder Gourami
    // ──────────────────── 4.3 ────────────────────
    (23054, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful)), // Shrieker
    (23055, new(20675, [22397], FishTug.Strong, FishHookset.Powerful)), // White Goldfish
    (23056, new(20675, [22397], FishTug.Weak, FishHookset.Precise)), // Firelight Goldfish
    (23057, new(20615, [20056], FishTug.Legendary, FishHookset.Precise)), // Hookstealer
    (23058, new(20675, [], FishTug.Legendary, FishHookset.Precise, Weathers: [9])), // Sapphire Fan
    (23059, new(20619, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960)), // The Archbishop
    (23060, new(20619, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [11])), // Bondsplitter
    (23061, new(20615, [20056], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720)), // The Undecided
    (23062, new(20616, [20025], FishTug.Legendary, FishHookset.Powerful, Weathers: [1])), // Diamond-eye
    (23063, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful)), // Rising Dragon
    (23064, new(20676, [], FishTug.Legendary, FishHookset.Powerful)), // The Gambler
    (23065, new(20676, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1200)), // The Winter Queen
    (23066, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful, Weathers: [9])), // Rakshasa
    (23067, new(20675, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 720, TimeEnd: 840)), // Bokuden
    (23068, new(20675, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4])), // Hagoromo Koi
    (23069, new(20675, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 1200, TimeEnd: 1440)), // The Word of God
    (23070, new(20675, [], FishTug.Legendary, FishHookset.Precise, Weathers: [5])), // Yat Khan
    (23071, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Curefish
    (23072, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Lake Sphairai
    (23073, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Warmscale Pleco
    (23074, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Shirogane Clam
    (23075, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Illuminati Mask
    // ──────────────────── 4.4 ────────────────────
    (24203, new(20675, [21177], FishTug.Weak, FishHookset.Precise)), // Indigo Prismfish
    (24204, new(20675, [], FishTug.Weak, FishHookset.Precise, TimeStart: 0, TimeEnd: 960, Weathers: [2, 1], PreviousWeathers: [2])), // Green Prismfish
    (24205, new(20615, [20056], FishTug.Legendary, FishHookset.Powerful, Weathers: [9])), // Watcher Catfish
    (24206, new(20613, [20064], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 720, Weathers: [3, 4])), // Bloodtail Zombie
    (24207, new(20675, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1200)), // Hardhead Trout
    (24208, new(20675, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [4])), // Downstream Loach
    (24209, new(20619, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440, Weathers: [1])), // Corpse Chub
    (24210, new(20613, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2], PreviousWeathers: [4])), // The Last Tear
    (24211, new(20619, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1200, Weathers: [3])), // Hemon
    (24212, new(20619, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [1], PreviousWeathers: [3, 5, 4, 11])), // Moksha
    (24213, new(20614, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 240, TimeEnd: 360)), // Princess Killifish
    (24214, new(20676, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 480, Weathers: [3], PreviousWeathers: [9])), // Ku'er
    (24215, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful, Weathers: [5], PreviousWeathers: [1, 2])), // Argonautica
    (24216, new(20675, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [2, 1], PreviousWeathers: [3])), // Hagoromo Bijin
    (24217, new(20614, [20127], FishTug.Legendary, FishHookset.Powerful, TimeStart: 480, TimeEnd: 960, Weathers: [3], PreviousWeathers: [7, 6])), // Duskfish
    (24218, new(20619, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 480, Weathers: [4])), // Blade Skipper
    // ──────────────────── 4.5 ────────────────────
    (24557, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Northern Oyster
    (24558, new(28634, [], FishTug.Weak, FishHookset.Precise)), // Ruby Laver
    (24559, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Chakrafish
    (24560, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Wicked Wartfish
    (24561, new(28634, [], FishTug.Strong, FishHookset.Powerful)), // Othardian Salmon
    (24881, new(20619, [], FishTug.Legendary, FishHookset.Precise, Weathers: [2], PreviousWeathers: [1])), // Lily of the Veil
    (24882, new(20617, [20112], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440, Weathers: [9])), // The Vegetarian
    (24883, new(20676, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 600, TimeEnd: 1080, Weathers: [2], PreviousWeathers: [9])), // Seven Stars
    (24884, new(20617, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1440, Weathers: [9], PreviousWeathers: [2, 1])), // Pinhead
    (24885, new(20614, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [7])), // Pomegranate Trout
    (24886, new(20619, [], FishTug.Legendary, FishHookset.Powerful, Weathers: [1], PreviousWeathers: [2])), // Glarramundi
    (24887, new(20675, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 1200, TimeEnd: 1440, Weathers: [1])), // Hermit's End
    (24888, new(20675, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1440, Weathers: [8])), // Suiten Ippeki
    (24889, new(20675, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 480, Weathers: [2], PreviousWeathers: [3])), // Axelrod
    (24890, new(20619, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 720, TimeEnd: 960, Weathers: [4])), // The Unraveled Bow
    (24891, new(20619, [], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 480, Weathers: [2, 1], PreviousWeathers: [7])), // Nhaama's Treasure
    (24892, new(20615, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 480, TimeEnd: 720, Weathers: [1], PreviousWeathers: [2])), // Garden Skipper
    (24893, new(20614, [20127], FishTug.Legendary, FishHookset.Powerful, TimeStart: 0, TimeEnd: 480, Weathers: [3, 4, 5], PreviousWeathers: [2])), // Banderole
    (24990, new(20675, [24207], FishTug.Legendary, FishHookset.Powerful, TimeStart: 960, TimeEnd: 1200)), // Xenacanthus
    (24991, new(20619, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(23060, 2)], Weathers: [11])), // Drepanaspis
    (24992, new(20616, [20025], FishTug.Legendary, FishHookset.Powerful, Predators: [(20040, 2)], TimeStart: 960, TimeEnd: 1080)), // Stethacanthus
    (24993, new(20676, [24214], FishTug.Legendary, FishHookset.Powerful, TimeStart: 240, TimeEnd: 480, Weathers: [3], PreviousWeathers: [9])), // The Ruby Dragon
    (24994, new(20675, [], FishTug.Legendary, FishHookset.Powerful, Predators: [(23056, 3), (24203, 3), (24204, 5)])), // Warden of the Seven Hues
    (24995, new(20675, [], FishTug.Legendary, FishHookset.Precise, TimeStart: 330, TimeEnd: 390, Weathers: [1], PreviousWeathers: [7])), // The Unconditional
    ];
}
