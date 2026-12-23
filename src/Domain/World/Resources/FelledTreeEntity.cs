using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>A part of a tree that lies around. Once it is small enough it can be taken.</summary>
public sealed class FelledTreeEntity(EntityId id, TreeEntity origin, int sections)
    : TreeEntity(id, origin.Species, origin.Material, origin.Position, origin.Rotation, sections), ISalvageable
{
    private const int MostSectionsToTake = 3;
    private const int WoodPerSection = 40;
    private const int FibersPerSection = 10;
    private const int BerriesPerSection = 10;

    public ItemStack? Yield => SectionCount <= MostSectionsToTake ? Material.Amount(SectionCount * WoodPerSection) : null;

    public IReadOnlyList<ByProduct> ByProducts =>
        [new("plantFiber", SectionCount * FibersPerSection), new("daccatBerries", SectionCount * BerriesPerSection)];

    public bool Salvage() => false;
}
