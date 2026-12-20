using System.Numerics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>A tree, or a part that was cut off. The physics program knows which sections hang together and does the cutting.</summary>
public abstract class TreeEntity(EntityId id, TreeSpecies species, Material wood, WorldPosition position, Quaternion rotation, int sections)
    : ResourceEntity(id, new Prefab(species.Id), position, rotation, wood)
{
    public TreeSpecies Species { get; } = species;

    /// <summary>The sections that are still there, one bit for each.</summary>
    public int Sections { get; set; } = sections;

    public int SectionCount => BitOperations.PopCount((uint)(Sections & Species.AllSections));
}
