namespace WorldsAdrift.Domain.Items;

/// <summary>What all items of one kind have in common.</summary>
/// <param name="Id">The id by which the client knows the item.</param>
/// <param name="Width">The number of grid columns an unrotated item takes.</param>
/// <param name="Height">The number of grid rows an unrotated item takes.</param>
public sealed record ItemType(string Id, string Name, string Category, string Icon, int Width, int Height, int StackLimit = 1)
{
    public WearableSlot Slot { get; init; }

    public bool FitsHotBar { get; init; }

    /// <summary>What others see in the hand of a player who selects the item, or null when there is nothing to see.</summary>
    public string? HeldPrefab { get; init; }

    public string Description { get; init; } = string.Empty;

    public int Rarity { get; init; }

    /// <summary>The properties a new item of this type starts with.</summary>
    public IReadOnlyDictionary<string, string> Properties { get; init; } = new Dictionary<string, string>();

    /// <summary>Recipes ask for either one exact material, or any material of a category.</summary>
    public bool CountsAs(string material) => Id == material || Category == material;
}
