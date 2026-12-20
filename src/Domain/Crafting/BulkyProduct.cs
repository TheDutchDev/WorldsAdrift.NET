using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Something that is too big for an inventory. It appears at the place where it is built.</summary>
public abstract record BulkyProduct(string Icon, string Description) : Product(Icon, Description, Amount: 1)
{
    public override bool FitsIn(Inventory inventory) => true;

    public override bool DeliverTo(Inventory inventory) => true;
}
