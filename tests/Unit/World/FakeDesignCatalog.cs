using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeDesignCatalog : IDesignCatalog
{
    public IReadOnlyCollection<DesignRecipe> Recipes { get; } =
    [
        new DesignRecipe(
            "engine", Rarity.Common, "engine", SecondsToCraft: 5, Points: 20, Stats: ["power"],
            [new DesignRequirement("Casing", "Metal", "iron") { Amount = 30 }],
            new Dictionary<string, IReadOnlyList<string>> { ["Body"] = ["A", "B"] }, FirstNames: [new CasingName("Old")], "{casing} Smokie {number}"),
    ];

    public IReadOnlyDictionary<string, IReadOnlyList<GradeName>> Grades { get; } = new Dictionary<string, IReadOnlyList<GradeName>>();
}
