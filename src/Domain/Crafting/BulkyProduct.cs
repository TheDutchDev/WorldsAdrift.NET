using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Something that is too big for an inventory. It appears at the place where it is built.</summary>
public abstract record BulkyProduct(string Icon, string Description) : Product(Icon, Description, Amount: 1)
{
    /// <summary>The paint that covers it.</summary>
    protected abstract string Paint { get; }

    /// <summary>Only wood and metal can be painted.</summary>
    public override string? DyeFor(Requirement requirement) =>
        requirement.Asks(ItemType.Metal) || requirement.Asks(ItemType.Wood) ? Paint : null;

    public override bool FitsIn(Inventory inventory, IReadOnlyList<ItemStack> materials) => true;

    public override bool DeliverTo(Inventory inventory, IReadOnlyList<ItemStack> materials) => true;
}
