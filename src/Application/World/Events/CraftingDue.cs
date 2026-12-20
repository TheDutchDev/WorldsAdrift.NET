using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>The time a player's schematic takes has passed.</summary>
public sealed record CraftingDue(ClientId Client, EntityId Player);
