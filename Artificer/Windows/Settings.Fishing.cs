using Artificer.Utils;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

namespace Artificer.Windows;

public sealed partial class Settings
{
    private void DrawTabFishing()
    {
        using var tab = ImRaii.TabItem("Fishing", ConsumeSelectedTab("Fishing"));
        if (!tab)
            return;

        ImGuiHelpers.ScaledDummy(5);

        var isDirty = false;

        DrawSectionTitle("FISHING HELPER");

        DrawOption(
            "Fishing spot helper",
            "Shows the fish of the fishing spot you're standing on, with bait, tug, hookset, time/weather windows and requirement progress (Fisher).",
            Config.EnableFishingSpotHelper,
            v => Config.EnableFishingSpotHelper = v,
            ref isDirty
        );

        DrawOption(
            "Cosmic mission helper",
            "Shows how to catch the fish required by your active cosmic exploration mission (Fisher).",
            Config.EnableCosmicFishingHelper,
            v => Config.EnableCosmicFishingHelper = v,
            ref isDirty
        );

        DrawOption(
            "Ocean Fishing helper",
            "Shows catchable fish for the current Ocean Fishing stop (normal or spectral current) and what the next stop needs.",
            Config.EnableOceanFishingHelper,
            v => Config.EnableOceanFishingHelper = v,
            ref isDirty
        );

        DrawOption(
            "Undiscovered spots on map",
            "While on Fisher, marks the approximate location of fishing spots you haven't discovered yet on the main map.",
            Config.ShowUndiscoveredFishingSpotsOnMap,
            v => Config.ShowUndiscoveredFishingSpotsOnMap = v,
            ref isDirty
        );

        ImGuiHelpers.ScaledDummy(5);
        if (ImGui.Button("Ocean Fishing schedule"))
            _plugin.OpenOceanSchedule();
        ImGuiUtils.HoveredTooltip("When to board for the ocean fish still missing from your Fishing Log (/oceanschedule).");

        if (isDirty)
            Config.Save();
    }
}
