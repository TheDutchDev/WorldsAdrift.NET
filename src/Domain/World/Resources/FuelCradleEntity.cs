using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Holds a fuel pod. The game's files call it an egg holder.</summary>
public sealed class FuelCradleEntity(EntityId id, Spot spot) : WorldEntity(id, new Prefab("EggHolder"), spot.Position, spot.Rotation)
{
    public Spot Spot { get; } = spot;
}
