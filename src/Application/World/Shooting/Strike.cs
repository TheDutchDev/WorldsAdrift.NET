using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>Where a projectile hit something.</summary>
public sealed record Strike(WorldEntity Target, WorldPosition Place);
