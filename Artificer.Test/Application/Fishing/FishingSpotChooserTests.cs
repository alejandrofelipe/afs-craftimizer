using System.Numerics;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishingSpotChooserTests
{
    private static readonly FishingSpotInfo Cast = new(1, "Cast", 0, 0, 1, []);
    private static readonly FishingSpotInfo Near = new(2, "Near", 0, 0, 1, []);

    [TestMethod]
    public void Fishing_UsesCastSpot_NotGuess()
    {
        var (spot, guess) = FishingSpotChooser.Choose(true, true, Cast, Vector2.Zero, new(500, 500), () => Near);
        Assert.AreEqual(1u, spot?.RowId);
        Assert.IsFalse(guess);
    }

    [TestMethod]
    public void Fishing_WithoutCastSpotYet_ShowsNothing()
        => Assert.IsNull(FishingSpotChooser.Choose(true, true, null, null, Vector2.Zero, () => Near).Spot);

    [TestMethod]
    public void NotFishing_CannotFish_ShowsNothing()
        => Assert.IsNull(FishingSpotChooser.Choose(false, false, Cast, Vector2.Zero, Vector2.Zero, () => Near).Spot);

    [TestMethod]
    public void CanFish_NearLastCast_KeepsCastSpotConfirmed()
    {
        var (spot, guess) = FishingSpotChooser.Choose(false, true, Cast, Vector2.Zero, new(FishingSpotChooser.SameSpotDistance, 0), () => Near);
        Assert.AreEqual(1u, spot?.RowId);
        Assert.IsFalse(guess);
    }

    [TestMethod]
    public void CanFish_AwayFromLastCast_GuessesNearest()
    {
        var (spot, guess) = FishingSpotChooser.Choose(false, true, Cast, Vector2.Zero, new(FishingSpotChooser.SameSpotDistance + 1, 0), () => Near);
        Assert.AreEqual(2u, spot?.RowId);
        Assert.IsTrue(guess);
    }

    [TestMethod]
    public void CanFish_NoCastYet_GuessesNearest()
    {
        var (spot, guess) = FishingSpotChooser.Choose(false, true, null, null, Vector2.Zero, () => Near);
        Assert.AreEqual(2u, spot?.RowId);
        Assert.IsTrue(guess);
    }
}
