namespace WorldsAdrift.Domain.Items;

/// <summary>The cells of an inventory. What a player carries has one unusable row, between the backpack and the belt below it.</summary>
public sealed record InventoryGrid(int Width, int Height, int? SeparatorRow = null)
{
    public static InventoryGrid Personal { get; } = new(Width: 10, Height: 18, SeparatorRow: 14);

    public bool Contains(GridArea area) =>
        new GridArea(0, 0, Width, Height).Contains(area) && (SeparatorRow is not { } row || !area.Overlaps(new GridArea(0, row, Width, 1)));

    /// <summary>All places for an item, in the order in which the client looks for a free one.</summary>
    public IEnumerable<GridPosition> PositionsFor(ItemType type) =>
        from isRotated in new[] { false, true }
        from y in Enumerable.Range(0, Height)
        from x in Enumerable.Range(0, Width)
        let position = new GridPosition(x, y, isRotated)
        where Contains(GridArea.Of(type, position))
        select position;
}
