using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeDesignCatalog : IDesignCatalog
{
    public IReadOnlyCollection<DesignRecipe> Recipes { get; } =
    [
        new DesignRecipe(
            "engine", Rarity.Common, "engines", SecondsToCraft: 5, Stats: ["power"], [new Requirement("Casing", "Metal", 30, "iron")],
            new Dictionary<string, IReadOnlyList<string>> { ["Body"] = ["A", "B"] }, FirstNames: ["Old"], LastNames: ["Smokie"]),
    ];
}
