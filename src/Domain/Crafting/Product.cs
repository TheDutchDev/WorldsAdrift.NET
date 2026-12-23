using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>What crafting results in.</summary>
public abstract record Product(string Icon, string Description, int Amount)
{
    /// <summary>The item, or the category of items, that gives this part of it a colour. Null when it cannot have one.</summary>
    public virtual string? DyeFor(Requirement requirement) => null;

    public abstract bool FitsIn(Inventory inventory, IReadOnlyList<ItemStack> materials);

    /// <summary>Returns false when it does not fit.</summary>
    public abstract bool DeliverTo(Inventory inventory, IReadOnlyList<ItemStack> materials);
}
