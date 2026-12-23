using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Ships;

/// <summary>The skeleton of a ship that someone built.</summary>
public sealed record ShipFrame(string Name, Hull Hull, IReadOnlyList<ItemStack> Materials)
{
    /// <summary>How much damage it can take.</summary>
    public const int Toughness = 2000;

    /// <summary>In kilograms.</summary>
    public float Mass => Materials.Sum(material => material.Weight);

    /// <summary>How much damage it has.</summary>
    public int Damage { get; init; }
}
