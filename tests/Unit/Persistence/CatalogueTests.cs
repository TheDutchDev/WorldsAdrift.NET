using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Persistence;

public sealed class CatalogueTests
{
    private static readonly ItemCatalog Items = new();
    private static readonly ShipPartCatalog Parts = new();
    private static readonly SchematicCatalog Schematics = new(Items, Parts);

    [Fact]
    public void Every_item_fits_in_an_empty_inventory() => Assert.All(Items.Types, type =>
    {
        Assert.NotEmpty(type.Name);
        Assert.True(new Inventory().HasSpaceFor(new ItemStack(type, type.StackLimit)), type.Id);
    });

    [Fact]
    public void Every_island_has_trees_and_metals_that_exist()
    {
        WorldAtlas atlas = new();
        HashSet<string> woods = [.. new TreeCatalog().All.Select(tree => tree.Wood)];

        Assert.Single(atlas.Islands, island => island.IsHaven);
        Assert.All(atlas.Islands, island =>
        {
            Assert.All(island.Metals.Keys, metal => Assert.NotNull(Items.Find(metal)));
            Assert.Subset(woods, island.Woods.ToHashSet());
            Assert.Equal(island.Tier, atlas.Regions.MinBy(region => region.Centre.HorizontalDistanceTo(island.Position))!.Tier);
        });
    }

    [Fact]
    public void Every_schematic_can_be_crafted_from_existing_items() => Assert.All(Schematics.Schematics, schematic =>
    {
        Assert.NotEmpty(schematic.Requirements);
        Assert.All(schematic.Requirements, requirement =>
            Assert.Contains(Items.Types, type => type.CountsAs(requirement.Material) && type.StackLimit >= requirement.Amount));
    });

    [Fact]
    public void Every_node_of_the_knowledge_tree_can_be_reached_and_teaches_something_that_exists()
    {
        KnowledgeTree tree = new();
        DesignCatalog designs = new();

        Assert.All(tree.Nodes, node =>
        {
            Assert.All(node.Parents, parent => Assert.NotNull(tree.Find(parent)));
            Assert.All(node.Teaches, schematic => Assert.False(Schematics.Find(schematic)!.IsCommon));
            Assert.True(node.Designs is not { } brief || designs.Recipes.Count(recipe => (recipe.Part, recipe.Rarity) == (brief.Part, brief.Rarity)) == 1);
        });
    }

    [Fact]
    public void Every_design_can_be_built()
    {
        DesignCatalog designs = new();
        Designer designer = new(designs, Parts, new Random(1));

        Assert.All(designs.Recipes, recipe =>
        {
            Schematic schematic = designer.Create(new DesignBrief(recipe.Part, recipe.Rarity));
            Assert.Equal(recipe.Modules.Keys, schematic.Design!.Modules.Keys);
            Assert.All(schematic.Design.Stats.Values, stat => Assert.InRange(stat, 1, 100));
        });
    }

    [Fact]
    public void Requirements_keep_the_amounts_of_the_original()
    {
        Schematic torch = Schematics.Find("torch")!;

        Assert.Equal(TimeSpan.FromSeconds(3), torch.TimeToCraft);
        Assert.Equal([("Wood", 20), ("Fuel", 10)], torch.Requirements.Select(requirement => (requirement.Material, requirement.Amount)));
    }
}
