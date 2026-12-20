namespace WorldsAdrift.Domain.Items;

/// <summary>One of the things that can be found in a chest.</summary>
/// <param name="Item">An item type id, or a category of which any item will do.</param>
/// <param name="Minimum">The smallest amount.</param>
/// <param name="Maximum">The largest amount.</param>
/// <param name="Weight">How often it is found, compared to the others.</param>
public sealed record LootEntry(string Item, int Minimum, int Maximum, int Weight);
