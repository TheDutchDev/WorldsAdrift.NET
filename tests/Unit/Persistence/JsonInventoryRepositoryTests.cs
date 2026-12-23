using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Persistence;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.World;

namespace WorldsAdrift.Unit.Persistence;

public sealed class JsonInventoryRepositoryTests : IDisposable
{
    private static readonly CharacterUid Character = CharacterUid.New();

    private readonly string _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

    [Fact]
    public void A_saved_inventory_survives_a_restart()
    {
        Inventory inventory = new();
        inventory.Add(new ItemStack(TestItems.Iron, 10, new Dictionary<string, string> { ["crafter"] = "Ayla" }, Quality: 3));
        inventory.Add(new ItemStack(TestItems.Torch));
        inventory.AssignToHotBar(101, 5);
        inventory.Move(101, new GridPosition(0, 4, IsRotated: true));
        inventory.Add(new ItemStack(TestItems.Shirt));
        inventory.Wear(102);
        Open().Save(Character, inventory);

        Inventory? restored = Open().Find(Character);

        Assert.NotNull(restored);
        Assert.Equal(inventory.Items.Select(Describe), restored.Items.Select(Describe));
    }

    [Fact]
    public void An_unknown_or_deleted_character_has_no_inventory()
    {
        Assert.Null(Open().Find(Character));
        Open().Save(Character, new Inventory());
        Assert.NotNull(Open().Find(Character));

        Open().Delete(Character);

        Assert.Null(Open().Find(Character));
    }

    public void Dispose() => File.Delete(_file);

    private JsonInventoryRepository Open()
    {
        FakeShipPartCatalog parts = new();
        return new JsonInventoryRepository(_file, new ItemReader(new FakeItemCatalog(), new FakeSchematicCatalog(parts), parts));
    }

    private static string Describe(Item item) =>
        $"{item.Id} {item.Stack.Type.Id} {item.Stack.Amount} {item.Stack.Quality} {string.Join(',', item.Stack.Properties)} {item.Position} {item.HotBarSlot}";
}
