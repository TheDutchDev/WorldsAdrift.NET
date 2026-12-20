using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>A part of a tree that lies around. Once it is small enough it can be taken.</summary>
public sealed class FelledTreeEntity(EntityId id, TreeEntity origin, FelledPiece piece)
    : TreeEntity(id, origin.Species, origin.Material, piece.Position, piece.Rotation, piece.Sections), ISalvageable
{
    private const int MostSectionsToTake = 3;
    private const int WoodPerSection = 15;

    public override bool IsMovedByPhysics => true;

    public ItemStack? Yield => SectionCount <= MostSectionsToTake ? Material.Amount(SectionCount * WoodPerSection) : null;

    public bool Salvage() => false;
}
