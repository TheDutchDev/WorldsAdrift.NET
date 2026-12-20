namespace WorldsAdrift.Domain.Items;

/// <summary>An amount of identical items.</summary>
public sealed record ItemStack(ItemType Type, int Amount, IReadOnlyDictionary<string, string> Properties, int Quality = 0)
{
    public ItemStack(ItemType type, int amount = 1) : this(type, amount, type.Properties)
    {
    }

    /// <summary>In kilograms.</summary>
    public float Weight => Type.Weight * Amount;

    public bool IsSameKindAs(ItemStack other) =>
        Type.Id == other.Type.Id
        && Quality == other.Quality
        && Properties.Count == other.Properties.Count
        && Properties.All(property => other.Properties.TryGetValue(property.Key, out string? value) && value == property.Value);
}
