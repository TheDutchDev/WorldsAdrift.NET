using WorldsAdrift.Domain.Items;
using static WorldsAdrift.Unit.Items.TestItems;

namespace WorldsAdrift.Unit.Items;

public sealed class InventoryTests
{
    private const int LastOfBackpack = 13;
    private const int OnBelt = 15;

    private readonly Inventory _inventory = new();

    [Fact]
    public void A_new_item_gets_the_first_free_place_and_an_id_the_client_does_not_reserve()
    {
        Item first = Add(Iron, 10);
        Item second = Add(Oak, 10);

        Assert.Equal(new GridPosition(0, 0), first.Position);
        Assert.Equal(new GridPosition(3, 0), second.Position);
        Assert.Equal([100, 101], _inventory.Items.Select(item => item.Id));
    }

    [Fact]
    public void Items_never_lie_across_the_belt_separator()
    {
        Item torch = Add(Torch);

        Assert.Equal(new GridPosition(0, OnBelt, IsRotated: true), Place(torch, 0, OnBelt, isRotated: true).Position);
        Assert.False(_inventory.Move(torch.Id, new GridPosition(0, LastOfBackpack)));
        Assert.Equal(new GridPosition(0, LastOfBackpack, IsRotated: true), Place(torch, 0, LastOfBackpack, isRotated: true).Position);
    }

    [Fact]
    public void Every_row_of_the_backpack_can_be_used()
    {
        Item iron = Add(Iron, 10);

        Assert.All(Enumerable.Range(0, LastOfBackpack), row => Assert.Equal(new GridPosition(0, row), Place(iron, 0, row).Position));
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0, 14)]
    public void Unpacking_leaves_the_belt_or_moves_it_up_to_the_backpack(bool withBelt, params int[] rows)
    {
        Add(Iron);
        Place(Add(Oak), 0, OnBelt);

        Assert.Equal(rows, _inventory.Unpack(withBelt).Select(item => item.Position!.Value.Y));
        Assert.Equal(withBelt, _inventory.IsEmpty);
    }

    [Fact]
    public void Added_items_fill_existing_stacks_before_taking_new_places()
    {
        Add(Iron, 70);

        Assert.True(_inventory.Add(new ItemStack(Iron, 50)));

        Assert.Equal([100, 20], _inventory.Items.Select(item => item.Stack.Amount));
    }

    [Fact]
    public void Items_with_different_properties_do_not_stack()
    {
        Add(Iron, 10);

        _inventory.Add(new ItemStack(Iron, 10, new Dictionary<string, string> { ["crafter"] = "Ayla" }));

        Assert.Equal(2, _inventory.Items.Count);
    }

    [Fact]
    public void Nothing_is_added_when_not_everything_fits()
    {
        Assert.False(_inventory.HasSpaceFor(new ItemStack(Iron, 100_000)));
        Assert.False(_inventory.Add(new ItemStack(Iron, 100_000)));

        Assert.Empty(_inventory.Items);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(8, 0)]
    [InlineData(0, 17)]
    [InlineData(0, LastOfBackpack)]
    public void An_item_cannot_leave_the_grid_or_cover_the_separator(int x, int y)
    {
        Item iron = Add(Iron, 10);

        Assert.False(_inventory.Move(iron.Id, new GridPosition(x, y)));

        Assert.Equal(iron, Assert.Single(_inventory.Items));
    }

    [Fact]
    public void An_item_can_move_over_its_own_old_place()
    {
        Item iron = Add(Iron, 10);

        Assert.Equal(new GridPosition(1, 0), Place(iron, 1, 0).Position);
    }

    [Fact]
    public void An_item_cannot_move_onto_another_kind()
    {
        Item iron = Add(Iron, 10);
        Item oak = Add(Oak, 10);

        Assert.False(_inventory.Move(oak.Id, new GridPosition(1, 0)));

        Assert.Equal([iron, oak], _inventory.Items);
    }

    [Fact]
    public void Stacks_of_the_same_kind_join_and_keep_what_does_not_fit()
    {
        Item first = Add(Iron, 60);
        Item second = SplitOff(first, 30);
        _inventory.Add(new ItemStack(Iron, 100));
        Assert.Equal([100, 60], _inventory.Items.Select(item => item.Stack.Amount));

        Assert.True(_inventory.Move(first.Id, second.Position!.Value));

        Assert.Equal(60, _inventory.Find(first.Id)!.Stack.Amount);
        Assert.Equal(100, _inventory.Find(second.Id)!.Stack.Amount);
    }

    [Fact]
    public void A_stack_that_joins_another_completely_disappears()
    {
        Item first = Add(Iron, 60);
        Item second = SplitOff(first, 20);

        Assert.True(_inventory.Move(second.Id, first.Position!.Value));

        Assert.Equal(60, Assert.Single(_inventory.Items).Stack.Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(60)]
    [InlineData(61)]
    public void A_split_must_leave_something_on_both_sides(int amount)
    {
        Item iron = Add(Iron, 60);

        Assert.False(_inventory.Split(iron.Id, amount, new GridPosition(0, OnBelt)));

        Assert.Equal(iron, Assert.Single(_inventory.Items));
    }

    [Fact]
    public void Clothing_leaves_the_grid_while_worn()
    {
        Item shirt = Add(Shirt);

        Assert.True(_inventory.Wear(shirt.Id));
        Assert.True(_inventory.Find(shirt.Id)!.IsWorn);
        Assert.Equal(new GridPosition(0, 0), Add(Iron, 10).Position);

        Assert.True(_inventory.TakeOff(WearableSlot.Body));
        Assert.Equal(new GridPosition(3, 0), _inventory.Find(shirt.Id)!.Position);
    }

    [Fact]
    public void Other_clothing_for_the_same_place_is_swapped()
    {
        Item shirt = Add(Shirt);
        Item jacket = Add(Jacket);
        _inventory.Wear(shirt.Id);

        Assert.True(_inventory.Wear(jacket.Id));

        Assert.False(_inventory.Find(shirt.Id)!.IsWorn);
        Assert.True(_inventory.Find(jacket.Id)!.IsWorn);
    }

    [Fact]
    public void Only_clothing_can_be_worn_and_only_tools_fit_the_hot_bar()
    {
        Item iron = Add(Iron, 10);

        Assert.False(_inventory.Wear(iron.Id));
        Assert.False(_inventory.AssignToHotBar(iron.Id, 4));
    }

    [Fact]
    public void A_hot_bar_slot_holds_one_item_and_the_gauntlet_keeps_its_slots()
    {
        Item first = Add(Torch);
        Item second = Add(Torch);

        Assert.False(_inventory.AssignToHotBar(first.Id, 3));
        Assert.False(_inventory.AssignToHotBar(first.Id, 8));
        Assert.True(_inventory.AssignToHotBar(first.Id, 4));
        Assert.True(_inventory.AssignToHotBar(second.Id, 4));
        Assert.Equal([null, 4], _inventory.Items.Select(item => item.HotBarSlot));

        Assert.True(_inventory.RemoveFromHotBar(4));
        Assert.All(_inventory.Items, item => Assert.Null(item.HotBarSlot));
    }

    [Fact]
    public void Taking_more_than_a_stack_holds_takes_all_of_it()
    {
        Item iron = Add(Iron, 60);

        Assert.Equal(40, _inventory.Take(iron.Id, 40)!.Amount);
        Assert.Equal(20, _inventory.Take(iron.Id, 40)!.Amount);
        Assert.Null(_inventory.Take(iron.Id, 40));
        Assert.Empty(_inventory.Items);
    }

    [Fact]
    public void Requests_for_unknown_items_are_refused()
    {
        Assert.False(_inventory.Move(1, new GridPosition(0, 0)));
        Assert.False(_inventory.Split(1, 1, new GridPosition(0, 0)));
        Assert.False(_inventory.Remove(1));
        Assert.False(_inventory.Wear(1));
        Assert.False(_inventory.TakeOff(WearableSlot.Body));
        Assert.False(_inventory.AssignToHotBar(1, 4));
        Assert.False(_inventory.RemoveFromHotBar(4));
    }

    [Fact]
    public void A_restored_inventory_continues_with_unused_ids()
    {
        Item iron = Add(Iron, 10);
        Inventory restored = new(InventoryGrid.Personal, _inventory.Items);

        restored.Add(new ItemStack(Oak, 10));

        Assert.Equal([iron.Id, iron.Id + 1], restored.Items.Select(item => item.Id));
    }

    private Item Add(ItemType type, int amount = 1)
    {
        Assert.True(_inventory.Add(new ItemStack(type, amount)));
        return _inventory.Items[^1];
    }

    private Item Place(Item item, int x, int y, bool isRotated = false)
    {
        Assert.True(_inventory.Move(item.Id, new GridPosition(x, y, isRotated)));
        return _inventory.Find(item.Id)!;
    }

    private Item SplitOff(Item item, int amount)
    {
        Assert.True(_inventory.Split(item.Id, amount, new GridPosition(0, OnBelt)));
        return _inventory.Items[^1];
    }
}
