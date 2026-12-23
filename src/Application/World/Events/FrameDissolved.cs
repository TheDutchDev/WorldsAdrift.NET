using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Nothing is left of a frame that a player takes apart.</summary>
public sealed record FrameDissolved(PlayerSession Session, ShipEntity Ship);
