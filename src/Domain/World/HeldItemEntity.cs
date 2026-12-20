using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World;

/// <summary>What others see of an item in someone's hand. The item itself stays in the inventory.</summary>
public sealed class HeldItemEntity(EntityId id, Prefab prefab, PlayerEntity holder, Item item, int hotBarSlot)
    : WorldEntity(id, prefab, holder.Position)
{
    public PlayerEntity Holder { get; } = holder;

    public Item Item { get; } = item;

    public int HotBarSlot { get; } = hotBarSlot;

    public override WorldEntity Anchor => Holder;

    public override bool IsControlledBy(PlayerEntity player) => player == Holder;
}
