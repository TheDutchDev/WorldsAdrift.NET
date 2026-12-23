using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Unit.Items;
using WorldsAdrift.Unit.World;

namespace WorldsAdrift.Unit.Crafting;

public sealed class DyeTests
{
    private const string Slate = "#545454";

    private static readonly ItemType SlatePigment = new("slatePigment", "Slate Pigment", "Pigment", "pigment", Width: 1, Height: 1, StackLimit: 100)
    {
        Properties = new Dictionary<string, string> { ["Pigment"] = "slatePigment", ["PrimaryColor"] = Slate },
    };

    private static readonly ItemType Paint = new("shipPaint", "Paint Can", "Equipment", "paint", Width: 1, Height: 1);

    private static readonly Schematic PaintRecipe = Recipe(new ItemProduct(new ItemStack(Paint)), new Requirement("Pigment", "Pigment", 8, "pigment"));

    private static readonly Schematic HelmRecipe = Recipe(
        new ShipPartProduct(new FakeShipPartCatalog().Find("helm")!), new Requirement("Casing", "Metal", 30, "iron"), new Requirement("Fuel", "Fuel", 5, "fuel"));

    private readonly Inventory _inventory = new();
    private readonly Workbench _workbench;

    public DyeTests() => _workbench = new Workbench(_inventory);

    [Fact]
    public void Paint_has_the_colour_of_the_pigment_in_it()
    {
        Craft(PaintRecipe, new ItemStack(SlatePigment, 8));

        ItemStack paint = _inventory.Items.Single().Stack;
        Assert.Equal(("shipPaint", "slatePigment"), (paint.Type.Id, Dye.PigmentOf(paint)));
    }

    [Fact]
    public void A_can_of_paint_colours_one_part_until_it_is_taken_apart()
    {
        _workbench.Select(HelmRecipe);
        _inventory.Add(Dye.Colour(new ItemStack(Paint), new ItemStack(SlatePigment)));

        Assert.True(_workbench.AddDye(IdOf(Paint), slot: 0));
        Assert.True(_inventory.IsEmpty);
        IReadOnlyList<ItemStack> used = Craft(HelmRecipe, new ItemStack(TestItems.Iron, 30), new ItemStack(TestItems.Fuel, 5));

        Assert.Equal(["slatePigment", null], used.Select(Dye.PigmentOf));
        Assert.True(Dye.Strip(used[0]).IsSameKindAs(new ItemStack(TestItems.Iron)));
        Assert.True(_workbench.IsEmpty);
    }

    [Fact]
    public void Only_paint_colours_a_part_and_only_metal_and_wood_take_it()
    {
        _workbench.Select(HelmRecipe);
        _inventory.Add(new ItemStack(Paint));
        _inventory.Add(new ItemStack(SlatePigment, 5));

        Assert.False(_workbench.AddDye(IdOf(SlatePigment), slot: 0));
        Assert.False(_workbench.AddDye(IdOf(Paint), slot: 1));
        Assert.True(_workbench.AddDye(IdOf(Paint), slot: 0));
        Assert.True(_workbench.ReturnAll());
        Assert.Equal(2, _inventory.Items.Count);
    }

    [Fact]
    public void Clothes_are_dyed_with_a_single_pigment()
    {
        Schematic jacket = Recipe(new ItemProduct(new ItemStack(TestItems.Jacket)), new Requirement("Lining", "Fiber", 5, "fiber"), new Requirement("Fabric", "Fiber", 5, "fiber"));
        _workbench.Select(jacket);
        _inventory.Add(new ItemStack(SlatePigment, 5));

        _workbench.AddDye(IdOf(SlatePigment), slot: 1);
        Craft(jacket, new ItemStack(TestItems.PlantFiber, 5), new ItemStack(TestItems.PlantFiber, 5));

        Assert.Equal(4, _inventory.Count(SlatePigment.Id));
        IReadOnlyDictionary<string, string> colours = _inventory.Items.Single(item => item.Stack.Type == TestItems.Jacket).Stack.Properties;
        Assert.Equal(Slate, colours["SecondaryColor"]);
        Assert.DoesNotContain("PrimaryColor", colours.Keys);
    }

    private static Schematic Recipe(Product product, params Requirement[] requirements) =>
        new("recipe", "Recipe", "tools", TimeSpan.FromSeconds(1), product, requirements);

    private int IdOf(ItemType type) => _inventory.Items.First(item => item.Stack.Type.Id == type.Id).Id;

    private IReadOnlyList<ItemStack> Craft(Schematic schematic, params ItemStack[] materials)
    {
        if (_workbench.Schematic != schematic)
        {
            _workbench.Select(schematic);
        }

        for (int slot = 0; slot < materials.Length; slot++)
        {
            _inventory.Add(materials[slot]);
            _workbench.AddMaterial(IdOf(materials[slot].Type), slot);
        }

        Assert.True(_workbench.Start());
        return _workbench.Finish()!;
    }
}
