using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Persistence;

/// <summary>A schematic that only one character has.</summary>
internal sealed record DesignRecord(
    string Id, string Title, string Group, int SecondsToCraft, string Part, Design Design, IReadOnlyList<Requirement> Requirements)
{
    public IReadOnlyList<Cipher?> Ciphers { get; init; } = [];

    public static DesignRecord From(Schematic schematic) => new(
        schematic.Id, schematic.Title, schematic.Group, (int)schematic.TimeToCraft.TotalSeconds,
        ((ShipPartProduct)schematic.Product).Part.Id, schematic.Invention!, schematic.Requirements)
    {
        Ciphers = schematic.Ciphers,
    };

    /// <summary>Returns null when the part no longer exists.</summary>
    public Schematic? ToSchematic(IShipPartCatalog parts) => parts.Find(Part) is { } part
        ? new Schematic(Id, Title, Group, TimeSpan.FromSeconds(SecondsToCraft), new ShipPartProduct(part), Requirements)
        {
            Place = CraftingPlace.AssemblyStation,
            Invention = Design,
            Ciphers = Ciphers,
        }
        : null;
}
