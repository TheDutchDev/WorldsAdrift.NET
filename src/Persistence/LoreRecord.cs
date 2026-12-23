using WorldsAdrift.Domain.World.Lore;

namespace WorldsAdrift.Persistence;

internal sealed record LoreRecord(string Title, int Number, int PiecesInSet, string Text)
{
    public LorePiece ToPiece() => new(new LoreId(Title, Number), PiecesInSet, Text);
}
