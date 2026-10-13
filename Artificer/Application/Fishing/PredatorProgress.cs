using System;
using System.Collections.Generic;

namespace Artificer.Application.Fishing;

public readonly record struct PredatorStatus(uint FishId, int Caught, int Required)
{
    public bool Done => Caught >= Required;
}

public static class PredatorProgress
{
    public static PredatorStatus[] Compute(IReadOnlyDictionary<uint, int> baseline, IReadOnlyDictionary<uint, int> current, (uint FishId, int Count)[] required)
    {
        var result = new PredatorStatus[required.Length];
        for (var i = 0; i < required.Length; i++)
        {
            var (fishId, count) = required[i];
            var start = baseline.TryGetValue(fishId, out var b) ? b : 0;
            var now = current.TryGetValue(fishId, out var c) ? c : 0;
            result[i] = new PredatorStatus(fishId, Math.Clamp(now - start, 0, count), count);
        }
        return result;
    }
}
