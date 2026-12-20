using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>The client repeats the full list for an entity every time its interest changes.</summary>
public sealed record ComponentsWanted(ClientId Client, EntityId Entity, IReadOnlyList<ComponentId> Components);
