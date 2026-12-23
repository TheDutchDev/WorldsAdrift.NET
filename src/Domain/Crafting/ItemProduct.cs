using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

public sealed record ItemProduct(ItemStack Stack) : Product(Stack.Type.Icon, Stack.Type.Description, Stack.Amount)
{
    private bool IsGarment => Stack.Type.Slot is WearableSlot.Head or WearableSlot.Body or WearableSlot.Feet;

    public override string? DyeFor(Requirement requirement) => IsGarment ? Dye.Pigment : null;

    public override bool FitsIn(Inventory inventory, IReadOnlyList<ItemStack> materials) => inventory.HasSpaceFor(MadeFrom(materials));

    public override bool DeliverTo(Inventory inventory, IReadOnlyList<ItemStack> materials) => inventory.Add(MadeFrom(materials));

    /// <summary>Paint and cloth get the colour of the pigment in them.</summary>
    private ItemStack MadeFrom(IReadOnlyList<ItemStack> materials) => IsGarment
        ? Dye.ColourGarment(Stack, materials)
        : materials.Where(material => material.Type.Category == Dye.Pigment).Aggregate(Stack, Dye.Colour);
}
