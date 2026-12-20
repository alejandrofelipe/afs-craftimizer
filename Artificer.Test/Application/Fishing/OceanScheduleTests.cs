using System;
using System.Collections.Generic;
using System.Linq;
using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class OceanScheduleTests
{
    private const long E = OceanSchedule.EpochMs;
    private const long H = 3_600_000L;

    private static (uint Limsa, uint Kugane) RoutesAt(int i) => (100u + (uint)i, 200u + (uint)i);

    // Rota 100 (slot 0, Limsa): parada Day com o peixe 7. Rota 101 (slot 1, Limsa): parada Night com 7 e 8 só no espectral.
    private static IReadOnlyList<OceanStop>? StopsOf(uint route) => route switch
    {
        100 => [new OceanStop("A", FishOceanTime.Day, 1, 2, [7], [])],
        101 => [new OceanStop("B", FishOceanTime.Night, 3, 4, [7], [8])],
        _ => null,
    };

    private static FishOceanTime TimeOf(uint id) => id == 7 ? FishOceanTime.Night : FishOceanTime.Always;

    [TestMethod]
    public void SlotAt_EpochAndBoundaries()
    {
        Assert.AreEqual(0, OceanSchedule.SlotAt(E));
        Assert.AreEqual(0, OceanSchedule.SlotAt(E + 2 * H - 1));
        Assert.AreEqual(1, OceanSchedule.SlotAt(E + 2 * H));
        Assert.AreEqual(-1, OceanSchedule.SlotAt(E - 1));
    }

    [TestMethod]
    public void DepartureTime_Epoch_Is1970_01_09_1600Utc()
        => Assert.AreEqual(new DateTimeOffset(1970, 1, 9, 16, 0, 0, TimeSpan.Zero), OceanSchedule.DepartureTime(0));

    [TestMethod]
    public void TableIndex_NegativeSlot_Wraps()
    {
        Assert.AreEqual(143, OceanSchedule.TableIndex(-1));
        Assert.AreEqual(0, OceanSchedule.TableIndex(144));
        Assert.AreEqual(1, OceanSchedule.TableIndex(145));
    }

    [TestMethod]
    public void NextBoardableSlot_BoardingWindow()
    {
        Assert.AreEqual(0, OceanSchedule.NextBoardableSlot(E));
        Assert.IsTrue(OceanSchedule.IsBoarding(E));
        Assert.AreEqual(0, OceanSchedule.NextBoardableSlot(E + 15 * 60_000 - 1));
        Assert.AreEqual(1, OceanSchedule.NextBoardableSlot(E + 15 * 60_000));
        Assert.IsFalse(OceanSchedule.IsBoarding(E + 15 * 60_000));
    }

    [TestMethod]
    public void Upcoming_TwoPortsPerSlot()
    {
        var got = OceanSchedule.Upcoming(0, 2, RoutesAt).Select(d => (d.Slot, d.Port, d.RouteId)).ToList();
        CollectionAssert.AreEqual(new List<(long, OceanPort, uint)>
        {
            (0, OceanPort.Limsa, 100), (0, OceanPort.Kugane, 200), (1, OceanPort.Limsa, 101), (1, OceanPort.Kugane, 201),
        }, got);
    }

    [TestMethod]
    public void NextChance_RespectsStopTime()
    {
        var chance = OceanSchedule.NextChance(7, 0, RoutesAt, StopsOf, TimeOf);
        Assert.IsNotNull(chance);
        Assert.AreEqual(1, chance.Departure.Slot);
        Assert.AreEqual(OceanPort.Limsa, chance.Departure.Port);
        Assert.AreEqual(101u, chance.Departure.RouteId);
        Assert.IsFalse(chance.SpectralOnly);
    }

    [TestMethod]
    public void NextChance_SpectralOnlyFlag()
        => Assert.IsTrue(OceanSchedule.NextChance(8, 0, RoutesAt, StopsOf, TimeOf)!.SpectralOnly);

    [TestMethod]
    public void NextChance_NotInCycle_Null()
        => Assert.IsNull(OceanSchedule.NextChance(9, 0, RoutesAt, StopsOf, TimeOf));

    [DataTestMethod]
    [DataRow(1u, OceanPort.Limsa)]
    [DataRow(12u, OceanPort.Limsa)]
    [DataRow(13u, OceanPort.Kugane)]
    [DataRow(21u, OceanPort.Kugane)]
    public void PortOf_SplitsAt12(uint route, OceanPort expected)
        => Assert.AreEqual(expected, OceanSchedule.PortOf(route));

    [TestMethod]
    public void PredictedRoute_UsesPortColumn()
        => Assert.AreEqual(201u, OceanSchedule.PredictedRoute(145, OceanPort.Kugane, RoutesAt));

    // --- correções da revisão final ---

    private static readonly OceanStop DayStop = new("D", FishOceanTime.Day, 1, 2, [10, 11], [12]);
    private static readonly OceanStop NightStop = new("N", FishOceanTime.Night, 3, 4, [10], [13]);

    [TestMethod]
    public void MissingByStop_FiltersCaughtAndStopTime()
    {
        // 11 é Night-only: não sai na parada Day. 12 já foi pescado.
        FishOceanTime Time(uint id) => id == 11 ? FishOceanTime.Night : FishOceanTime.Always;
        var rows = OceanSchedule.MissingByStop([DayStop, NightStop], new HashSet<uint> { 10, 11, 13 }, Time);
        Assert.AreEqual("10", string.Join(',', rows[0].Fish.Select(f => f.FishId)));
        Assert.AreEqual("10,13", string.Join(',', rows[1].Fish.Select(f => f.FishId)));
        Assert.IsTrue(rows[1].Fish.Single(f => f.FishId == 13).SpectralOnly);
        Assert.IsFalse(rows[1].Fish.Single(f => f.FishId == 10).SpectralOnly);
    }

    [TestMethod]
    public void VoyageCount_DistinctAcrossStops()
    {
        var rows = OceanSchedule.MissingByStop([DayStop, NightStop], new HashSet<uint> { 10, 13 }, _ => FishOceanTime.Always);
        Assert.AreEqual((2, 1), OceanSchedule.VoyageCount(rows, id => id == 13)); // 10 nas duas paradas conta 1
    }

    [TestMethod]
    public void OrderFish_BlueThenSlotThenPortThenName_NullLast()
    {
        var stop = DayStop;
        OceanChance At(long slot, OceanPort port) => new(new OceanDeparture(slot, OceanSchedule.DepartureTime(slot), port, 1), stop, false);
        var rows = new (string Name, bool Blue, OceanChance? Chance)[]
        {
            ("Zed", false, At(1, OceanPort.Limsa)),
            ("NoChance", false, null),
            ("Amy", false, At(1, OceanPort.Kugane)),
            ("Bob", false, At(1, OceanPort.Limsa)),
            ("Early", false, At(0, OceanPort.Kugane)),
            ("BlueLate", true, At(9, OceanPort.Limsa)),
        };
        var order = OceanSchedule.OrderFish(rows, r => r.Blue, r => r.Chance, r => r.Name).Select(r => r.Name);
        Assert.AreEqual("BlueLate,Early,Bob,Zed,Amy,NoChance", string.Join(',', order));
    }

    [TestMethod]
    public void NextChance_EarliestOfTwoWins()
    {
        // Peixe 7 (Always) sai na rota 100 (slot 0) e na 101 (slot 1): vence o slot 0.
        var chance = OceanSchedule.NextChance(7, 0, RoutesAt, StopsOf, _ => FishOceanTime.Always);
        Assert.AreEqual(0, chance!.Departure.Slot);
    }

    [TestMethod]
    public void NextChance_WrapsPastLoopEnd()
    {
        // A partir do slot 143 o índice 0 (rota 100, Day) volta no slot 144.
        var chance = OceanSchedule.NextChance(7, 143, RoutesAt, StopsOf, _ => FishOceanTime.Day);
        Assert.AreEqual(144, chance!.Departure.Slot);
        Assert.AreEqual(100u, chance.Departure.RouteId);
    }

    [TestMethod]
    public void NextChance_KuganePort()
    {
        IReadOnlyList<OceanStop>? Kugane(uint route) => route == 200 ? [new OceanStop("K", FishOceanTime.Always, 5, 6, [42], [])] : null;
        var chance = OceanSchedule.NextChance(42, 0, RoutesAt, Kugane, _ => FishOceanTime.Always);
        Assert.AreEqual(OceanPort.Kugane, chance!.Departure.Port);
    }

    [TestMethod]
    public void Countdown_Formats()
    {
        Assert.AreEqual("boarding now", OceanSchedule.Countdown(E, E));
        Assert.AreEqual("boarding now", OceanSchedule.Countdown(E, E + 60_000));
        Assert.AreEqual("in 1m", OceanSchedule.Countdown(E + 30_000, E));
        Assert.AreEqual("in 59m", OceanSchedule.Countdown(E + 59 * 60_000 + 30_000, E));
        Assert.AreEqual("in 1h 00m", OceanSchedule.Countdown(E + H, E));
        Assert.AreEqual("in 2d 4h", OceanSchedule.Countdown(E + 52 * H, E));
    }

    // --- minors da v3.1 ---

    [TestMethod]
    public void SetKey_OrderIndependent_DistinguishesSameCount()
    {
        Assert.AreEqual(OceanSchedule.SetKey([1, 2, 3]), OceanSchedule.SetKey([3, 1, 2]));
        Assert.AreNotEqual(OceanSchedule.SetKey([1, 2, 3]), OceanSchedule.SetKey([1, 2, 4]));
        Assert.AreEqual(3, OceanSchedule.SetKey([1, 2, 3]).Count);
    }

    [TestMethod]
    public void DateLabel_TodayWeekdayThenMonthDay()
    {
        var now = new DateTime(2026, 12, 19, 20, 0, 0);
        Assert.AreEqual("21:00", OceanSchedule.DateLabel(new DateTime(2026, 12, 19, 21, 0, 0), now));
        Assert.AreEqual("Sun 01:00", OceanSchedule.DateLabel(new DateTime(2026, 12, 20, 1, 0, 0), now));
        Assert.AreEqual("Fri 13:00", OceanSchedule.DateLabel(new DateTime(2026, 12, 25, 13, 0, 0), now));
        Assert.AreEqual("Dec 26 13:00", OceanSchedule.DateLabel(new DateTime(2026, 12, 26, 13, 0, 0), now));
        Assert.AreEqual("Dec 31 13:00", OceanSchedule.DateLabel(new DateTime(2026, 12, 31, 13, 0, 0), now));
    }

    [TestMethod]
    public void RouteMismatch_OnlyWhenDifferent()
    {
        // Rotas nas faixas reais dos portos (Limsa 1–12, Kugane 13–21): slot 1 → (2, 14).
        static (uint, uint) Real(int i) => ((uint)(i % 12) + 1, (uint)(i % 9) + 13);
        Assert.IsNull(OceanSchedule.RouteMismatch(1, 2, Real));
        Assert.AreEqual(14u, OceanSchedule.RouteMismatch(1, 15, Real)); // Kugane: previsto 14, real 15
    }
}
