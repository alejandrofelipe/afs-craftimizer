using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;

namespace Artificer.Application.Fishing;

/// <summary>Ocean Fishing voyage state of this frame. <see cref="Zone"/> is 0, 1 or 2 (index into the route stops).</summary>
public readonly record struct OceanFishingSnapshot(uint RouteId, uint Zone, bool Spectral, bool Finished);

/// <summary>Reads the Ocean Fishing director each frame, without hooks. Main/framework thread only.</summary>
public static unsafe class OceanFishingReader
{
    public static OceanFishingSnapshot? Read()
    {
        var framework = EventFramework.Instance();
        var director = framework == null ? null : framework->GetInstanceContentOceanFishing();
        if (director == null)
            return null;
        return new OceanFishingSnapshot(director->CurrentRoute, director->CurrentZone, director->SpectralCurrentActive,
            director->Status == InstanceContentOceanFishing.OceanFishingStatus.Finished);
    }
}
