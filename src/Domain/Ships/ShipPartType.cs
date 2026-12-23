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

    /// <summary>How many times as heavy it is as the materials in it.</summary>
    public int Heaviness { get; init; } = 1;

    /// <summary>What the materials in its slots do, besides the casing.</summary>
    public IReadOnlyList<SlotEffect> Effects { get; init; } = [];

    /// <summary>How much each slot counts for how well it loses heat. Empty for parts that do not get hot.</summary>
    public IReadOnlyList<float> CoolingShares { get; init; } = [];

    /// <summary>What it looks like to other things. Parts with modules get their shape from those.</summary>
    public IReadOnlyList<CollisionPart> Shape { get; init; } = [new(CollisionShape.Box, Vector3.Zero, Quaternion.Identity, Vector3.One)];

    /// <summary>The modules from which it is put together, or null when it is one piece.</summary>
    public ModuleKit? Kit { get; init; }

    /// <summary>Only for a panel.</summary>
    public PanelGrid? Panel { get; init; }

    /// <summary>The room for items in it, or null when it cannot hold any.</summary>
    public InventoryGrid? Storage { get; init; }
}
