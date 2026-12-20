using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player asks a shipyard to take the docked ship apart.</summary>
public sealed record ShipReclaimed(PlayerSession Session, WorldEntity Shipyard);
