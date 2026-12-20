using System.Collections.Generic;
using System.Linq;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishCatchDataTests
{
    // Rotas de mooch alternativas declaradas explicitamente no GatherBuddy: o elo é pescado por outro caminho
    // do que o da própria entry (8761 Ninja Betta: Assassin Betta via Ala Mhigan Fighting Fish em vez de Silverfish;
    // 12784 Manasail: Rudderfish via Sky Faerie em vez de isca direta). O invariante de prefixo não se aplica.
    private static readonly HashSet<uint> AlternativeMoochRoutes = [8761, 12784];

    [DataTestMethod]
    [DataRow("ARR", 299)]
    [DataRow("HW", 190)]
    [DataRow("SB", 208)]
    [DataRow("ShB", 391)]
    [DataRow("EW", 266)]
    [DataRow("DT", 973)]
    public void Sources_HaveExpectedCoverage(string expansion, int floor)
    {
        var source = FishCatchData.Sources.FirstOrDefault(s => s.Expansion == expansion);
        Assert.IsNotNull(source.Data, $"Fonte {expansion} ausente");
        Assert.IsTrue(source.Data.Length >= floor, $"{expansion}: {source.Data.Length} < {floor}");
    }

    [TestMethod]
    public void EveryEntry_HasDefinedMechanics() // BaitItemId 0 = sentinela "isca desconhecida" (decisão 2026-08-31)
    {
        foreach (var (id, e) in FishCatchData.Entries)
        {
            Assert.IsTrue(e.BaitItemId != 0 || e.MoochChain.Length == 0,
                $"Peixe {id}: mooch chain com bait sentinela"); // isca desconhecida só ocorre sem mooch
            Assert.IsTrue(System.Enum.IsDefined(e.Tug), $"Peixe {id}: tug indefinido");
            Assert.IsTrue(System.Enum.IsDefined(e.Hookset), $"Peixe {id}: hookset indefinido");
            Assert.IsTrue(e.MultiHook <= 5, $"Peixe {id}: MultiHook {e.MultiHook} inválido"); // fonte tem 1/4/5 reais
        }
    }

    [TestMethod]
    public void UnknownBaits_OnlyLegacyDiadem()
    {
        // Peixes Cosmic usam a isca entregue pela missão (WKSMissionSupplyItem); o Junior Jinbei usa a do Teamcraft.
        // Sem isca restam só os Skybuilders do Diadem (ShB).
        var unknown = FishCatchData.Sources
            .SelectMany(s => s.Data.Where(d => d.Info.BaitItemId == 0).Select(d => (s.Expansion, d.Id)))
            .ToList();
        Assert.AreEqual(72, unknown.Count(u => u.Expansion == "ShB"));
        Assert.AreEqual(0, unknown.Count(u => u.Expansion == "DT"));
        Assert.AreEqual(72, unknown.Count);
    }

    [DataTestMethod]
    [DataRow(29788u, FishOceanTime.Night)]  // Sothis
    [DataRow(29789u, FishOceanTime.Night)]  // Coral Manta
    [DataRow(29790u, FishOceanTime.Sunset)] // Stonescale
    [DataRow(29791u, FishOceanTime.Day)]    // Elasmosaurus
    [DataRow(51687u, FishOceanTime.Always)] // Junior Jinbei
    public void OceanTime_FromGatherBuddy(uint fishId, FishOceanTime expected)
        => Assert.AreEqual(expected, FishCatchData.Entries[fishId].OceanTime);

    [TestMethod]
    public void OceanTime_RestrictedCount()
        => Assert.AreEqual(62, FishCatchData.Entries.Values.Count(i => i.OceanTime != FishOceanTime.Always));

    [TestMethod]
    public void JuniorJinbei_KrillOrPlumpWorm()
    {
        var info = FishCatchData.Entries[51687];
        Assert.AreEqual(29715u, info.BaitItemId);
        CollectionAssert.AreEqual(new uint[] { 29716 }, info.AltBaits);
    }

    [DataTestMethod]
    [DataRow(45735u, 45949u, 45950u)] // Melancholia (463): Cosmic Crane Fly / Cosmoworm
    [DataRow(45804u, 45962u, 45964u)] // Lunar Scorpion (483): Stellar Worm / Cosmic Leech
    [DataRow(45859u, 45965u, 45963u)] // Lunar Goldfish (491): Aetherochem Arthrolure / Cosmic Chimera Worm
    [DataRow(45835u, 45964u, 0u)]     // Atolla Jellyfish (479): Cosmic Leech
    [DataRow(45912u, 45963u, 0u)]     // Deepmoon Seadragon (493): Cosmic Chimera Worm
    public void CosmicMissionFish_UseSuppliedBaits(uint fishId, uint bait, uint alt)
    {
        var info = FishCatchData.Entries[fishId];
        Assert.AreEqual(bait, info.BaitItemId);
        CollectionAssert.AreEqual(alt == 0 ? System.Array.Empty<uint>() : new[] { alt }, info.AltBaits ?? []);
    }

    [TestMethod]
    public void AltBaits_AreNonZeroAndDistinctFromPrimary()
    {
        foreach (var (id, e) in FishCatchData.Entries)
            foreach (var alt in e.AltBaits ?? [])
            {
                Assert.AreNotEqual(0u, alt, $"Peixe {id}: alt bait 0");
                Assert.AreNotEqual(e.BaitItemId, alt, $"Peixe {id}: alt bait igual à principal");
                Assert.AreNotEqual(0u, e.BaitItemId, $"Peixe {id}: alt bait sem isca principal");
            }
    }

    [TestMethod]
    public void MoochChains_ReferenceKnownFish()
    {
        foreach (var (id, e) in FishCatchData.Entries)
            foreach (var mooch in e.MoochChain)
                Assert.IsTrue(FishCatchData.Entries.ContainsKey(mooch),
                    $"Peixe {id}: mooch {mooch} sem entry própria");
    }

    [TestMethod]
    public void Predators_ReferenceKnownFish()
    {
        foreach (var (id, e) in FishCatchData.Entries)
            foreach (var (fishId, count) in e.Predators ?? [])
            {
                Assert.IsTrue(count > 0, $"Peixe {id}: predator count {count}");
                Assert.IsTrue(FishCatchData.Entries.ContainsKey(fishId),
                    $"Peixe {id}: predator {fishId} sem entry própria");
            }
    }

    [TestMethod]
    public void MoochChains_AreFullyFlattened()
    {
        // Cadeia flattened: o 1º elo não pode ter cadeia própria (é pescado direto na isca),
        // e a cadeia própria de cada elo seguinte deve ser exatamente o prefixo anterior.
        foreach (var (id, e) in FishCatchData.Entries)
        {
            if (AlternativeMoochRoutes.Contains(id))
                continue;
            for (var i = 0; i < e.MoochChain.Length; i++)
            {
                Assert.IsTrue(FishCatchData.Entries.TryGetValue(e.MoochChain[i], out var link),
                    $"Peixe {id}: mooch {e.MoochChain[i]} sem entry própria");
                CollectionAssert.AreEqual(e.MoochChain[..i], link!.MoochChain,
                    $"Peixe {id}: cadeia não flattened no elo {e.MoochChain[i]}");
            }
        }
    }

    [TestMethod]
    public void Sources_HaveNoDuplicateKeys()
        => Assert.AreEqual(FishCatchData.Sources.Sum(s => s.Data.Length), FishCatchData.Entries.Count,
            "Item id duplicado entre partials de expansão");

    [TestMethod]
    public void TimeWindows_AreWithinADay()
    {
        foreach (var (id, e) in FishCatchData.Entries)
        {
            Assert.IsTrue(e.TimeStart < 1440, $"Peixe {id}: TimeStart {e.TimeStart}");
            Assert.IsTrue(e.TimeEnd <= 1440, $"Peixe {id}: TimeEnd {e.TimeEnd}");
        }
    }
}