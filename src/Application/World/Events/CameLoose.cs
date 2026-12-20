using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something starts to move, or its shape changed while it moves.</summary>
public sealed record CameLoose(EntityId Entity, BodyModel Body, BodyMotion Motion);
