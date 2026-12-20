using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>Describes a schematic. The property names are those of the client's SchematicData.</summary>
internal sealed record SchematicDescription(
    string SchematicId,
    string Title,
    string Category,
    string ItemType,
    string IconId,
    string Description,
    int TimeToCraft,
    int AmountToCraft,
    IReadOnlyList<RequirementDescription> CraftingRequirements)
{
    /// <summary>The client's name for schematics that are crafted with the gauntlet.</summary>
    private const string GauntletCategory = "Personal";

    public float BaseHp { get; } = 0;

    public IReadOnlyDictionary<string, float> BaseStats { get; } = new Dictionary<string, float>();

    public int Rarity { get; } = 0;

    public IReadOnlyList<object> CipherSlots { get; } = [];

    public bool Unlearnable { get; } = false;

    public IReadOnlyDictionary<string, string> Modules { get; } = new Dictionary<string, string>();

    public static SchematicDescription Of(Schematic schematic) => new(
        schematic.Id,
        schematic.Title,
        GauntletCategory,
        schematic.Group,
        schematic.Product.Type.Icon,
        schematic.Product.Type.Description,
        (int)schematic.TimeToCraft.TotalSeconds,
        schematic.Product.Amount,
        [.. schematic.Requirements.Select(RequirementDescription.Of)]);
}
