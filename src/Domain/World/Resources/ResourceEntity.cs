using System.Numerics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that consists of one raw material.</summary>
public abstract class ResourceEntity(EntityId id, Prefab prefab, WorldPosition position, Quaternion rotation, Material material)
    : WorldEntity(id, prefab, position, rotation), IScannable
{
    public Material Material { get; } = material;

    public ScanText Describe() =>
        new(Material.Type.Name, $"{Material.Type.Category}\nQuality: {Material.Quality}\n{Material.Type.Description}".TrimEnd());
}
