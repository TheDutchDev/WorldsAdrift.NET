using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Domain.World.Placed;

/// <summary>Something a player put down. The salvage tool turns it back into an item when nobody needs it.</summary>
public abstract class PlacedEntity(EntityId id, PlacedItem origin)
    : WorldEntity(id, new Prefab(origin.Item.Type.Placement!.Prefab), origin.Position, origin.Rotation), IOccupiable, ISalvageable
{
    public ItemStack Item { get; } = origin.Item;

    public PlayerEntity? User { get; set; }

    public virtual ItemStack? Yield => IsInUse ? null : Item;

    protected virtual bool IsInUse => User is not null;

    public virtual bool IsFreeFor(PlayerEntity player) => User is null;

    public bool Salvage() => false;

    /// <summary>What has to be remembered to put it back later.</summary>
    public virtual PlacedItem ToPlacedItem() => new(Item, Position, Rotation, Contents: []);
}
