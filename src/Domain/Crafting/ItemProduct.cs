using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

public sealed record ItemProduct(ItemStack Stack) : Product(Stack.Type.Icon, Stack.Type.Description, Stack.Amount)
{
    public override bool FitsIn(Inventory inventory) => inventory.HasSpaceFor(Stack);

    public override bool DeliverTo(Inventory inventory) => inventory.Add(Stack);
}
