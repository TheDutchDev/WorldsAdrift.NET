using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>Everything a client receives about an entity when it appears.</summary>
/// <param name="Entity">The entity that appears.</param>
/// <param name="Prefab">What it looks like to the receiving client.</param>
/// <param name="Components">All its components.</param>
/// <param name="Authority">The components the receiving client may change.</param>
public sealed record EntitySnapshot(
    EntityId Entity, Prefab Prefab, IReadOnlyList<ComponentPayload> Components, IReadOnlyList<ComponentId> Authority);
