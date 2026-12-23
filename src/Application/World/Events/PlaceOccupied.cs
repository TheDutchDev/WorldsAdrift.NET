using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player began to use something that only one player at a time can use.</summary>
public sealed record PlaceOccupied(PlayerSession Session, WorldEntity Place, Purpose Purpose);
