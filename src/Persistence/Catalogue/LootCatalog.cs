using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class LootCatalog : ILootCatalog
{
    public IReadOnlyList<LootEntry> Entries { get; } = CatalogueFile.Read<LootEntry>("loot.json");

    public IReadOnlyList<LootEntry> Treasure { get; } = CatalogueFile.Read<LootEntry>("treasure-loot.json");

    public IReadOnlyList<SchematicLoot> Schematics { get; } = CatalogueFile.Read<SchematicLoot>("schematic-loot.json");
}
