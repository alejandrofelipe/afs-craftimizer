using System.Collections.Generic;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishingBaitSummaryTests
{
    [TestMethod]
    public void Baits_DistinctInFirstSeenOrder()
    {
        var baits = new Dictionary<uint, uint> { [1] = 10, [2] = 20, [3] = 10 };
        CollectionAssert.AreEqual(new List<uint> { 10, 20 }, FishingBaitSummary.Baits([1, 2, 3], id => [baits[id]]));
    }

    [TestMethod]
    public void Baits_SkipsZeroAndUnknown()
        => CollectionAssert.AreEqual(new List<uint> { 30 }, FishingBaitSummary.Baits([1, 2], id => id == 2 ? [30u] : [0u]));

    [TestMethod]
    public void Baits_IncludesAlternatives_Distinct()
    {
        var baits = new Dictionary<uint, uint[]> { [1] = [10, 20], [2] = [20, 30] };
        CollectionAssert.AreEqual(new List<uint> { 10, 20, 30 }, FishingBaitSummary.Baits([1, 2], id => baits[id]));
    }

    [TestMethod]
    public void Stock_Zero_Out()
        => Assert.AreEqual(BaitStock.Out, FishingBaitSummary.Stock(0));

    [TestMethod]
    public void Stock_BelowThreshold_Low()
    {
        Assert.AreEqual(BaitStock.Low, FishingBaitSummary.Stock(1));
        Assert.AreEqual(BaitStock.Low, FishingBaitSummary.Stock(19));
    }

    [TestMethod]
    public void Stock_AtThreshold_Ok()
        => Assert.AreEqual(BaitStock.Ok, FishingBaitSummary.Stock(20));
}
