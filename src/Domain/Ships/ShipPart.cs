using System.Numerics;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>A ship part that someone built.</summary>
/// <param name="Type">What it is.</param>
/// <param name="Design">What makes it different from others of its type, or null when nothing does.</param>
/// <param name="Materials">What it is made of. The first material determines what it looks like.</param>
public sealed record ShipPart(ShipPartType Type, Design? Design, IReadOnlyList<ItemStack> Materials)
{
    public const string ResilienceStat = "hpStat";
    public const string LiftStat = "lift";

    private const float Lightest = 1;
    private const float Drag = 0.1f;
    private const float Friction = 0.6f;
    private const int ToughnessPerResilience = 20;

    /// <summary>The corners of a deck, in units of a hull drawing. Other parts have a fixed shape.</summary>
    public IReadOnlyList<Vector3> Corners { get; init; } = [];

    public IReadOnlyList<Item> Contents { get; init; } = [];

    public int Fuel { get; init; }

    /// <summary>Who is registered. Only for a personal reviver.</summary>
    public Registration? Owner { get; init; }

    /// <summary>From 0 to 1. Only a personal reviver uses it.</summary>
    public float Charge { get; init; } = 1;

    /// <summary>How much damage it has.</summary>
    public int Damage { get; init; }

    /// <summary>How much damage it can take.</summary>
    public int Toughness => (int)MathF.Round(
        Math.Max(1, Design?.Stats.GetValueOrDefault(ResilienceStat) ?? Type.Resilience) * Improvement(ResilienceStat) * ToughnessPerResilience);

    /// <summary>The weight in kilograms that it can carry.</summary>
    public float Lift => Type.Lift * Improvement(LiftStat);

    /// <summary>How well its materials lose heat.</summary>
    public float Cooling => MaterialEffects.CoolingOf(Type, Materials);

    public string Prefab => Type.WoodenPrefab is { } wooden && Materials is [{ Type.Category: ItemType.Wood }, ..] ? wooden : Type.Prefab;

    /// <summary>In kilograms.</summary>
    public float Mass => MathF.Max(Lightest, Type.Heaviness * Density * Materials.Sum(material => material.Weight));

    /// <summary>Better designs need more material, but weigh less for it. The last number is a guess, the others were measured.</summary>
    private float Density => Design?.Rarity switch
    {
        null or Rarity.Common => 1,
        Rarity.Uncommon => 0.875f,
        Rarity.Rare => 0.7777f,
        Rarity.Exotic => 0.7083f,
        _ => 0.65f,
    };

    /// <summary>One of its qualities, with what the materials add. Parts that are all the same have none.</summary>
    public float? FindStat(string name) => Design is { } design && design.Stats.TryGetValue(name, out int value) ? value * Improvement(name) : null;

    public float Stat(string name) => FindStat(name) ?? 0;

    /// <summary>What it looks like to other things.</summary>
    public IReadOnlyList<CollisionPart> Shape => this switch
    {
        { IsDeckOfHull: true } => [DeckBetween(Corners)],
        { Type.Kit: { } kit, Design: { } design } => kit.ShapeOf(design.Modules),
        _ => Type.Shape,
    };

    public BodyModel Body => new(Type.Id, Mass, Drag, Friction, Shape);

    private float Improvement(string stat) => 1 + MaterialEffects.BonusOn(stat, Type, Materials);

    private static CollisionPart DeckBetween(IReadOnlyList<Vector3> corners)
    {
        const float thickness = 0.16f;
        CollisionPart flat = CollisionPart.Around([.. corners.Select(corner => corner * Hull.Scale)]);
        return flat with { Size = flat.Size + new Vector3(0, thickness, 0) };
    }

    /// <summary>Whether it came with the frame.</summary>
    public bool IsDeckOfHull => Corners.Count > 0;

    /// <summary>Whether the other can be built in the same way, from the same materials.</summary>
    public bool IsBuiltLike(ShipPart other) =>
        Type.Id == other.Type.Id
        && IsDeckOfHull == other.IsDeckOfHull
        && IsSameDesign(Design, other.Design)
        && Materials.Select(KindOf).SequenceEqual(other.Materials.Select(KindOf));

    /// <summary>Whether that schematic leads to a part like this.</summary>
    public bool IsBuiltFrom(Schematic schematic) =>
        schematic.Product is ShipPartProduct product && product.Part.Id == Type.Id && IsSameDesign(Design, schematic.Design);

    private static bool IsSameDesign(Design? one, Design? other) => one is null ? other is null : one.IsSameAs(other);

    private static (string Type, int Quality) KindOf(ItemStack material) => (material.Type.Id, material.Quality);
}
