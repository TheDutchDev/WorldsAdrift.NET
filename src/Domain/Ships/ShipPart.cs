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
    private const float Lightest = 1;
    private const float Drag = 0.1f;
    private const float Friction = 0.6f;

    /// <summary>The corners of a deck, in units of a hull drawing. Other parts have a fixed shape.</summary>
    public IReadOnlyList<Vector3> Corners { get; init; } = [];

    public IReadOnlyList<Item> Contents { get; init; } = [];

    public int Fuel { get; init; }

    public string Prefab => Type.WoodenPrefab is { } wooden && Materials is [{ Type.Category: ItemType.Wood }, ..] ? wooden : Type.Prefab;

    /// <summary>In kilograms.</summary>
    public float Mass => MathF.Max(Lightest, Materials.Sum(material => material.Weight));

    /// <summary>One of its qualities, from 0 to 100. Parts that are all the same have none.</summary>
    public int Stat(string name) => Design?.Stats.GetValueOrDefault(name) ?? 0;

    public BodyModel Body => new(Type.Id, Mass, Drag, Friction, [Corners.Count > 0 ? BlockAround(Corners) : Type.Block]);

    private static CollisionPart BlockAround(IReadOnlyList<Vector3> corners)
    {
        const float thickness = 0.16f;
        Vector3 lowest = corners.Aggregate(Vector3.Min) * Hull.Scale;
        Vector3 highest = corners.Aggregate(Vector3.Max) * Hull.Scale;
        return new CollisionPart(
            CollisionShape.Box, (lowest + highest) / 2, Quaternion.Identity, highest - lowest + new Vector3(0, thickness, 0));
    }
}
