using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Ships;

/// <summary>Compares with what players measured in the original game.</summary>
public sealed class MaterialEffectsTests
{
    private static readonly ItemCatalog Items = new();
    private static readonly ShipPartCatalog Parts = new();

    [Theory]
    [InlineData("tungsten", 1.46f, 1.31f, 1.32f)]
    [InlineData("iron", 1.19f, 1.11f, 1.14f)]
    [InlineData("copper", 1.04f, 1.03f, 1.04f)]
    public void Metals_in_an_engine_raise_its_qualities(string metal, float byCombustion, float byMechanics, float thrift)
    {
        Assert.Equal(byCombustion, Engine(combustion: metal).Stat("power") / 50, tolerance: 0.03f);
        Assert.Equal(byMechanics, Engine(mechanics: metal).Stat("power") / 50, tolerance: 0.03f);
        Assert.Equal(thrift, Engine(mechanics: metal).Stat("fuelEfficiency") / 40, tolerance: 0.03f);
    }

    [Fact]
    public void A_better_quality_does_more_for_the_same_weight()
    {
        ShipPart poor = Engine(combustion: "tungsten", quality: 1);
        ShipPart good = Engine(combustion: "tungsten", quality: 10);

        Assert.Equal(11f / 20, (poor.Stat("power") - 50) / (good.Stat("power") - 50), tolerance: 0.001f);
        Assert.Equal(good.Mass, poor.Mass);
    }

    [Theory]
    [InlineData("gold", 10, 1170)]
    [InlineData("iron", 1, 1033)]
    [InlineData("aluminium", 5, 1090)]
    public void Conductive_metal_makes_a_core_lift_more(string metal, int quality, float lift) =>
        Assert.Equal(lift, new ShipPart(Parts.Find("coreMain")!, Design: null, [Metal("iron", 100), Metal(metal, 40, quality)]).Lift, tolerance: 1);

    [Fact]
    public void A_sky_core_weighs_what_it_weighed_in_the_original() =>
        Assert.Equal(39 + 22 + 0.2f, new ShipPart(Parts.Find("coreMain")!, Design: null, [Metal("iron", 100), Metal("copper", 40), Metal("atlasShard", 1)]).Mass, tolerance: 3);

    [Fact]
    public void Only_the_casing_makes_a_part_last()
    {
        Assert.True(Engine(casing: "tungsten").Toughness > Engine(casing: "lead").Toughness);
        Assert.Equal(Engine(mechanics: "lead").Toughness, Engine(mechanics: "tungsten").Toughness);
    }

    [Fact]
    public void Casing_and_propeller_cool_an_engine() =>
        Assert.Equal((0.6f * Items.Find("silver")!.Cooling) + (0.4f * Items.Find("titanium")!.Cooling), Engine(casing: "silver", propeller: "titanium").Cooling, tolerance: 0.01f);

    private static ShipPart Engine(string casing = "", string mechanics = "", string combustion = "", string propeller = "", int quality = 10)
    {
        Design design = new(Rarity.Common, new Dictionary<string, string>(), new Dictionary<string, int> { ["hpStat"] = 40, ["power"] = 50, ["fuelEfficiency"] = 40 });
        return new ShipPart(
            Parts.Find("modularEngine")!, design, [.. new[] { casing, mechanics, combustion, propeller }.Select(metal => Metal(metal, 10, quality))]);
    }

    /// <summary>Fuel stands for a material that does nothing.</summary>
    private static ItemStack Metal(string id, int amount, int quality = 10) => new(Items.Find(id.Length > 0 ? id : "fuel")!, amount) { Quality = quality };
}
