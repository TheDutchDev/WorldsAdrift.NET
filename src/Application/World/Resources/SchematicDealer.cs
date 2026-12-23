using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Decides which schematics are found. Better ones are further away.</summary>
public sealed class SchematicDealer(ILootCatalog loot, ISchematicCatalog schematics, Designer designer, Random random)
{
    /// <summary>Otherwise the schematic can also belong to one of the tiers before it.</summary>
    private const double ChanceOfOwnTier = 0.7;

    /// <summary>Picks a schematic for something in a chest.</summary>
    /// <param name="entry">What it has to be.</param>
    /// <param name="tier">The tier of the region.</param>
    public Schematic For(LootEntry entry, int tier) =>
        entry.Schematic is null && entry.Design is null ? Draw(tier) : Make(entry.Schematic, entry.Design);

    private Schematic Draw(int tier)
    {
        int source = random.NextDouble() < ChanceOfOwnTier ? tier : random.Next(1, tier + 1);
        SchematicLoot found = random.Draw(loot.Schematics.Where(entry => entry.Tier == source), entry => entry.Weight, count: 1).Single();
        return Make(found.Schematic, found.Design);
    }

    private Schematic Make(string? id, DesignBrief? brief) => brief is not null
        ? designer.Create(brief)
        : schematics.Find(id!) ?? throw new InvalidOperationException($"The schematic '{id}' does not exist.");
}
