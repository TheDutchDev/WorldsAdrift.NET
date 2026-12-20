using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.Ships;

/// <summary>What all ship parts of one type have in common.</summary>
/// <param name="Id">The id of the part, which is also that of its schematic when there is only one.</param>
/// <param name="Prefab">What it looks like in the world.</param>
/// <param name="Resilience">How much it can take, from 0 to 100.</param>
public sealed record ShipPartType(
    string Id, string Name, ShipPartKind Kind, string Prefab, string Icon, int Resilience, string Description)
{
    /// <summary>What it looks like when it is made of wood, or null when that makes no difference.</summary>
    public string? WoodenPrefab { get; init; }

    /// <summary>The weight in kilograms that it can carry.</summary>
    public int Lift { get; init; }

    /// <summary>The space it takes, in metres.</summary>
    public CollisionPart Block { get; init; } = new(CollisionShape.Box, Vector3.Zero, Quaternion.Identity, Vector3.One);

    /// <summary>The room for items in it, or null when it cannot hold any.</summary>
    public InventoryGrid? Storage { get; init; }
}
