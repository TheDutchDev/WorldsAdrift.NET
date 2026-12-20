namespace WorldsAdrift.Domain.Items;

/// <summary>The top left cell of an item. A rotated item has its width and height swapped.</summary>
public readonly record struct GridPosition(int X, int Y, bool IsRotated = false);
