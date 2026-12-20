using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Holds the fuel for the engines.</summary>
public sealed class GeneratorEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation)
{
    public const int Capacity = 100;

    /// <summary>Engines use it a little at a time.</summary>
    public float Fuel { get; set; } = part.Fuel;

    /// <summary>How much more fits in it.</summary>
    public int Room => Math.Max(0, Capacity - (int)MathF.Ceiling(Fuel));

    public override ShipPart Part => base.Part with { Fuel = (int)MathF.Ceiling(Fuel) };
}
