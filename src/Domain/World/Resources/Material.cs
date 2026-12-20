using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Resources;

/// <param name="Type">The raw material.</param>
/// <param name="Quality">From 1, the worst, to 10.</param>
public sealed record Material(ItemType Type, int Quality)
{
    public ItemStack Amount(int amount) => new(Type, amount, Type.Properties, Quality);
}
