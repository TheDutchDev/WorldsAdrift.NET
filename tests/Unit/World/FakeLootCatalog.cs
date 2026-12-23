using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeLootCatalog : ILootCatalog
{
    public IReadOnlyList<LootEntry> Entries { get; } =
    [
        new LootEntry("Metal", Minimum: 10, Maximum: 20, Weight: 3),
        new LootEntry("oak", Minimum: 5, Maximum: 5, Weight: 1),
        new LootEntry("torch", Minimum: 1, Maximum: 1, Weight: 1) { HighestTier = 2 },
        new LootEntry("shirt", Minimum: 1, Maximum: 1, Weight: 1) { LowestTier = 3, Culture = Culture.Kioki },
        new LootEntry("jacket", Minimum: 1, Maximum: 1, Weight: 1) { LowestTier = 3, Culture = Culture.Saborian },
        new LootEntry(ItemType.Lore, Minimum: 1, Maximum: 1, Weight: 1),
        new LootEntry(ItemType.Schematic, Minimum: 1, Maximum: 1, Weight: 2),
    ];

    public IReadOnlyList<LootEntry> Treasure { get; } = [new LootEntry("Metal", Minimum: 80, Maximum: 100, Weight: 1) { Quality = 10 }];

    public IReadOnlyList<SchematicLoot> Schematics { get; } =
    [
        new SchematicLoot(Tier: 1, Weight: 1) { Schematic = "helm" },
        new SchematicLoot(Tier: 2, Weight: 1) { Design = new DesignBrief("engine", Rarity.Common) },
        new SchematicLoot(Tier: 3, Weight: 1) { Design = new DesignBrief("engine", Rarity.Common) },
    ];
}
