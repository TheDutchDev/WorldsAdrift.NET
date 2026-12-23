using System.Text.Json.Serialization;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Ships;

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
    public const float FullStat = 100;

    /// <summary>What the client divides the hit points of a fixed schematic by, to get a share of the bar.</summary>
    private const int FullResilience = 2000;

    [JsonPropertyName("uUID")]
    public string UniqueId => SchematicId;

    public float BaseHp { get; private init; }

    public IReadOnlyDictionary<string, float> BaseStats { get; private init; } = new Dictionary<string, float>();

    public int Rarity { get; private init; }

    /// <summary>Null hides the slots, for things that have no use for ciphers.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, string>>? CipherSlots { get; private init; }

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
        [.. schematic.Requirements.Select((requirement, slot) => RequirementDescription.Of(requirement, slot, schematic.DyeFor(slot)))])
    {
        BaseHp = schematic switch
        {
            { Design: { } design } => design.Stats.GetValueOrDefault(ShipPart.ResilienceStat),
            { Product: ShipPartProduct product } => product.Part.Resilience * FullResilience / 100f,
            _ => 0,
        },
        BaseStats = schematic.Design?.Stats.Where(stat => stat.Key != ShipPart.ResilienceStat)
            .ToDictionary(stat => stat.Key, stat => (float)stat.Value) ?? [],
        Rarity = (int)(schematic.Design?.Rarity ?? Domain.Crafting.Rarity.Common),
        Modules = schematic.Design?.Modules ?? new Dictionary<string, string>(),
        CipherSlots = schematic.Invention is null ? null : [.. schematic.Ciphers.Select(ClientCiphers.InSlot)],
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
