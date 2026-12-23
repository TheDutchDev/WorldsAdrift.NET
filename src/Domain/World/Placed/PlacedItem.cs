using System.Numerics;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Domain.World.Placed;

/// <summary>An item that stands somewhere, with what is in it.</summary>
public sealed record PlacedItem(ItemStack Item, WorldPosition Position, Quaternion Rotation, IReadOnlyList<Item> Contents)
{
    /// <summary>The characters that may use it, for something that is not for everyone.</summary>
    public IReadOnlyList<CharacterUid> Members { get; init; } = [];

    /// <summary>How much damage it has. Only for a shipyard.</summary>
    public int Damage { get; init; }

    /// <summary>Only for a tower.</summary>
    public Claim? Claim { get; init; }

    public PlacedEntity ToEntity(EntityId id) => Item.Type.Placement?.Kind switch
    {
        PlacementKind.Campfire => new CampfireEntity(id, this),
        PlacementKind.Storage => new StorageEntity(id, this),
        PlacementKind.CraftingStation => new CraftingStationEntity(id, this),
        PlacementKind.Shipyard => new ShipyardEntity(id, this),
        PlacementKind.Tower => new TowerEntity(id, this),
        _ => throw new InvalidOperationException($"'{Item.Type.Id}' cannot be placed."),
    };
}
