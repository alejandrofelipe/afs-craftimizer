using System.Collections.Generic;
using Artificer.Plugin;
using Artificer.Utils;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace Artificer.Application.Fishing;

// Main/framework thread only (estado mutável não é thread-safe).
public sealed unsafe class FishingStateReader
{
    // Status "Fisher's Intuition" no sheet (7.5); usado só se a busca por nome falhar.
    private const uint FallbackIntuitionStatusId = 568;
    private static HashSet<uint>? _intuitionStatusIds;

    // Acumula só aumentos de inventário: mooch/venda/turn-in (quedas) não desfazem capturas.
    private readonly PredatorCatchCounter _counter = new();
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

        if (reset)
            _counter.Reset();

        // Sem InventoryManager (ex.: carregamento) não observa: evita falsos aumentos de 0 → N.
        if (InventoryManager.Instance() == null)
            return;

        // Poucos ids: relê todo frame (o inventário pode atualizar depois do contador de capturas).
        foreach (var id in trackedPredatorIds)
            _counter.Observe(id, GetFishCount(id));
    }

    public PredatorStatus[] GetPredatorProgress((uint FishId, int Count)[] required)
        => PredatorProgress.Compute(_counter.Caught, required);

    private static HashSet<uint> ResolveIntuitionStatusIds()
    {
        var ids = new HashSet<uint>();
        foreach (var s in LuminaSheets.StatusSheetEnglish)
            if (s.Name.ExtractText() == "Fisher's Intuition")
                ids.Add(s.RowId);
        // Resolvido uma única vez (cache estático), então o aviso sai uma vez.
        if (ids.Count == 0)
        {
            Log.Warning($"[FishingStateReader] Status \"Fisher's Intuition\" not found by name; falling back to status id {FallbackIntuitionStatusId}.");
            ids.Add(FallbackIntuitionStatusId);
        }
        return ids;
    }
}
