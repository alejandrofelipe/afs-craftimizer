using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using Artificer.Application.Fishing;
using Artificer.Plugin;
using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace Artificer.Utils;

/// <summary>
/// While on Fisher, adds a native marker for every undiscovered fishing spot of the territory shown on the
/// main map. Hooks <c>AgentMap.CreateMapMarkers</c>, which rebuilds the marker list, so markers are appended
/// after the original on every call and never duplicate.
/// </summary>
public sealed unsafe class FishingMapMarkers : IDisposable
{
    private const uint FisherClassJobId = 18;
    private const uint MarkerIconId = 60465;

    // byte, não bool: bool gerenciado usa marshaling Win32 BOOL (4 bytes) e pode ler lixo dos bits altos.
    private delegate void CreateMapMarkersDelegate(AgentMap* agent, byte omitAetherytes);

    private readonly global::Artificer.Plugin.Plugin _plugin;
    private readonly Hook<CreateMapMarkersDelegate>? _hook;
    // Texto do marcador (UTF-8, null-terminated) por spot, alocado uma vez. O jogo guarda o ponteiro cru
    // (MapMarkerBase.Subtext) até reconstruir o mapa, então os buffers NUNCA são liberados — nem no Dispose —
    // para não deixar ponteiro pendurado após unload/reload. Custo: poucos KB, limitado pela sheet.
    private static readonly Dictionary<uint, nint> Texts = [];

    public FishingMapMarkers(global::Artificer.Plugin.Plugin plugin)
    {
        _plugin = plugin;
        try
        {
            _hook = Service.GameInteropProvider.HookFromAddress<CreateMapMarkersDelegate>(
                (nint)AgentMap.MemberFunctionPointers.CreateMapMarkers, Detour);
            _hook.Enable();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "[FishingMapMarkers] Could not hook AgentMap.CreateMapMarkers — undiscovered spot markers disabled");
        }
    }

    private void Detour(AgentMap* agent, byte omitAetherytes)
    {
        _hook!.Original(agent, omitAetherytes);
        try
        {
            AddUndiscoveredSpots(agent);
        }
        catch (Exception e)
        {
            Log.Error(e, "Failed to add undiscovered fishing spot markers");
        }
    }

    private void AddUndiscoveredSpots(AgentMap* agent)
    {
        if (!_plugin.Configuration.ShowUndiscoveredFishingSpotsOnMap)
            return;
        if (Service.Objects.LocalPlayer is not { } player || player.ClassJob.RowId != FisherClassJobId)
            return;
        var playerState = PlayerState.Instance();
        if (playerState == null || !playerState->IsLoaded)
            return;

        // As coordenadas dos spots usam o mapa padrão do território; outro mapa exibido (sub-mapa, região)
        // tem outra escala/offset e deslocaria os ícones.
        var territoryId = agent->SelectedTerritoryId;
        if (LuminaSheets.TerritoryTypeSheet.GetRowOrDefault(territoryId) is not { } territory
            || territory.Map.RowId != agent->SelectedMapId)
            return;

        var (spots, offsetX, offsetZ, sizeFactor) = FishingSpots.Positioned((ushort)territoryId);
        if (spots.Count == 0 || sizeFactor == 0)
            return;

        // Defensivo: o Original reconstrói a lista (validado: 2 chamadas por abertura sem duplicar), mas se algum
        // caminho não resetar, nossos ponteiros de texto (fixos por spot) já estariam no mapa — não re-adicionar.
        var existing = new HashSet<nint>();
        foreach (ref readonly var marker in agent->MapMarkers[..agent->MapMarkerCount])
            existing.Add((nint)marker.MapMarker.Subtext.Value);

        var unlocked = playerState->UnlockedFishingSpots;
        foreach (var spot in spots)
        {
            if (!FishingLogFilter.IsUndiscovered(unlocked, spot.RowId))
                continue;
            var text = Text(spot);
            if (existing.Contains(text))
                continue;
            var world = new Vector3(
                FishingSpotLocator.MarkerToWorld(spot.X, offsetX, sizeFactor),
                0,
                FishingSpotLocator.MarkerToWorld(spot.Z, offsetZ, sizeFactor));
            agent->AddMapMarker(world, MarkerIconId, 0, (byte*)text, 3, 0);
        }
    }

    private static nint Text(FishingSpotInfo spot)
    {
        if (!Texts.TryGetValue(spot.RowId, out var text))
            Texts[spot.RowId] = text = Marshal.StringToCoTaskMemUTF8($"{spot.Name} (undiscovered)");
        return text;
    }

    public void Dispose() => _hook?.Dispose();
}
