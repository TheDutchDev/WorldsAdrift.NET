namespace WorldsAdrift.Domain.Items;

/// <summary>A stack in an inventory. It is either on the grid or worn.</summary>
/// <param name="Position">The place on the grid, or null when the item is worn.</param>
public sealed record Item(int Id, ItemStack Stack, GridPosition? Position, int? HotBarSlot = null)
{
    /// <summary>Whether it is worn and turned on.</summary>
    public bool IsActive { get; init; }

    public bool IsWorn => Position is null;

    public bool Covers(GridArea area) => Position is { } position && GridArea.Of(Stack.Type, position).Overlaps(area);
}
