using Artificer.Application.Fishing;
using Artificer.Plugin;
using Artificer.Utils;
using Dalamud.Interface;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.WKS;
using Dalamud.Bindings.ImGui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Artificer.Windows;

public sealed unsafe partial class FishingHelper : Window, IDisposable
{
    private readonly global::Artificer.Plugin.Plugin _plugin;
    private readonly FishingStateReader _state = new();
    private readonly FishingSpotTracker _spotTracker = new();
    private CosmicFishingMission? _mission;
    private FishingSpotInfo? _spot;
    private bool _spotIsGuess; // spot vindo do palpite por posição (antes do 1º cast), não da mensagem de cast
    private uint _lastNonZeroSpotId;
    private ushort _lastMissionId;
    private bool _autoOpenPending; // latch: aberto em Draw (missão/parada de oceano) até a lista ser realmente desenhada
    private readonly FishAutoOpen _autoOpen = new(); // headers de missão/azuis pendentes de abrir (sobrevive ao Hide caught)
    private uint _cacheSpotId;
    private ushort _cacheMissionId;
    private SpotFishEntry[] _spotFish = [];
    private uint _copiedBaitId;
    private double _copiedBaitAt = double.MinValue;
    private uint[] _trackedPredators = [];
    private bool ShouldOpen { get; set; }

    private sealed record SpotFishEntry(uint Id, string Name, ushort Icon, string Label, bool IsMission, bool IsBlue = false);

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
        if (!config.EnableCosmicFishingHelper && !config.EnableFishingSpotHelper && !config.EnableOceanFishingHelper)
            return false;
        if (Service.Objects.LocalPlayer is not { } player || player.ClassJob.RowId != 18) // FSH
            return false;

        // Na viagem de Ocean Fishing o modo Ocean substitui missão e ponto (pontos de oceano não entram na v2).
        if (UpdateOceanMode(config))
            return true;

        _mission = null;
        ushort activeMissionId = 0;
        if (config.EnableCosmicFishingHelper)
        {
            var wks = WKSManager.Instance();
            if (wks != null && wks->IsLoaded && wks->State.CurrentMission.MissionUnitRowId is var missionId and not 0)
            {
                _mission = CosmicFishingMissions.Resolve(missionId);
                if (_mission != null)
                    activeMissionId = missionId;
            }
        }

        // Pescando: spot confirmado pelo cast (LogMessage). Antes de lançar, com CanFish: palpite (FishingSpotChooser).
        _spot = null;
        _spotIsGuess = false;
        if (config.EnableFishingSpotHelper)
        {
            var territory = (ushort)Service.ClientState.TerritoryType;
            var castSpot = _spotTracker.Current(territory);
            var (fishing, canFish) = ReadFishingState();
            var pos = player.Position;
            (_spot, _spotIsGuess) = FishingSpotChooser.Choose(fishing, canFish, castSpot, _spotTracker.CastPosition,
                new Vector2(pos.X, pos.Z), () => FishingSpots.Nearest(territory, pos.X, pos.Z));
        }
        var spotId = _spot?.RowId ?? 0;

        if (_mission == null && _spot == null)
            return false;

        // Latch do auto-open: só troca para OUTRO spot não-zero ou nova missão; transições de/para 0 não disparam
        // (sem reabrir headers fechados pelo usuário ao guardar a vara e voltar a pescar no mesmo ponto).
        if (spotId != 0)
        {
            if (spotId != _lastNonZeroSpotId)
                _autoOpenPending = true;
            _lastNonZeroSpotId = spotId;
        }
        if (activeMissionId != 0)
        {
            if (activeMissionId != _lastMissionId)
                _autoOpenPending = true;
            _lastMissionId = activeMissionId;
        }

        if (spotId != _cacheSpotId || activeMissionId != _cacheMissionId)
            RebuildCaches(spotId, activeMissionId);

        _state.Update(spotId, _trackedPredators);
        return true;
    }

    // CanFish acende na beira d'água mesmo sem lançar (validado in-game: State=None, CanFish=True).
    private static (bool Fishing, bool CanFish) ReadFishingState()
    {
        var framework = EventFramework.Instance();
        var handler = framework == null ? null : framework->EventHandlerModule.FishingEventHandler;
        if (handler == null)
            return (false, false);
        return (handler->State != FishingState.None, handler->CanFish);
    }

    // Recalculado só quando (spot, missão) muda: lista ordenada de peixes do spot e predadores rastreados.
    private void RebuildCaches(uint spotId, ushort missionId)
    {
        _cacheSpotId = spotId;
        _cacheMissionId = missionId;

        var missionIds = _mission?.Fish.Select(f => f.ItemId).ToHashSet() ?? [];
        _spotFish = _spot is { } spot
            ? spot.FishItemIds
                .OrderBy(id => missionIds.Contains(id) ? 0 : 1) // OrderBy é estável
                .Select(id => MakeEntry(id, spot.RowId, missionIds.Contains(id)))
                .ToArray()
            : [];

        IEnumerable<uint> fish = _mission?.Fish.Select(f => f.ItemId) ?? [];
        if (_spot != null)
            fish = fish.Concat(_spot.FishItemIds);
        _trackedPredators = TrackedPredators(fish);
    }

    private static SpotFishEntry MakeEntry(uint id, uint spotRowId, bool isMission, bool isBlue = false)
    {
        var name = ItemName(id);
        var icon = LuminaSheets.ItemSheet.GetRowOrDefault(id)?.Icon ?? 0;
        return new SpotFishEntry(id, name, icon, $"{name}##fish{spotRowId}_{id}", isMission, isBlue);
    }

    private static uint[] TrackedPredators(IEnumerable<uint> fish)
        => fish.Distinct()
            .SelectMany(id => FishCatchData.Entries.TryGetValue(id, out var info) && info.Predators is { } preds
                ? preds.Select(p => p.FishId)
                : [])
            .Distinct()
            .ToArray();

    public override void PreDraw()  { base.PreDraw(); Theme.Push(); }
    public override void PostDraw() { Theme.Pop(); base.PostDraw(); }

    public void Dispose()
    {
        _spotTracker.Dispose();
        _plugin.WindowSystem.RemoveWindow(this);
    }
}
