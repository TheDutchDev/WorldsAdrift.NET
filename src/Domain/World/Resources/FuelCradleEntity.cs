using WorldsAdrift.Domain.World.Islands;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Holds a fuel pod. The game's files call it an egg holder.</summary>
public sealed class FuelCradleEntity(EntityId id, Spot spot, BodyModel body)
    : WorldEntity(id, new Prefab("EggHolder"), spot.Position, spot.Rotation), IPhysicalBody
{
    public Spot Spot { get; } = spot;

    public BodyModel Body { get; } = body;
}
