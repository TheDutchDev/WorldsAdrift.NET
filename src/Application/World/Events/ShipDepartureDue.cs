using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A while ago, an owner of the ship left the game. If no other owner is there, the ship leaves too.</summary>
public sealed record ShipDepartureDue(ShipEntity Ship);
