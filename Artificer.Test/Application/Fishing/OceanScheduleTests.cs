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
}
