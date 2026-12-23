namespace WorldsAdrift.Domain.World.Lore;

/// <summary>A piece of an old writing, which players find in chests and collect in their log book.</summary>
/// <param name="Id">Names the piece.</param>
/// <param name="PiecesInSet">How many pieces the whole writing has.</param>
/// <param name="Text">What it says.</param>
public sealed record LorePiece(LoreId Id, int PiecesInSet, string Text)
{
    /// <summary>What the last large update made of it.</summary>
    private const int Increase = 5;

    /// <summary>
    /// What it teaches who collects it. The amounts are those of the original, but which writing had which amount is unknown.
    /// Here longer writings are worth more, because they are harder to complete.
    /// </summary>
    public int Knowledge => Increase * PiecesInSet switch
    {
        <= 1 => 15,
        <= 3 => 25,
        <= 7 => 50,
        _ => 100,
    };
}
