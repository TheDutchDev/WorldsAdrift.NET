using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something that does not move appeared, or got another shape.</summary>
public sealed record ObstacleChanged(WorldEntity Entity, BodyModel Body);
