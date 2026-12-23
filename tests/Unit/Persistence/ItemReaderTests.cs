using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Persistence;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Persistence;

public sealed class ItemReaderTests : IDisposable
{
    private static readonly ItemCatalog Items = new();
    private static readonly ShipPartCatalog Parts = new();
    private static readonly SchematicCatalog Schematics = new(Items, Parts);

    private readonly string _file = Path.GetTempFileName();

    public void Dispose() => File.Delete(_file);

    [Fact]
    public void Schematics_that_were_found_are_kept()
    {
        File.Delete(_file);
        ItemReader reader = new(Items, Schematics, Parts);
        CharacterUid ayla = CharacterUid.New();
        Schematic campfire = Schematics.Find("campfire")!;
        Schematic engine = new Designer(new DesignCatalog(), Parts, new Random(1)).Create(new DesignBrief("modularEngine", Rarity.Exotic));
        Inventory carried = new();
        carried.Add(new ItemStack(Items.Find(ItemType.Schematic)!) { Schematic = campfire });
        carried.Add(new ItemStack(Items.Find(ItemType.Schematic)!) { Schematic = engine });

        new JsonInventoryRepository(_file, reader).Save(ayla, carried);
        Inventory loaded = new JsonInventoryRepository(_file, reader).Find(ayla)!;

        Assert.Equal([campfire.Id, engine.Id], loaded.Items.Select(item => item.Stack.Schematic!.Id));
        Assert.Equal(engine.Design!.Stats, loaded.Items[1].Stack.Schematic!.Design!.Stats);
    }
}
