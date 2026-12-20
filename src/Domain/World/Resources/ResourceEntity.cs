using System.Numerics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that consists of one raw material.</summary>
public abstract class ResourceEntity(EntityId id, Prefab prefab, WorldPosition position, Quaternion rotation, Material material)
    : WorldEntity(id, prefab, position, rotation)
{
    public Material Material { get; } = material;
}
