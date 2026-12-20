using System.Collections.Generic;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class OceanVoyageTests
{
    private static readonly Dictionary<uint, FishOceanTime> Times = new()
    {
        [1] = FishOceanTime.Night,
        [2] = FishOceanTime.Day,
        [3] = FishOceanTime.Always,
        [4] = FishOceanTime.Day | FishOceanTime.Night,
    };

    private static FishOceanTime TimeOf(uint id) => Times[id];

    [DataTestMethod]
    [DataRow(1u, FishOceanTime.Night)]
    [DataRow(2u, FishOceanTime.Day)]
    [DataRow(3u, FishOceanTime.Sunset)]
    [DataRow(0u, FishOceanTime.Never)]
    [DataRow(4u, FishOceanTime.Never)]
    public void StopTime_MapsGatherBuddyOrder(uint row, FishOceanTime expected)
        => Assert.AreEqual(expected, OceanVoyage.StopTime(row));

    [TestMethod]
    public void SplitByTime_KeepsOrderAndSeparatesOtherTimes()
    {
        var (now, other) = OceanVoyage.SplitByTime([1, 2, 3, 4], FishOceanTime.Night, TimeOf);
        CollectionAssert.AreEqual(new List<uint> { 1, 3, 4 }, now);
        CollectionAssert.AreEqual(new List<uint> { 2 }, other);
    }

    [TestMethod]
    public void Missing_CountsOnlyCatchableNotCaught()
    {
        var result = OceanVoyage.Missing([1, 2, 3, 4], FishOceanTime.Night, TimeOf, id => id == 3, id => id is 1 or 2);
        Assert.AreEqual((2, 1), result);
    }

    [TestMethod]
    public void TimeOf_UnknownFish_IsAlways()
    {
        Assert.AreEqual(FishOceanTime.Always, OceanVoyage.TimeOf(1));
        Assert.AreEqual(FishOceanTime.Night, OceanVoyage.TimeOf(29788)); // Sothis
    }

    [DataTestMethod]
    [DataRow(1u, 0u, 3, false, true)]
    [DataRow(1u, 2u, 3, false, true)]
    [DataRow(0u, 0u, 3, false, false)]
    [DataRow(1u, 3u, 3, false, false)]
    [DataRow(1u, 0u, 0, false, false)]
    [DataRow(1u, 0u, 3, true, false)]
    public void IsActive_RejectsFinishedAndInvalid(uint route, uint zone, int stops, bool finished, bool expected)
        => Assert.AreEqual(expected, OceanVoyage.IsActive(route, zone, stops, finished));

    [TestMethod]
    public void Next_ReturnsFollowingStop_NullOnLast()
    {
        OceanStop Stop(string name) => new(name, FishOceanTime.Day, 0, 0, [], []);
        var stops = new[] { Stop("a"), Stop("b"), Stop("c") };
        Assert.AreSame(stops[1], OceanVoyage.Next(stops, 0));
        Assert.IsNull(OceanVoyage.Next(stops, 2));
        Assert.IsNull(OceanVoyage.Next(stops, 5));
    }

    // Junior Jinbei está nos dois pontos de Thavnair: a parada conta o peixe uma vez só.
    private static readonly OceanStop Thavnair = new("Thavnair", FishOceanTime.Day, 336, 337, [10, 11, 51687], [12, 51687]);

    [TestMethod]
    public void StopFish_UnionWithoutDuplicates()
        => CollectionAssert.AreEqual(new List<uint> { 10, 11, 51687, 12 }, OceanVoyage.StopFish(Thavnair));

    [TestMethod]
    public void SpectralOnlyFish_ExcludesFishAlsoInNormalSpot()
        => CollectionAssert.AreEqual(new List<uint> { 12 }, OceanVoyage.SpectralOnlyFish(Thavnair));

    [DataTestMethod]
    [DataRow(false, new uint[] { 10, 11, 51687 })]
    [DataRow(true, new uint[] { 12, 51687 })]
    public void ActiveFish_FollowsSpectralCurrent(bool spectral, uint[] expected)
        => CollectionAssert.AreEqual(expected, OceanVoyage.ActiveFish(Thavnair, spectral));

    [TestMethod]
    public void Missing_OfStop_CountsSharedFishOnce()
        => Assert.AreEqual((1, 0), OceanVoyage.Missing(OceanVoyage.StopFish(Thavnair), FishOceanTime.Day, _ => FishOceanTime.Always,
            id => id != 51687, _ => false));

    [TestMethod]
    public void MissingText_ZeroIsNothingMissing()
    {
        Assert.AreEqual("nothing missing", OceanVoyage.MissingText(0, 0));
        Assert.AreEqual("3 missing", OceanVoyage.MissingText(3, 0));
        Assert.AreEqual("3 missing (1 blue)", OceanVoyage.MissingText(3, 1));
    }
}
