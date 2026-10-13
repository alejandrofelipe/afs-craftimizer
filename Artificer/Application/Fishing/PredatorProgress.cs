using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public readonly record struct PredatorStatus(uint FishId, int Caught, int Required)
{
    public bool Done => Caught >= Required;
}

public static class PredatorProgress
{
    // caught: capturas acumuladas por id (ver PredatorCatchCounter); ids ausentes contam 0.
    public static PredatorStatus[] Compute(IReadOnlyDictionary<uint, int> caught, (uint FishId, int Count)[] required)
    {
        var result = new PredatorStatus[required.Length];
        for (var i = 0; i < required.Length; i++)
        {
            var (fishId, count) = required[i];
            var c = caught.TryGetValue(fishId, out var v) ? v : 0;
            result[i] = new PredatorStatus(fishId, Math.Clamp(c, 0, Math.Max(count, 0)), count);
        }
        return result;
    }
}
