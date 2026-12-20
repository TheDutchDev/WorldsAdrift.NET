using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player hit something with the salvage tool.</summary>
public sealed record EntityShot(PlayerSession Session, WorldEntity Target, WorldPosition Point);
