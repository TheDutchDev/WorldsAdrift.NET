using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something was damaged or repaired.</summary>
/// <param name="Entity">The thing.</param>
/// <param name="Before">How much of it was left before that, from 0 to 1.</param>
public sealed record ConditionChanged(WorldEntity Entity, float Before);
