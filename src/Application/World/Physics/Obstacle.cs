using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Physics;

/// <summary>The first thing on a line.</summary>
/// <param name="Entity">What it is, or null for the ground.</param>
/// <param name="Place">Where the line reaches it.</param>
public sealed record Obstacle(EntityId? Entity, WorldPosition Place);
