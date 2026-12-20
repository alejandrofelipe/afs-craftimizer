using System;
using System.Collections.Generic;
using System.Linq;
using Artificer.Application.Fishing;
using Artificer.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishCardBuilderTests
{
    private static FishCardSources Sources(Dictionary<uint, int>? owned = null, uint equipped = 0, bool intuition = false,
        Func<(uint FishId, int Count)[], PredatorStatus[]>? predators = null)
        => new(
            id => $"#{id}",
            id => id + 1000,
            id => owned != null && owned.TryGetValue(id, out var n) ? n : 0,
            equipped,
            id => $"#{id}",
            intuition,
            predators ?? (req => req.Select(r => new PredatorStatus(r.FishId, 0, r.Count)).ToArray()));

    private static FishCatchInfo Info(uint bait = 2, FishTug tug = FishTug.Weak, FishHookset hookset = FishHookset.Regular)
        => new(bait, [], tug, hookset);

    [TestMethod]
    public void Build_NoInfo_CatchNull()
    {
        var card = FishCardBuilder.Build("Fish", 42, 3, null, Sources());
        Assert.IsNull(card.Catch);
        Assert.AreEqual("Fish", card.Name);
        Assert.AreEqual(42u, card.IconId);
        Assert.AreEqual(3, card.Quantity);
    }

    [TestMethod]
    public void Build_UnknownBait_EmptyBaits()
        => Assert.AreEqual(0, FishCardBuilder.Build("F", 1, 0, Info(bait: 0), Sources()).Catch!.Baits.Length);

    [TestMethod]
    public void BaitTooltip_States()
    {
        Assert.AreEqual("Bait: Krill — equipped", FishCardBuilder.BaitTooltip("Krill", true, 3));
        Assert.AreEqual("Bait: Krill — in inventory (3)", FishCardBuilder.BaitTooltip("Krill", false, 3));
        Assert.AreEqual("Bait: Krill — not in inventory", FishCardBuilder.BaitTooltip("Krill", false, 0));
    }

    [TestMethod]
    public void Build_BaitStates()
    {
        FishBaitState StateOf(Dictionary<uint, int> owned, uint equipped)
            => FishCardBuilder.Build("F", 1, 0, Info(bait: 2), Sources(owned, equipped)).Catch!.Baits[0].State;
        Assert.AreEqual(FishBaitState.Equipped, StateOf(new() { [2] = 5 }, 2));
        Assert.AreEqual(FishBaitState.Owned, StateOf(new() { [2] = 5 }, 0));
        Assert.AreEqual(FishBaitState.Missing, StateOf(new(), 0));
        Assert.AreEqual(1002u, FishCardBuilder.Build("F", 1, 0, Info(bait: 2), Sources()).Catch!.Baits[0].IconId);
    }

    [TestMethod]
    public void Build_AltBaits_NoteOnEveryBait()
    {
        var baits = FishCardBuilder.Build("F", 1, 0, Info(bait: 29715) with { AltBaits = [29716] }, Sources()).Catch!.Baits;
        Assert.AreEqual(2, baits.Length);
        foreach (var bait in baits)
            Assert.IsTrue(bait.Tooltip.EndsWith("\nBait: #29715 or #29716", StringComparison.Ordinal), bait.Tooltip);
        Assert.IsFalse(FishCardBuilder.Build("F", 1, 0, Info(bait: 2), Sources()).Catch!.Baits[0].Tooltip.Contains('\n', StringComparison.Ordinal));
    }

    [TestMethod]
    public void Build_Mooch()
    {
        var mooch = FishCardBuilder.Build("F", 1, 0, Info() with { MoochChain = [5, 6] }, Sources()).Catch!.Mooch;
        Assert.AreEqual("1005,1006", string.Join(',', mooch.Select(m => m.IconId)));
        Assert.AreEqual("Mooch: #5|Mooch: #6", string.Join('|', mooch.Select(m => m.Tooltip)));
    }

    [TestMethod]
    public void Build_TugHookset_FromFormat()
    {
        var c = FishCardBuilder.Build("F", 1, 0, Info(tug: FishTug.Strong, hookset: FishHookset.Precise), Sources()).Catch!;
        Assert.AreEqual(FishCardTug.Strong, c.Tug);
        Assert.AreEqual($"({FishCatchFormat.TugText(FishTug.Strong)})", c.TugText);
        Assert.AreEqual("Strong bite", c.TugTooltip);
        Assert.AreEqual(FishCardHookset.Precise, c.Hookset);
        Assert.AreEqual(FishCatchFormat.HooksetName(FishHookset.Precise), c.HooksetText);

        var u = FishCardBuilder.Build("F", 1, 0, Info(tug: FishTug.Unknown, hookset: FishHookset.Unknown), Sources()).Catch!;
        Assert.AreEqual(FishCardTug.Unknown, u.Tug);
        Assert.AreEqual(FishCardHookset.Unknown, u.Hookset);
    }

    [TestMethod]
    public void Build_Pills()
    {
        var c = FishCardBuilder.Build("F", 1, 0, Info() with { MultiHook = 3, Lure = FishLure.Modest, Snagging = true }, Sources()).Catch!;
        Assert.AreEqual(3, c.MultiHook);
        Assert.AreEqual("Lure: Modest", c.Lure);
        Assert.IsTrue(c.Snagging);
        Assert.IsNull(FishCardBuilder.Build("F", 1, 0, Info(), Sources()).Catch!.Lure);
    }

    [TestMethod]
    public void ConditionsText_TimeWeatherAfter()
    {
        var info = Info() with { TimeStart = 60, TimeEnd = 120, Weathers = [1, 2], PreviousWeathers = [3] };
        Assert.AreEqual($"{FishCatchFormat.TimeWindowText(60, 120)} · #1, #2 (after #3)", FishCardBuilder.ConditionsText(info, id => $"#{id}"));
        Assert.IsNull(FishCardBuilder.ConditionsText(Info(), id => $"#{id}"));
    }

    [TestMethod]
    public void Build_Predators_ProgressAndIntuition()
    {
        var info = Info() with { Predators = [(7, 2)] };
        var c = FishCardBuilder.Build("F", 1, 0, info, Sources(intuition: true, predators: _ => [new PredatorStatus(7, 1, 2)])).Catch!;
        Assert.AreEqual(new FishCardPredator("#7", 1, 2), c.Predators.Single());
        Assert.IsFalse(c.Predators[0].Done);
        Assert.IsTrue(c.IntuitionActive);
        Assert.AreEqual(0, FishCardBuilder.Build("F", 1, 0, Info(), Sources()).Catch!.Predators.Length);
    }

    [TestMethod]
    public void Build_PredatorRequiredZero_IsDone()
        => Assert.IsTrue(new FishCardPredator("x", 0, 0).Done);
}
