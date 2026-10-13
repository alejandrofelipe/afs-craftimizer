using System.Collections.Generic;
using System.Linq;
using Artificer.Plugin;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace Artificer.Application.Fishing;

public sealed unsafe class FishingStateReader
{
    private static uint? _intuitionStatusId;

    private readonly Dictionary<uint, int> _baseline = new();
    private readonly Dictionary<uint, int> _current = new();
    private uint _spotId;
    private uint _lastFishCaught = uint.MaxValue;

    public uint EquippedBait { get; private set; }
    public bool IntuitionActive { get; private set; }

    public int GetItemCount(uint itemId)
    {
        var inv = InventoryManager.Instance();
        return inv == null ? 0 : inv->GetInventoryItemCount(itemId);
    }

    public void Update(uint spotId, IEnumerable<uint> trackedPredatorIds)
    {
        var player = PlayerState.Instance();
        EquippedBait = player == null ? 0 : player->FishingBait;
        var caught = player == null ? 0u : player->NumFishCaught;

        var intuitionId = _intuitionStatusId ??= ResolveIntuitionStatusId();
        var intuition = intuitionId != 0
            && Service.Objects.LocalPlayer is { } lp
            && lp.StatusList.Any(s => s.StatusId == intuitionId);

        var reset = spotId != _spotId || intuition != IntuitionActive;
        _spotId = spotId;
        IntuitionActive = intuition;

        var tracked = trackedPredatorIds.ToArray();
        if (reset || caught != _lastFishCaught || tracked.Any(id => !_current.ContainsKey(id)))
        {
            _lastFishCaught = caught;
            _current.Clear();
            foreach (var id in tracked)
                _current[id] = GetItemCount(id);
        }

        if (reset)
        {
            _baseline.Clear();
            foreach (var (id, count) in _current)
                _baseline[id] = count;
        }
        else
        {
            foreach (var (id, count) in _current)
                _baseline.TryAdd(id, count);
        }
    }

    public PredatorStatus[] GetPredatorProgress((uint FishId, int Count)[] required)
        => PredatorProgress.Compute(_baseline, _current, required);

    private static uint ResolveIntuitionStatusId()
    {
        foreach (var s in LuminaSheets.StatusSheetEnglish)
            if (s.Name.ExtractText() == "Fisher's Intuition")
                return s.RowId;
        return 0;
    }
}
