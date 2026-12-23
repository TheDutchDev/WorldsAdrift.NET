using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Ships;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class BlueprintLineTests
{
    private const int Poor = 1;
    private const int Fitting = 2;
    private const int Good = 3;

    private readonly Inventory _inventory = new(
        InventoryGrid.Personal,
        [
            new Item(Poor, Iron(amount: 40, quality: 2), new GridPosition(0, 5)),
            new Item(Fitting, Iron(amount: 10, quality: 3), new GridPosition(3, 5)),
            new Item(Good, Iron(amount: 40, quality: 7), new GridPosition(6, 5)),
        ]);

    private readonly BlueprintLine _line = new(
        FrameRecipe.For(new ShipFrame("Boat", new FakeHullCatalog().StandardDesigns[0].Hull, [])), parts: [0, 1], [Iron(amount: 34, quality: 3)]);

    [Fact]
    public void Worse_material_is_refused()
    {
        Assert.False(_line.Add(Poor, slot: 0, _inventory));
        Assert.Equal(BlueprintFault.MissingMaterials, _line.Fault);
    }

    [Fact]
    public void Better_material_counts_for_more()
    {
        Assert.True(_line.Add(Fitting, slot: 0, _inventory));
        Assert.Equal(10, _line.AmountIn(0));

        Assert.True(_line.Add(Good, slot: 0, _inventory));
        Assert.Equal(34, _line.AmountIn(0));
        Assert.Equal(20, _inventory.Find(Good)!.Stack.Amount); // 24 were missing, and each counts for 1.2.
        Assert.Null(_line.Fault);
        Assert.Equal((15, 3), (_line.MaterialsOfOne[0].Amount, _line.MaterialsOfOne[0].Quality));
    }

    [Fact]
    public void What_is_not_built_has_to_be_emptied()
    {
        _line.Add(Fitting, slot: 0, _inventory);

        _line.SetEnabled(false);
        Assert.Equal(BlueprintFault.UnneededMaterials, _line.Fault);

        Assert.True(_line.Return(slot: 0, _inventory));
        Assert.Null(_line.Fault);
    }

    private static ItemStack Iron(int amount, int quality) => new ItemStack(TestItems.Iron, amount) with { Quality = quality };
}
