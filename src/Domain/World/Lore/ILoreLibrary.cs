namespace WorldsAdrift.Domain.World.Lore;

/// <summary>All old writings. It is empty when their texts were not installed.</summary>
public interface ILoreLibrary
{
    IReadOnlyCollection<LorePiece> Pieces { get; }

    LorePiece? Find(LoreId id);
}
