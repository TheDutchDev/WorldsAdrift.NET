using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeLoreLibrary : ILoreLibrary
{
    public IReadOnlyCollection<LorePiece> Pieces { get; init; } =
        [new LorePiece(new LoreId("Diary", 1), PiecesInSet: 2, "Day one."), new LorePiece(new LoreId("Diary", 2), PiecesInSet: 2, "Day two.")];

    public LorePiece? Find(LoreId id) => Pieces.FirstOrDefault(piece => piece.Id == id);
}
