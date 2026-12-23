using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Decides what is in a chest.</summary>
public sealed class LootDealer(ILootCatalog loot, IItemCatalog items, SchematicDealer schematics, ILoreLibrary library, Random random)
{
    private const int FewestKinds = 2;
    private const int MostKinds = 4;
    private const int KindsOfTreasure = 6;

    private static readonly InventoryGrid Grid = new(Width: 10, Height: 8);

    /// <summary>Fills a chest that stands on an island.</summary>
    public Inventory Fill(Island island) => Fill(loot.Entries, random.Next(FewestKinds, MostKinds + 1), island);

    /// <summary>Fills a chest that the Marauders buried on an island.</summary>
    public Inventory FillTreasure(Island island) => Fill(loot.Treasure, KindsOfTreasure, island);

    private Inventory Fill(IEnumerable<LootEntry> entries, int kinds, Island island)
    {
        Inventory contents = new(Grid, []);
        foreach (LootEntry entry in random.Draw(entries.Where(entry => entry.IsFoundOn(island) && Exists(entry)), entry => entry.Weight, kinds))
        {
            contents.Add(Pick(entry, island) with { Amount = random.Next(entry.Minimum, entry.Maximum + 1) });
        }

        return contents;
    }

    /// <summary>There may be no writings on this computer.</summary>
    private bool Exists(LootEntry entry) => entry.Item != ItemType.Lore || library.Pieces.Count > 0;

    private ItemStack Pick(LootEntry entry, Island island) => entry.Item switch
    {
        ItemType.Schematic => new ItemStack(items.Find(entry.Item)!) { Schematic = schematics.For(entry, island.Tier) },
        ItemType.Lore => new ItemStack(items.Find(entry.Item)!) { Lore = random.GetItems(library.Pieces.ToArray(), 1)[0].Id },
        ItemType.Metal when island.Metals.Count > 0 => Pick(island.Metals.Keys, metal => entry.Quality ?? island.Metals[metal]),
        ItemType.Wood when island.Woods.Count > 0 => Pick(island.Woods, _ => entry.Quality ?? island.Quality),
        _ => Pick(items.Types.Where(type => type.IsLoot(entry.Item)).Select(type => type.Id), _ => entry.Quality ?? 0),
    };

    private ItemStack Pick(IEnumerable<string> candidates, Func<string, int> quality)
    {
        string id = random.GetItems(candidates.ToArray(), 1)[0];
        return new ItemStack(items.Find(id)!) { Quality = quality(id) };
    }
}
