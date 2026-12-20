using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence.Catalogue;

/// <summary>A schematic makes either an item or a ship part.</summary>
internal sealed record SchematicRecord(
    string Id, string Title, string Group, int SecondsToCraft, IReadOnlyList<Requirement> Requirements)
{
    public string? Produces { get; init; }

    public int AmountProduced { get; init; } = 1;

    public string? BuildsPart { get; init; }

    public CraftingPlace Place { get; init; }

    public bool IsCommon { get; init; }

    public Schematic ToSchematic(IItemCatalog items, IShipPartCatalog parts) =>
        new(Id, Title, Group, TimeSpan.FromSeconds(SecondsToCraft), ProductFrom(items, parts), Requirements)
        {
            Place = Place,
            IsCommon = IsCommon,
        };

    private Product ProductFrom(IItemCatalog items, IShipPartCatalog parts)
    {
        if (Produces is not null && items.Find(Produces) is { } type)
        {
            return new ItemProduct(new ItemStack(type, AmountProduced));
        }

        return BuildsPart is not null && parts.Find(BuildsPart) is { } part
            ? new ShipPartProduct(part)
            : throw new InvalidDataException($"Schematic '{Id}' makes the unknown item or part '{Produces ?? BuildsPart}'.");
    }
}
