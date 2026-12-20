using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player stopped using something.</summary>
public sealed record PlaceVacated(PlayerSession Session, WorldEntity Place);
