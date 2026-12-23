namespace WorldsAdrift.Domain.Items;

public interface ILootCatalog
{
    /// <summary>What is in the chests that stand on islands.</summary>
    IReadOnlyList<LootEntry> Entries { get; }

    /// <summary>What the Marauders buried.</summary>
    IReadOnlyList<LootEntry> Treasure { get; }

    IReadOnlyList<SchematicLoot> Schematics { get; }
}
