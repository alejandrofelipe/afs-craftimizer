using Artificer.Application.Fishing;
using Artificer.Plugin;
using Artificer.Utils;
using Dalamud.Interface;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.Game.WKS;
using Dalamud.Bindings.ImGui;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Artificer.Windows;

public sealed unsafe partial class FishingHelper : Window, IDisposable
{
    private readonly global::Artificer.Plugin.Plugin _plugin;
    private readonly FishingStateReader _state = new();
    private CosmicFishingMission? _mission;
    private FishingSpotInfo? _spot;
    private uint _lastSpotId;
    private bool _justEnteredSpot;
    private bool ShouldOpen { get; set; }

    public FishingHelper(global::Artificer.Plugin.Plugin plugin) : base("Fishing Helper###ArtificerFishingHelper")
    {
        _plugin = plugin;
        RespectCloseHotkey = false;
        DisableWindowSounds = true;
        ShowCloseButton = false;
        IsOpen = true;
        Flags = ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new(UIConstants.FishingHelperWidth, -1),
            MaximumSize = new(UIConstants.FishingHelperWidth, 10000),
        };
        TitleBarButtons =
        [
            new()
            {
                Icon = FontAwesomeIcon.Cog,
                IconOffset = new(2, 1),
                Click = _ => _plugin.OpenSettingsTab("Fishing"),
                ShowTooltip = () => ImGuiUtils.Tooltip("Open Settings"),
            },
        ];
        _plugin.WindowSystem.AddWindow(this);
    }

    public override void Update()
    {
        base.Update();
        ShouldOpen = CalculateShouldOpen();
    }

    public override bool DrawConditions() => ShouldOpen;

    private bool CalculateShouldOpen()
    {
        var config = _plugin.Configuration;
        if (!config.EnableCosmicFishingHelper && !config.EnableFishingSpotHelper)
            return false;
        if (Service.Objects.LocalPlayer is not { } player || player.ClassJob.RowId != 18) // FSH
            return false;

        _mission = null;
        if (config.EnableCosmicFishingHelper)
        {
            var wks = WKSManager.Instance();
            if (wks != null && wks->IsLoaded && wks->State.CurrentMission.MissionUnitRowId is var missionId and not 0)
                _mission = CosmicFishingMissions.Resolve(missionId);
        }

        _spot = config.EnableFishingSpotHelper
            ? FishingSpots.Current((ushort)Service.ClientState.TerritoryType, player.Position.X, player.Position.Z)
            : null;
        var spotId = _spot?.RowId ?? 0;
        _justEnteredSpot = spotId != 0 && spotId != _lastSpotId;
        _lastSpotId = spotId;

        if (_mission == null && _spot == null)
            return false;

        _state.Update(spotId, TrackedPredators());
        return true;
    }

    private IEnumerable<uint> TrackedPredators()
    {
        IEnumerable<uint> fish = _mission?.Fish.Select(f => f.ItemId) ?? [];
        if (_spot != null)
            fish = fish.Concat(_spot.FishItemIds);
        foreach (var id in fish.Distinct())
            if (FishCatchData.Entries.TryGetValue(id, out var info) && info.Predators is { } preds)
                foreach (var (predId, _) in preds)
                    yield return predId;
    }

    public override void PreDraw()  { base.PreDraw(); Theme.Push(); }
    public override void PostDraw() { Theme.Pop(); base.PostDraw(); }

    public void Dispose() => _plugin.WindowSystem.RemoveWindow(this);
}
