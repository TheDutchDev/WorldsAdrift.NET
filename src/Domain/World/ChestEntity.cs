using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World;

/// <summary>A chest with loot. It disappears once it is empty.</summary>
public sealed class ChestEntity(EntityId id, Island island, PrefabSpot spot, Inventory contents)
    : WorldEntity(id, new Prefab(spot.Prefab), spot.Position, spot.Rotation), IContainer
{
    public Island Island { get; } = island;

    public PrefabSpot Spot { get; } = spot;

    public Inventory Contents { get; } = contents;

    public PlayerEntity? User { get; set; }

    public bool IsFreeFor(PlayerEntity player) => User is null;
}
