using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Ships;

/// <summary>How the material in one slot of a schematic improves a quality of the part.</summary>
/// <param name="Slot">The slot, counted from 0.</param>
/// <param name="Stat">The quality.</param>
/// <param name="Trait">What the material has to be good at.</param>
/// <param name="Strength">What the best material adds, as a share of the quality.</param>
public sealed record SlotEffect(int Slot, string Stat, MaterialTrait Trait, float Strength)
{
    /// <summary>Every part lasts longer in a hard casing, which is always the first slot.</summary>
    public static SlotEffect Casing { get; } = new(Slot: 0, ShipPart.ResilienceStat, MaterialTrait.Hardness, Strength: 0.8974f);
}
