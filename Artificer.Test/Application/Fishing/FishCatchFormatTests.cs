using Artificer.Application.Fishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Artificer.Test.Application.Fishing;

[TestClass]
public sealed class FishCatchFormatTests
{
    [DataTestMethod]
    [DataRow(FishTug.Weak, "!")]
    [DataRow(FishTug.Strong, "!!")]
    [DataRow(FishTug.Legendary, "!!!")]
    public void TugText_MapsAllValues(FishTug tug, string expected)
        => Assert.AreEqual(expected, FishCatchFormat.TugText(tug));

    [DataTestMethod]
    [DataRow(FishHookset.Regular, "Hook")]
    [DataRow(FishHookset.Precise, "Precision Hookset")]
    [DataRow(FishHookset.Powerful, "Powerful Hookset")]
    [DataRow(FishHookset.Stellar, "Stellar Hookset")]
    [DataRow(FishHookset.Unknown, "?")]
    public void HooksetName_MapsAllValues(FishHookset h, string expected)
        => Assert.AreEqual(expected, FishCatchFormat.HooksetName(h));

    [TestMethod]
    public void TugText_Unknown_IsQuestionMark()
        => Assert.AreEqual("?", FishCatchFormat.TugText(FishTug.Unknown));

    [DataTestMethod]
    [DataRow((ushort)300, (ushort)420, "ET 05:00–07:00")]
    [DataRow((ushort)1080, (ushort)360, "ET 18:00–06:00")]   // cruza a meia-noite
    [DataRow((ushort)0, (ushort)60, "ET 00:00–01:00")]
    [DataRow((ushort)1380, (ushort)1440, "ET 23:00–24:00")]
    public void TimeWindowText_FormatsEorzeanMinutes(ushort start, ushort end, string expected)
        => Assert.AreEqual(expected, FishCatchFormat.TimeWindowText(start, end));

    [TestMethod]
    public void TimeWindowText_NoRestriction_IsNull()
        => Assert.IsNull(FishCatchFormat.TimeWindowText(0, 0));
}