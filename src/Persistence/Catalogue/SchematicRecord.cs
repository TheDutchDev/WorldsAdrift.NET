using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Persistence.Catalogue;

internal sealed record SchematicRecord(
    string Id, string Title, string Group, int SecondsToCraft, string Produces, int AmountProduced, IReadOnlyList<Requirement> Requirements)
{
    public Schematic ToSchematic(IItemCatalog items)
    {
        ItemType product = items.Find(Produces) ?? throw new InvalidDataException($"Schematic '{Id}' makes the unknown item '{Produces}'.");
        return new Schematic(Id, Title, Group, TimeSpan.FromSeconds(SecondsToCraft), new ItemStack(product, AmountProduced), Requirements);
    }
}
