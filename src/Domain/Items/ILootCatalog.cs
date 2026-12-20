namespace WorldsAdrift.Domain.Items;

public interface ILootCatalog
{
    IReadOnlyList<LootEntry> Entries { get; }
}
