using System.Collections.Generic;
using Artificer.Plugin;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace Artificer.Application.Fishing;

// Main/framework thread only (estado mutável não é thread-safe).
public sealed unsafe class FishingStateReader
{
    private static HashSet<uint>? _intuitionStatusIds;

    private readonly Dictionary<uint, int> _baseline = new();
    private readonly Dictionary<uint, int> _current = new();
    private readonly List<uint> _tracked = [];
    private uint _lastNonZeroSpotId;

    public uint EquippedBait { get; private set; }
    public bool IntuitionActive { get; private set; }

    // Isca é NQ; exclui equipado/armory.
    public int GetItemCount(uint itemId)
    {
        var inv = InventoryManager.Instance();
        return inv == null ? 0 : inv->GetInventoryItemCount(itemId, false, false, false);
    }

    // Peixes podem ser NQ ou HQ; soma ambos, exclui equipado/armory.
    public int GetFishCount(uint itemId)
    {
        var inv = InventoryManager.Instance();
        return inv == null
            ? 0
            : inv->GetInventoryItemCount(itemId, false, false, false) + inv->GetInventoryItemCount(itemId, true, false, false);
    }

    public void Update(uint spotId, IEnumerable<uint> trackedPredatorIds)
    {
        var player = PlayerState.Instance();
        if (player != null && player->IsLoaded)
            EquippedBait = player->FishingBait;

        var intuition = IntuitionActive;
        if (Service.Objects.LocalPlayer is { } lp)
        {
            intuition = false;
            var ids = _intuitionStatusIds ??= ResolveIntuitionStatusIds();
            if (ids.Count > 0)
            {
                foreach (var s in lp.StatusList)
                {
                    if (ids.Contains(s.StatusId))
                    {
                        intuition = true;
                        break;
                    }
                }
            }
        }

        // Reset só ao trocar para OUTRO ponto não-zero ou quando Intuition alterna;
        // transições de/para o ponto 0 (borda do raio) não resetam.
        var reset = intuition != IntuitionActive;
        if (spotId != 0)
        {
            if (_lastNonZeroSpotId != 0 && spotId != _lastNonZeroSpotId)
                reset = true;
            _lastNonZeroSpotId = spotId;
        }
        IntuitionActive = intuition;

        _tracked.Clear();
        foreach (var id in trackedPredatorIds)
            _tracked.Add(id);

        // Poucos ids: relê todo frame (o inventário pode atualizar depois do contador de capturas).
        _current.Clear();
        foreach (var id in _tracked)
            _current[id] = GetFishCount(id);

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

    private static HashSet<uint> ResolveIntuitionStatusIds()
    {
        var ids = new HashSet<uint>();
        foreach (var s in LuminaSheets.StatusSheetEnglish)
            if (s.Name.ExtractText() == "Fisher's Intuition")
                ids.Add(s.RowId);
        return ids;
    }
}
