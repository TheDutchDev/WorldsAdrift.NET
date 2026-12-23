using System.Globalization;
using System.Numerics;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Persistence.Catalogue;
using WorldsAdrift.Unit.Ships;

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

    /// <summary>The way off that island only opens for who can pay for this.</summary>
    [Fact]
    public void New_players_find_enough_knowledge_to_leave_their_first_island()
    {
        Island haven = new WorldAtlas().Islands.Single(island => island.IsHaven);

        Assert.True(haven.Databanks * haven.KnowledgePerDatabank >= new KnowledgeTree().Find("RevivalChamberInterface")!.Cost);
    }

    /// <summary>The client's tutorial tells players to gather exactly this much.</summary>
    [Fact]
    public void The_first_knowledge_costs_what_the_tutorial_says()
    {
        KnowledgeTree tree = new();

        Assert.Equal((50, 25), (tree.Find("RevivalChamberInterface")!.Cost, tree.Find("Shipbuilding")!.Cost));
    }

    /// <summary>Without tiles players cannot touch a panel, and with another shape it does not lie the way they see it.</summary>
    [Fact]
    public void Every_panel_lies_flat_and_has_tiles()
    {
        ShipPartType[] panels = [.. Parts.Parts.Where(part => part.Kind == ShipPartKind.Panel)];

        Assert.Equal(4, panels.Length);
        Assert.All(panels, panel =>
        {
            Assert.NotEmpty(panel.Panel!.TilesOf(Assert.Single(panel.Shape)));
            Assert.True(panel.Shape[0].Size is { Y: < 0.2f, X: > 2, Z: > 2 });
        });
    }

    /// <summary>With the wrong shape, parts sink into the ground or float above it. These numbers were measured in the game.</summary>
    [Theory]
    [InlineData("modularEngine", "2.30 0.38 0.49", "4.64 3.45 7.03", "Engine_Body_032", "Engine_Head_Turbine_001", "Engine_Propeller_Turbine_001")]
    [InlineData("modularWing", "-0.13 4.24 -0.10", "1.87 7.66 4.29", "Wing_Connector_002", "Wing_Body_005", "Wing_Tip_002", "Wing_Airleon_002")]
    [InlineData("modularCannon", "0.20 1.07 0.71", "1.39 2.14 3.97", "Cannon_Mount_002", "Cannon_Body_005", "Cannon_Barrel_003", "Cannon_Ammo_Box_002")]
    [InlineData(
        "modularSwivelGun", "0.00 0.94 0.38", "1.43 1.88 2.20", "Swivel_Gun_Mount_002", "Swivel_Gun_Body_002", "Swivel_Gun_Barrel_002", "Swivel_Gun_Ammo_Box_002")]
    public void Modules_together_take_as_much_space_as_in_the_game(string part, string middle, string size, params string[] modules)
    {
        IReadOnlyDictionary<string, string[]> slots = new DesignCatalog().Recipes
            .Where(recipe => recipe.Part == part)
            .SelectMany(recipe => recipe.Modules)
            .GroupBy(slot => slot.Key)
            .ToDictionary(slot => slot.Key, slot => slot.SelectMany(choice => choice.Value).ToArray());
        Dictionary<string, string> chosen = modules.ToDictionary(module => slots.Single(slot => slot.Value.Contains(module)).Key);

        CollisionPart space = CollisionPart.Around([.. Parts.Find(part)!.Kit!.ShapeOf(chosen).SelectMany(piece => piece.Corners)]);

        ShapeAssert.Near(ToVector(middle), space.Position, tolerance: 0.03f);
        ShapeAssert.Near(ToVector(size), space.Size, tolerance: 0.03f);
    }

    [Fact]
    public void Every_module_of_a_design_fits_on_the_others() => Assert.All(new DesignCatalog().Recipes, recipe =>
    {
        ModuleKit kit = Parts.Find(recipe.Part)!.Kit!;

        Assert.All(recipe.Modules.Values.SelectMany(modules => modules), module => Assert.True(kit.Has(module), module));
        Assert.All(recipe.Modules.SelectMany(slot => slot.Value.Select(module => (slot.Key, module))), choice =>
        {
            Dictionary<string, string> chosen = recipe.Modules.ToDictionary(slot => slot.Key, slot => slot.Value[0]);
            chosen[choice.Key] = choice.module;
            Assert.NotEmpty(kit.ShapeOf(chosen));
            Assert.Subset(kit.Modules.Where(module => chosen.ContainsValue(module.Id)).SelectMany(module => module.Mounts).Select(mount => mount.Module).Append(kit.Root).ToHashSet(), chosen.Keys.ToHashSet());
        });
    });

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
    public void Everything_in_chests_exists_and_every_tier_has_schematics()
    {
        LootCatalog loot = new();

        Assert.All([.. loot.Entries, .. loot.Treasure], entry => Assert.Contains(Items.Types, type => type.IsLoot(entry.Item)));
        Assert.All(loot.Treasure, entry => Assert.True(entry.Schematic is null || Schematics.Find(entry.Schematic) is { IsCommon: false }, entry.Schematic));
        Assert.All(loot.Schematics, entry => Assert.True(entry.Design is not null || Schematics.Find(entry.Schematic!) is { IsCommon: false }, entry.Schematic));
        Assert.Equal([1, 2, 3, 4], loot.Schematics.Select(entry => entry.Tier).Distinct());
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

    private static Vector3 ToVector(string numbers)
    {
        float[] parts = [.. numbers.Split(' ').Select(number => float.Parse(number, CultureInfo.InvariantCulture))];
        return new Vector3(parts[0], parts[1], parts[2]);
    }
}
