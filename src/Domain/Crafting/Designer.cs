using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Invents schematics for engines, wings and guns.</summary>
public sealed class Designer(IDesignCatalog designs, IShipPartCatalog parts, Random random)
{
    private const string Letters = "ABCDEFGH";
    private const int HighestNumber = 9;

    public Schematic Create(DesignBrief brief)
    {
        DesignRecipe recipe = designs.Recipes.Single(recipe => recipe.Part == brief.Part && recipe.Rarity == brief.Rarity);
        ShipPartType part = parts.Find(recipe.Part) ?? throw new InvalidOperationException($"The ship part '{recipe.Part}' does not exist.");
        return new Schematic(
            Guid.NewGuid().ToString("N"), NameFrom(recipe), recipe.Group, TimeSpan.FromSeconds(recipe.SecondsToCraft),
            new ShipPartProduct(part), recipe.Requirements)
        {
            Place = CraftingPlace.AssemblyStation,
            Design = new Design(
                brief.Rarity,
                recipe.Modules.ToDictionary(module => module.Key, module => Pick(module.Value)),
                recipe.Stats.ToDictionary(stat => stat, _ => StatFor(brief.Rarity))),
        };
    }

    private string NameFrom(DesignRecipe recipe) =>
        $"{Pick(recipe.FirstNames)} {Pick(recipe.LastNames)} {Letters[random.Next(Letters.Length)]}{random.Next(1, HighestNumber + 1)}";

    /// <summary>The ranges follow from the examples that players of the original game collected.</summary>
    private int StatFor(Rarity rarity) => rarity switch
    {
        Rarity.Common => random.Next(7, 23),
        Rarity.Uncommon => random.Next(10, 31),
        Rarity.Rare => random.Next(15, 46),
        Rarity.Exotic => random.Next(20, 63),
        _ => random.Next(30, 81),
    };

    private T Pick<T>(IReadOnlyList<T> options) => options[random.Next(options.Count)];
}
