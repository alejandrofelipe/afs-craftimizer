using System.Collections.Generic;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishingLogFilterTests
{
    private static readonly byte[] Bits = [0b0000_0100, 0b1000_0000];

    [TestMethod]
    public void IsBitSet_ReadsLittleEndianBitWithinByte()
    {
        Assert.IsTrue(FishingLogFilter.IsBitSet(Bits, 2));
        Assert.IsTrue(FishingLogFilter.IsBitSet(Bits, 15));
        Assert.IsFalse(FishingLogFilter.IsBitSet(Bits, 3));
    }

    [TestMethod]
    public void IsBitSet_OutOfRange_False()
        => Assert.IsFalse(FishingLogFilter.IsBitSet(Bits, 16));

    [TestMethod]
    public void IsUndiscovered_ClearBit_True()
        => Assert.IsTrue(FishingLogFilter.IsUndiscovered(Bits, 3));

    [TestMethod]
    public void IsUndiscovered_SetBit_False()
        => Assert.IsFalse(FishingLogFilter.IsUndiscovered(Bits, 2));

    [TestMethod]
    public void IsUndiscovered_OutOfRange_False()
        => Assert.IsFalse(FishingLogFilter.IsUndiscovered(Bits, 16));

    [TestMethod]
    public void Visible_HideCaughtOff_ReturnsAll()
        => CollectionAssert.AreEqual(new List<uint> { 5, 6, 7 }, FishingLogFilter.Visible<uint>([5, 6, 7], x => x, false, id => id == 6));

    [TestMethod]
    public void Visible_HideCaughtOn_RemovesCaught_PreservesOrder()
        => CollectionAssert.AreEqual(new List<uint> { 5, 7 }, FishingLogFilter.Visible<uint>([5, 6, 7], x => x, true, id => id == 6));

    [TestMethod]
    public void Visible_FishNotInLog_NeverHidden()
        // FishingLog.IsCaught responde false para peixe sem entrada no log (ex.: peixe de missão) → nunca some.
        => CollectionAssert.AreEqual(new List<uint> { 99 }, FishingLogFilter.Visible<uint>([99, 6], x => x, true, id => id == 6));

    [TestMethod]
    public void Visible_AllCaught_ReturnsEmpty()
        => Assert.AreEqual(0, FishingLogFilter.Visible<uint>([5, 6], x => x, true, _ => true).Count);
}
