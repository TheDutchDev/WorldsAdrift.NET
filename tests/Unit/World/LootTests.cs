using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Unit.Items;

namespace WorldsAdrift.Unit.World;

public sealed class LootTests
{
    private static readonly ClientId Client = new(7);

    [Fact]
    public void Materials_in_a_chest_are_those_of_the_island()
    {
        IReadOnlyList<ItemStack> found = Open(chests: 60, tier: 3);

        Assert.All(found.Where(stack => stack.Type.Category == ItemType.Metal), stack => Assert.Equal(("tin", 7), (stack.Type.Id, stack.Quality)));
        Assert.Contains(found, stack => stack.Type.Id == "tin");
    }

    [Fact]
    public void Some_loot_is_only_found_in_the_first_regions()
    {
        Assert.Contains(Open(chests: 60, tier: 1), stack => stack.Type.Id == "torch");
        Assert.DoesNotContain(Open(chests: 60, tier: 3), stack => stack.Type.Id == "torch");
    }

    [Fact]
    public void Some_loot_is_only_found_where_its_makers_lived()
    {
        IReadOnlyList<ItemStack> found = Open(chests: 60, tier: 3);

        Assert.Contains(found, stack => stack.Type == TestItems.Shirt);
        Assert.DoesNotContain(found, stack => stack.Type == TestItems.Jacket);
        Assert.DoesNotContain(Open(chests: 60, tier: 2), stack => stack.Type == TestItems.Shirt);
    }

    [Fact]
    public void Better_schematics_are_found_further_away()
    {
        Assert.All(SchematicsIn(Open(chests: 60, tier: 1)), schematic => Assert.Equal("helm", schematic.Id));

        IReadOnlyList<Schematic> far = SchematicsIn(Open(chests: 60, tier: 2));
        Assert.True(far.Count(schematic => schematic.Design is not null) > far.Count(schematic => schematic.Design is null));
        Assert.Contains(far, schematic => schematic.Id == "helm");
    }

    [Fact]
    public void Old_writings_are_found_when_there_are_any()
    {
        Assert.Contains(Open(chests: 60, tier: 1), stack => stack.Lore is not null);
        Assert.DoesNotContain(Open(chests: 60, tier: 1, new FakeLoreLibrary { Pieces = [] }), stack => stack.Type.Id == ItemType.Lore);
    }

    [Fact]
    public void A_found_schematic_is_used_up_when_it_is_learned()
    {
        (WorldFixture world, PlayerEntity player) = StartWithSchematic();
        world.InventoryProtocol.Learned = new ItemReference(player.Id, player.Inventory.Items.Single().Id);

        world.Update(Client, player.Id, PlayerComponents.InventoryRequest);

        Assert.NotNull(player.Knowledge.Memory.Find("helm"));
        Assert.True(player.Inventory.IsEmpty);
    }

    [Fact]
    public void A_schematic_is_kept_when_it_is_already_known()
    {
        (WorldFixture world, PlayerEntity player) = StartWithSchematic();
        player.Knowledge.Memory.Learn([player.Inventory.Items.Single().Stack.Schematic!]);
        world.InventoryProtocol.Learned = new ItemReference(player.Id, player.Inventory.Items.Single().Id);

        world.Update(Client, player.Id, PlayerComponents.InventoryRequest);

        Assert.False(player.Inventory.IsEmpty);
    }

    [Fact]
    public void Unwanted_schematics_become_metal()
    {
        (WorldFixture world, PlayerEntity player) = StartWithSchematic();
        world.InventoryProtocol.Scrapped = new ItemReference(player.Id, player.Inventory.Items.Single().Id);

        world.Update(Client, player.Id, PlayerComponents.InventoryRequest);

        ItemStack metal = Assert.Single(player.Inventory.Items).Stack;
        Assert.Equal((ItemType.Metal, 24), (metal.Type.Category, metal.Amount));
    }

    private static (WorldFixture World, PlayerEntity Player) StartWithSchematic()
    {
        WorldFixture world = new(new WorldOptions());
        Character ayla = new(CharacterUid.New(), "Ayla");
        world.Inventories.Saved[ayla.Uid] = [];
        world.Events.Publish(new WorldStarted());
        world.Enter(Client, ayla);
        PlayerEntity player = world.SessionOf(Client).Player;
        Schematic helm = new FakeSchematicCatalog(new FakeShipPartCatalog()).Find("helm")!;
        player.Inventory.Add(new ItemStack(TestItems.Schematic) { Schematic = helm });
        return (world, player);
    }

    private static List<Schematic> SchematicsIn(IEnumerable<ItemStack> stacks) => [.. stacks.Select(stack => stack.Schematic).OfType<Schematic>()];

    private static List<ItemStack> Open(int chests, int tier, FakeLoreLibrary? library = null)
    {
        FakeShipPartCatalog parts = new();
        SchematicDealer schematics = new(
            new FakeLootCatalog(), new FakeSchematicCatalog(parts), new Designer(new FakeDesignCatalog(), parts, new Random(3)), new Random(2));
        LootDealer dealer = new(new FakeLootCatalog(), new FakeItemCatalog(), schematics, library ?? new FakeLoreLibrary(), new Random(1));
        Island island = new(
            "island", "Island", WorldPosition.Origin, tier, Culture.Kioki, Databanks: 0, new Dictionary<string, int> { ["tin"] = 7 }, ["oak"]);
        return [.. Enumerable.Range(0, chests).SelectMany(_ => dealer.Fill(island).Items).Select(item => item.Stack)];
    }
}
