using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Invents schematics for engines, wings and guns.</summary>
public sealed class Designer(IDesignCatalog designs, IShipPartCatalog parts, Random random)
{
    /// <summary>With more power than this, an engine is a jet.</summary>
    private const int MostPowerOfPropeller = 50;

    private readonly DesignNamer _namer = new(designs, random);
    private readonly StatRoller _roller = new(random);

    public Schematic Create(DesignBrief brief)
    {
        DesignRecipe recipe = designs.Recipes.Single(recipe => recipe.Part == brief.Part && recipe.Rarity == brief.Rarity);
        if (recipe.Models.Count > 0)
        {
            DesignModel model = random.Pick(recipe.Models);
            return Draw(recipe, model, model.Stats.ToDictionary(stat => stat.Key, stat => (float)stat.Value));
        }

        IReadOnlyDictionary<string, float> stats = _roller.Roll(recipe.Stats, recipe.Points);
        return Draw(recipe, Invent(recipe, stats.ToDictionary(stat => stat.Key, stat => (int)stat.Value)), stats);
    }

    private Schematic Draw(DesignRecipe recipe, DesignModel model, IReadOnlyDictionary<string, float> stats)
    {
        ShipPartType part = parts.Find(recipe.Part) ?? throw new InvalidOperationException($"The ship part '{recipe.Part}' does not exist.");
        return new Schematic(
            Guid.NewGuid().ToString("N"), model.Name, recipe.Group, TimeSpan.FromSeconds(recipe.SecondsToCraft),
            new ShipPartProduct(part), [.. recipe.Requirements.Select(requirement => requirement.For(stats))])
        {
            Place = CraftingPlace.AssemblyStation,
            Invention = new Design(recipe.Rarity, model.Modules, model.Stats),
        };
    }

    private DesignModel Invent(DesignRecipe recipe, Dictionary<string, int> stats)
    {
        bool isJet = stats.GetValueOrDefault("power") > MostPowerOfPropeller;
        DesignName name = _namer.NameFor(recipe, stats);
        Dictionary<string, string> modules = recipe.Modules.ToDictionary(module => module.Key, module => name.Modules.TryGetValue(module.Key, out string? shape)
            ? shape
            : random.Pick(isJet ? recipe.JetModules.GetValueOrDefault(module.Key, module.Value) : module.Value));
        return new DesignModel(name.Title, modules, stats);
    }
}
