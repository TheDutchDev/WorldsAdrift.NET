using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Events;

/// <summary>The time of something special that a ship did is over.</summary>
public sealed record ShipEffectEnded(ShipEntity Ship, ShipEffect Effect);
