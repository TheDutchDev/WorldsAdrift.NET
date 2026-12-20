using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Ships;

/// <summary>The skeleton of a ship that someone built.</summary>
public sealed record ShipFrame(string Name, Hull Hull, IReadOnlyList<ItemStack> Materials)
{
    /// <summary>In kilograms.</summary>
    public float Mass => Materials.Sum(material => material.Weight);
}
