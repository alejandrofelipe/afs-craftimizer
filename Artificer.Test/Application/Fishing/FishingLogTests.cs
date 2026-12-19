using System.Collections.Generic;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishingLogTests
{
    private static readonly Dictionary<uint, uint> Index = FishingLog.BuildFishParameterIndex(
    [
        (RowId: 1u, ItemId: 100u, IsInLog: true),
        (RowId: 2u, ItemId: 200u, IsInLog: false), // fora do log (ex.: peixe de missão)
        (RowId: 3u, ItemId: 0u, IsInLog: true),     // sem item
        (RowId: 4u, ItemId: 100u, IsInLog: true),   // duplicado: vale o 1º
    ]);

    [TestMethod]
    public void BuildIndex_KeepsOnlyLogRowsWithItem_FirstWins()
        => CollectionAssert.AreEquivalent(new Dictionary<uint, uint> { [100] = 1 }, Index);

    [TestMethod]
    public void IsCaught_FishNotInLog_IsNeverCaught()
        => Assert.IsFalse(FishingLog.IsCaught(200, Index, _ => true));

    [TestMethod]
    public void IsCaught_UsesFishParameterRowOfTheItem()
    {
        Assert.IsTrue(FishingLog.IsCaught(100, Index, row => row == 1));
        Assert.IsFalse(FishingLog.IsCaught(100, Index, row => row == 4));
    }
}
