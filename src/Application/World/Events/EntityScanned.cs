using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player pointed the scanner at something.</summary>
public sealed record EntityScanned(PlayerSession Session, WorldEntity Target, WorldPosition Point);
