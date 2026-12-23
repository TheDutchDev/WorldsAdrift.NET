namespace WorldsAdrift.Domain.World.Resources;

/// <summary>What comes along with what a hit gives.</summary>
/// <param name="Item">The id of the item type.</param>
/// <param name="Amount">How many of it.</param>
public readonly record struct ByProduct(string Item, int Amount);
