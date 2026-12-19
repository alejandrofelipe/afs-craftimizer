using System;
using System.Numerics;
using Artificer.Plugin;
using Dalamud.Game.Chat;

namespace Artificer.Application.Fishing;

/// <summary>
/// Current fishing spot, taken from the cast log message ("You cast your line at &lt;PlaceName&gt;.") — the
/// same source AutoHook uses. The game exposes no "current spot" field and the sheet radius is only the map
/// circle, so the spot is known from the first cast on. Cleared when the territory changes.
/// </summary>
public sealed class FishingSpotTracker : IDisposable
{
    // LogMessage 1110 = "You cast your line at <PlaceName>." — param 0 is the PlaceName row id (AutoHook: LogMessageIds.CastLine).
    private const uint CastLineLogMessageId = 1110;

    private ushort _territory;
    private FishingSpotInfo? _spot;

    /// <summary>World X/Z where the last cast happened (null before the first cast in this territory).</summary>
    public Vector2? CastPosition { get; private set; }

    public FishingSpotTracker() => Service.ChatGui.LogMessage += OnLogMessage;

    /// <summary>Spot confirmed by the last cast in <paramref name="territoryId"/>; null if none yet.</summary>
    public FishingSpotInfo? Current(ushort territoryId)
    {
        if (territoryId != _territory)
        {
            _territory = territoryId;
            _spot = null;
            CastPosition = null;
        }
        return _spot;
    }

    private void OnLogMessage(ILogMessage message)
    {
        if (message.LogMessageId != CastLineLogMessageId)
            return;
        _territory = (ushort)Service.ClientState.TerritoryType;
        CastPosition = Service.Objects.LocalPlayer is { } player ? new Vector2(player.Position.X, player.Position.Z) : null;
        // Buraco não descoberto/PlaceName inválido → sem spot (não mantém o anterior, que seria outro ponto).
        _spot = message.TryGetIntParameter(0, out var placeNameId) && placeNameId > 0
            ? FishingSpots.ByPlaceName(_territory, (uint)placeNameId)
            : null;
    }

    public void Dispose() => Service.ChatGui.LogMessage -= OnLogMessage;
}
