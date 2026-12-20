using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using static WorldsAdrift.Unit.Items.TestItems;

namespace WorldsAdrift.Unit.Crafting;

public sealed class WorkbenchTests
{
    private const int Body = 0;
    private const int Handle = 1;

    private static readonly Schematic Hammer = new("hammer", "Hammer", "tools", TimeSpan.FromSeconds(3), new ItemProduct(new ItemStack(Torch)),
        [new Requirement("Body", "Metal", 30, "iron"), new Requirement("Handle", "oak", 10, "oak")]);

    private readonly Inventory _inventory = new();
    private readonly Workbench _workbench;

    public WorkbenchTests()
    {
        _workbench = new Workbench(_inventory);
        _workbench.Select(Hammer);
    }

    [Fact]
    public void A_slot_takes_only_what_the_schematic_needs()
    {
        int iron = Add(Iron, 50);

        Assert.True(_workbench.AddMaterial(iron, Body));

        Assert.Equal(30, _workbench.Materials[Body]!.Amount);
        Assert.Equal(20, AmountOf(Iron));
        Assert.False(_workbench.AddMaterial(iron, Body));
        Assert.Equal(20, AmountOf(Iron));
    }

    [Fact]
    public void A_slot_can_be_filled_in_parts_but_not_with_mixed_materials()
    {
        int iron = Add(Iron, 20);
        int tin = Add(Tin, 50);

        Assert.True(_workbench.AddMaterial(iron, Body));
        Assert.False(_workbench.AddMaterial(tin, Body));
        Assert.True(_workbench.AddMaterial(Add(Iron, 20), Body));

        Assert.Equal(30, _workbench.Materials[Body]!.Amount);
    }

    [Theory]
    [InlineData(Handle)]
    [InlineData(-1)]
    [InlineData(2)]
    public void Iron_fits_no_wooden_or_missing_slot(int slot)
    {
        int iron = Add(Iron, 50);

        Assert.False(_workbench.AddMaterial(iron, slot));

        Assert.True(_workbench.IsEmpty);
        Assert.Equal(50, AmountOf(Iron));
    }

    [Fact]
    public void Choosing_another_schematic_returns_the_materials()
    {
        _workbench.AddMaterial(Add(Iron, 50), Body);

        Assert.True(_workbench.Select(null));

        Assert.Equal(50, AmountOf(Iron));
        Assert.Empty(_workbench.Materials);
    }

    [Fact]
    public void Crafting_needs_all_materials()
    {
        Assert.False(_workbench.Start());
        _workbench.AddMaterial(Add(Iron, 30), Body);
        Assert.False(_workbench.Start());
        _workbench.AddMaterial(Add(Oak, 9), Handle);
        Assert.False(_workbench.Start());
    }

    [Fact]
    public void Finished_crafting_turns_the_materials_into_the_product()
    {
        Fill();

        Assert.True(_workbench.Start());
        Assert.Equal(0, AmountOf(Torch));
        Assert.Equal(40, _workbench.Finish()!.Sum(material => material.Amount));

        Assert.Equal((0, 0, 1), (AmountOf(Iron), AmountOf(Oak), AmountOf(Torch)));
        Assert.True(_workbench.IsEmpty);
        Assert.False(_workbench.IsCrafting);
        Assert.Null(_workbench.Finish());
    }

    [Fact]
    public void Nothing_changes_on_the_workbench_while_crafting()
    {
        Fill();
        int iron = Add(Iron, 10);
        _workbench.Start();

        Assert.False(_workbench.Start());
        Assert.False(_workbench.Select(null));
        Assert.False(_workbench.AddMaterial(iron, Body));
        Assert.False(_workbench.ReturnMaterial(Body));
        Assert.False(_workbench.ReturnAll());
    }

    [Fact]
    public void Leaving_while_crafting_returns_the_materials()
    {
        Fill();
        _workbench.Start();

        _workbench.Abandon();

        Assert.Equal((30, 10, 0), (AmountOf(Iron), AmountOf(Oak), AmountOf(Torch)));
    }

    [Fact]
    public void Crafting_does_not_start_without_space_for_the_product()
    {
        Fill();
        while (_inventory.Add(new ItemStack(Torch)))
        {
        }

        Assert.False(_workbench.Start());
    }

    private void Fill()
    {
        Assert.True(_workbench.AddMaterial(Add(Iron, 30), Body));
        Assert.True(_workbench.AddMaterial(Add(Oak, 10), Handle));
    }

    private int Add(ItemType type, int amount)
    {
        Assert.True(_inventory.Add(new ItemStack(type, amount)));
        return _inventory.Items.Last(item => item.Stack.Type == type).Id;
    }

    private int AmountOf(ItemType type) => _inventory.Items.Where(item => item.Stack.Type == type).Sum(item => item.Stack.Amount);
}
