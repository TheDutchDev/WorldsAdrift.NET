using System.Text.Json.Serialization;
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
    public const string ResilienceStat = "hpStat";

    public const float FullStat = 100;

    /// <summary>What the client divides the hit points of a fixed schematic by, to get a share of the bar.</summary>
    private const int FullResilience = 2000;

    [JsonPropertyName("uUID")]
    public string UniqueId => SchematicId;

    public float BaseHp { get; private init; }

    public IReadOnlyDictionary<string, float> BaseStats { get; private init; } = new Dictionary<string, float>();

    public int Rarity { get; private init; }

    public IReadOnlyList<object> CipherSlots { get; } = [];

    public bool Unlearnable { get; private init; }

    public IReadOnlyDictionary<string, string> Modules { get; private init; } = new Dictionary<string, string>();

    /// <summary>The drawing of a ship frame.</summary>
    public string? HullData { get; private init; }

    public static SchematicDescription Of(Schematic schematic) => new(
        schematic.Id,
        schematic.Title,
        CategoryOf(schematic.Place),
        schematic.Group,
        schematic.Product.Icon,
        schematic.Product.Description,
        (int)schematic.TimeToCraft.TotalSeconds,
        schematic.Product.Amount,
        [.. schematic.Requirements.Select(RequirementDescription.Of)])
    {
        BaseHp = schematic switch
        {
            { Design: { } design } => design.Stats.GetValueOrDefault(ResilienceStat),
            { Product: ShipPartProduct product } => product.Part.Resilience * FullResilience / 100f,
            _ => 0,
        },
        BaseStats = schematic.Design?.Stats.Where(stat => stat.Key != ResilienceStat)
            .ToDictionary(stat => stat.Key, stat => (float)stat.Value) ?? [],
        Rarity = (int)(schematic.Design?.Rarity ?? Domain.Crafting.Rarity.Common),
        Modules = schematic.Design?.Modules ?? new Dictionary<string, string>(),
        Unlearnable = !schematic.IsCommon,
        HullData = schematic.Product is ShipFrameProduct frame ? Convert.ToBase64String(frame.Design.Hull.Data) : null,
    };

    /// <summary>The client's names for the places to craft.</summary>
    private static string CategoryOf(CraftingPlace place) => place switch
    {
        CraftingPlace.AssemblyStation => "CraftingStation",
        CraftingPlace.Shipyard => "Shipyard",
        CraftingPlace.Fire => "Cooking",
        CraftingPlace.Loom => "Clothing",
        _ => "Personal",
    };
}
