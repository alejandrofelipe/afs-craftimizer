using System.Collections.Generic;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class PredatorProgressTests
{
    [TestMethod]
    public void Compute_UsesCaughtCount()
    {
        var r = PredatorProgress.Compute(new Dictionary<uint, int> { [10] = 2 }, [(10u, 3)]);
        Assert.AreEqual(10u, r[0].FishId);
        Assert.AreEqual(2, r[0].Caught);
        Assert.AreEqual(3, r[0].Required);
        Assert.IsFalse(r[0].Done);
    }

    [TestMethod]
    public void Compute_ClampsAtRequired_AndMarksDone()
    {
        var r = PredatorProgress.Compute(new Dictionary<uint, int> { [10] = 9 }, [(10u, 3)]);
        Assert.AreEqual(3, r[0].Caught);
        Assert.IsTrue(r[0].Done);
    }

    [TestMethod]
    public void Compute_NegativeCaught_ClampsToZero()
    {
        var r = PredatorProgress.Compute(new Dictionary<uint, int> { [10] = -2 }, [(10u, 3)]);
        Assert.AreEqual(0, r[0].Caught);
    }

    [TestMethod]
    public void Compute_NegativeRequired_DoesNotThrow()
    {
        var r = PredatorProgress.Compute(new Dictionary<uint, int> { [10] = 2 }, [(10u, -1)]);
        Assert.AreEqual(0, r[0].Caught);
    }

    [TestMethod]
    public void Compute_MissingEntries_TreatedAsZero()
    {
        var r = PredatorProgress.Compute(new Dictionary<uint, int> { [10] = 1 }, [(10u, 2), (20u, 1)]);
        Assert.AreEqual(1, r[0].Caught);
        Assert.AreEqual(0, r[1].Caught);
    }

    [TestMethod]
    public void Compute_EmptyRequirement_ReturnsEmpty()
        => Assert.AreEqual(0, PredatorProgress.Compute(new Dictionary<uint, int>(), []).Length);
}
