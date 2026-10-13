using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishingSpotLocatorTests
{
    private static FishingSpotInfo Spot(uint id, float x, float z, float r) => new(id, $"S{id}", x, z, r, []);

    [TestMethod]
    public void WorldToMarker_AppliesOffsetScaleAndCenter()
    {
        Assert.AreEqual(1024f, FishingSpotLocator.WorldToMarker(0f, 0, 100), 0.001f);
        Assert.AreEqual(1124f, FishingSpotLocator.WorldToMarker(100f, 0, 100), 0.001f);
        Assert.AreEqual(1224f, FishingSpotLocator.WorldToMarker(100f, 0, 200), 0.001f);
        Assert.AreEqual(1074f, FishingSpotLocator.WorldToMarker(100f, -50, 100), 0.001f);
    }

    [TestMethod]
    public void FindNearest_EmptyList_ReturnsNull()
        => Assert.IsNull(FishingSpotLocator.FindNearest([], 0, 0));

    [TestMethod]
    public void FindNearest_InsideRadius_ReturnsSpot()
        => Assert.AreEqual(1u, FishingSpotLocator.FindNearest([Spot(1, 100, 100, 20)], 110, 100)?.RowId);

    [TestMethod]
    public void FindNearest_OnRadiusBorder_IsInside()
        => Assert.AreEqual(1u, FishingSpotLocator.FindNearest([Spot(1, 100, 100, 20)], 120, 100)?.RowId);

    [TestMethod]
    public void FindNearest_OutsideRadius_ReturnsNull()
        => Assert.IsNull(FishingSpotLocator.FindNearest([Spot(1, 100, 100, 20)], 121, 100));

    [TestMethod]
    public void FindNearest_OutsideRadius_WithoutRadiusRequirement_ReturnsClosest()
        => Assert.AreEqual(2u, FishingSpotLocator.FindNearest([Spot(1, 0, 0, 5), Spot(2, 500, 500, 5)], 400, 400, requireWithinRadius: false)?.RowId);

    [TestMethod]
    public void FindNearest_OverlappingSpots_PrefersSmallestDistanceOverRadius()
    {
        var a = Spot(1, 110, 100, 50); // dist 10 / raio 50 = 0.2
        var b = Spot(2, 92, 100, 10);  // dist 8  / raio 10 = 0.8
        Assert.AreEqual(1u, FishingSpotLocator.FindNearest([a, b], 100, 100)?.RowId);
    }
}
