using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class PredatorCatchCounterTests
{
    private static int CaughtOf(PredatorCatchCounter counter, uint id)
        => counter.Caught.TryGetValue(id, out var c) ? c : 0;

    [TestMethod]
    public void Observe_FirstObservation_IsNotCounted()
    {
        var counter = new PredatorCatchCounter();
        counter.Observe(10, 5);
        Assert.AreEqual(0, CaughtOf(counter, 10));
    }

    [TestMethod]
    public void Observe_Catch_Increments()
    {
        var counter = new PredatorCatchCounter();
        counter.Observe(10, 5);
        counter.Observe(10, 6);
        counter.Observe(10, 8);
        Assert.AreEqual(3, CaughtOf(counter, 10));
    }

    [TestMethod]
    public void Observe_CatchThenMooch_KeepsCount()
    {
        var counter = new PredatorCatchCounter();
        counter.Observe(10, 0);
        counter.Observe(10, 1);
        counter.Observe(10, 0);
        Assert.AreEqual(1, CaughtOf(counter, 10));
    }

    [TestMethod]
    public void Observe_SellThenCatchAgain_CountsOnlyNewIncreases()
    {
        var counter = new PredatorCatchCounter();
        counter.Observe(10, 3);
        counter.Observe(10, 4);
        counter.Observe(10, 0);
        counter.Observe(10, 2);
        Assert.AreEqual(3, CaughtOf(counter, 10));
    }

    [TestMethod]
    public void Reset_ClearsCountsAndLastObservation()
    {
        var counter = new PredatorCatchCounter();
        counter.Observe(10, 0);
        counter.Observe(10, 2);
        counter.Reset();
        Assert.AreEqual(0, counter.Caught.Count);
        counter.Observe(10, 5);
        Assert.AreEqual(0, CaughtOf(counter, 10));
        counter.Observe(10, 6);
        Assert.AreEqual(1, CaughtOf(counter, 10));
    }

    [TestMethod]
    public void Observe_MultipleIds_AreIndependent()
    {
        var counter = new PredatorCatchCounter();
        counter.Observe(10, 0);
        counter.Observe(20, 7);
        counter.Observe(10, 2);
        counter.Observe(20, 6);
        counter.Observe(20, 8);
        Assert.AreEqual(2, CaughtOf(counter, 10));
        Assert.AreEqual(2, CaughtOf(counter, 20));
    }
}
