using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Persistence.Catalogue;

public sealed class LootCatalog : ILootCatalog
{
    public IReadOnlyList<LootEntry> Entries { get; } = CatalogueFile.Read<LootEntry>("loot.json");
}
