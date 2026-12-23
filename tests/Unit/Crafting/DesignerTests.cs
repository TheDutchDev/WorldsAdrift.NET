using System.Text.RegularExpressions;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Persistence.Catalogue;

namespace WorldsAdrift.Unit.Crafting;

public sealed partial class DesignerTests
{
    private static readonly DesignCatalog Designs = new();
    private static readonly ShipPartCatalog Parts = new();

    [Theory]
    [InlineData(Rarity.Common)]
    [InlineData(Rarity.Uncommon)]
    [InlineData(Rarity.Rare)]
    [InlineData(Rarity.Exotic)]
    public void The_name_of_an_engine_tells_what_it_is_good_at(Rarity rarity)
    {
        Designer designer = new(Designs, Parts, new Random(4));

        for (int count = 0; count < 200; count++)
        {
            Schematic engine = designer.Create(new DesignBrief("modularEngine", rarity));
            IReadOnlyDictionary<string, int> stats = engine.Design!.Stats;
            string best = stats.MaxBy(stat => stat.Value).Key;
            Match name = EngineName().Match(engine.Title);

            Assert.True(name.Success, engine.Title);
            Assert.True(best != "hpStat" || name.Groups["casing"].Value is "Squareframe" or "Trishell" or "Pinnacle" or "Apotheus", engine.Title);
            Assert.True(best != "power" || name.Groups["casing"].Value is "Boxpile" or "Spark" or "Stallion" or "Ironforge", engine.Title);
            Assert.Equal(stats["power"] > 50 && rarity >= Rarity.Rare, name.Groups["mount"].Value is "Cloudchaser" or "Starcaster");
            Assert.Equal(stats["power"] > 50, name.Groups["propeller"].Value is "X" or "Z");
            Assert.Equal(stats["power"] > 50, engine.Design.Modules["Prop"].Contains("Turbine"));
        }
    }

    [Fact]
    public void There_are_twenty_legendary_engines_and_each_is_always_the_same()
    {
        Designer designer = new(Designs, Parts, new Random(4));

        Schematic[] found = [.. Enumerable.Range(0, 400).Select(_ => designer.Create(new DesignBrief("modularEngine", Rarity.Legendary)))];

        Assert.Equal(20, found.Select(engine => engine.Title).Distinct().Count());
        Assert.All(found.GroupBy(engine => engine.Title), same => Assert.All(same, engine => Assert.True(engine.Design!.IsSameAs(same.First().Design))));
        Assert.All(found, engine => Assert.Subset(
            engine.Requirements.Select(requirement => requirement.Material).ToHashSet(), new HashSet<string> { "atlasCompressor", "atlasInjector" }));
    }

    [Theory]
    [InlineData("modularEngine", Rarity.Common, 70, 75)]
    [InlineData("modularEngine", Rarity.Exotic, 175, 180)]
    [InlineData("modularWing", Rarity.Rare, 77, 80)]
    [InlineData("modularCannon", Rarity.Uncommon, 95, 100)]
    public void All_designs_of_a_rarity_are_worth_the_same(string part, Rarity rarity, int least, int most)
    {
        Designer designer = new(Designs, Parts, new Random(5));

        Assert.All(Enumerable.Range(0, 200), _ =>
        {
            Design design = designer.Create(new DesignBrief(part, rarity)).Design!;
            Assert.InRange(design.Stats.Values.Sum(), least, most);
            Assert.All(design.Stats.Values, stat => Assert.InRange(stat, 5, 100));
        });
    }

    [Fact]
    public void What_a_design_needs_follows_from_what_it_is_good_at()
    {
        Schematic engine = new Designer(Designs, Parts, new Random(6)).Create(new DesignBrief("modularEngine", Rarity.Exotic));
        IReadOnlyDictionary<string, int> stats = engine.Design!.Stats;

        // The qualities are rounded down, the amounts are not.
        Assert.InRange(engine.Requirements[0].Amount - (2 * (stats["hpStat"] + stats["power"] + stats["boost"])), 0, 6);
        Assert.InRange(engine.Requirements[1].Amount - (2 * (stats["power"] + stats["fuelEfficiency"])), 0, 4);
        Assert.InRange(engine.Requirements[2].Amount - (2 * (stats["power"] + stats["fuelEfficiency"] + stats["overheatLimit"])), 0, 6);
        Assert.InRange(engine.Requirements[3].Amount - (2 * (stats["boost"] + stats["overheatLimit"])), 0, 4);
    }

    /// <summary>The names, qualities and numbers of wings that players of the original game wrote down.</summary>
    [Theory]
    [InlineData(38, 51, 16, "Navigator 225E")]
    [InlineData(62, 33, 12, "Aviator 299A")]
    [InlineData(23, 19, 37, "Traveller 500H")]
    [InlineData(43, 15, 20, "Traveller 350C")]
    public void The_name_of_a_wing_tells_all_its_qualities(int resilience, int power, int airBrake, string name)
    {
        DesignRecipe recipe = Designs.Recipes.Single(recipe => recipe.Part == "modularWing" && recipe.Rarity == Rarity.Exotic);

        DesignName found = new DesignNamer(Designs, new Random(7))
            .NameFor(recipe, new Dictionary<string, int> { ["hpStat"] = resilience, ["power"] = power, ["airBrake"] = airBrake });

        Assert.EndsWith(name, found.Title, StringComparison.Ordinal);
        Assert.Equal(["Aileron", "Connector", "Tip"], found.Modules.Keys.Order());
    }

    [GeneratedRegex("^(?<casing>[A-Z][a-z]+) (?<mount>[A-Z][a-z]+) (?<propeller>[A-Z])[1-9]$")]
    private static partial Regex EngineName();
}
