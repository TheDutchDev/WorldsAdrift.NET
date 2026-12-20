using System.Numerics;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>A tree, or a part that was cut off.</summary>
public abstract class TreeEntity(EntityId id, TreeSpecies species, Material wood, WorldPosition position, Quaternion rotation, int sections)
    : ResourceEntity(id, new Prefab(species.Id), position, rotation, wood), IPhysicalBody
{
    public TreeSpecies Species { get; } = species;

    /// <summary>The sections that are still there, one bit for each.</summary>
    public int Sections { get; protected set; } = sections;

    public int SectionCount => BitOperations.PopCount((uint)(Sections & Species.AllSections));

    public BodyModel Body => Species.BodyOf(Sections);

    /// <summary>Returns the sections that came off, or 0 when nothing did.</summary>
    public int Cut(int section, bool isUpperHalf)
    {
        int fallen = Species.CutOff(Sections, section, isUpperHalf);
        Sections &= ~fallen;
        return fallen;
    }
}
