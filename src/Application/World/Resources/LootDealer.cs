using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Decides what is in a chest.</summary>
public sealed class LootDealer(ILootCatalog loot, IItemCatalog items, Random random)
{
    private const int FewestKinds = 2;
    private const int MostKinds = 4;

    private static readonly InventoryGrid Grid = new(Width: 10, Height: 8);

    public Inventory Fill()
    {
        Inventory contents = new(Grid, []);
        int kinds = random.Next(FewestKinds, MostKinds + 1);
        foreach (LootEntry entry in Draw(kinds))
        {
            ItemType[] candidates = [.. items.Types.Where(type => type.CountsAs(entry.Item))];
            contents.Add(new ItemStack(random.GetItems(candidates, 1)[0], random.Next(entry.Minimum, entry.Maximum + 1)));
        }

        return contents;
    }

    /// <summary>Draws different entries. Entries with more weight are drawn more often.</summary>
    private IEnumerable<LootEntry> Draw(int count) =>
        loot.Entries.OrderByDescending(entry => Math.Pow(random.NextDouble(), 1.0 / entry.Weight)).Take(count);
}
