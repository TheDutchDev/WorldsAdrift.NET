using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Persistence;

public sealed class CatalogueTests
{
    private static readonly ItemCatalog Items = new();
    private static readonly SchematicCatalog Schematics = new(Items);

    [Fact]
    public void Every_item_fits_in_an_empty_inventory() => Assert.All(Items.Types, type =>
    {
        Assert.NotEmpty(type.Name);
        Assert.True(new Inventory().HasSpaceFor(new ItemStack(type, type.StackLimit)), type.Id);
    });

    [Fact]
    public void Every_schematic_can_be_crafted_from_existing_items() => Assert.All(Schematics.Schematics, schematic =>
    {
        Assert.NotEmpty(schematic.Requirements);
        Assert.All(schematic.Requirements, requirement =>
            Assert.Contains(Items.Types, type => type.CountsAs(requirement.Material) && type.StackLimit >= requirement.Amount));
    });

    [Fact]
    public void Requirements_keep_the_amounts_of_the_original()
    {
        Schematic torch = Schematics.Find("torch")!;

        Assert.Equal(TimeSpan.FromSeconds(3), torch.TimeToCraft);
        Assert.Equal([("Wood", 20), ("Fuel", 10)], torch.Requirements.Select(requirement => (requirement.Material, requirement.Amount)));
    }
}
