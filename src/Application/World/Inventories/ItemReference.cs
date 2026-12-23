using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Inventories;

/// <summary>Points to an item within reach of a player.</summary>
/// <param name="Owner">The player, or the container that is open.</param>
/// <param name="ItemId">Which of its items.</param>
public readonly record struct ItemReference(EntityId Owner, int ItemId);
