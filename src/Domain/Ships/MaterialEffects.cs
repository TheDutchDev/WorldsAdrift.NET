using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Ships;

/// <summary>What the materials in the slots of a schematic do. Slots can still be empty.</summary>
public static class MaterialEffects
{
    /// <summary>What they add to a quality, as a share of it.</summary>
    public static float BonusOn(string stat, ShipPartType part, IReadOnlyList<ItemStack?> materials) => part.Effects
        .Append(SlotEffect.Casing)
        .Where(effect => effect.Stat == stat)
        .Sum(effect => materials.ElementAtOrDefault(effect.Slot) is { } material ? effect.Strength * material.TraitOf(effect.Trait) : 0);

    /// <summary>How well the part loses heat. The quality of the materials does not matter for that.</summary>
    public static float CoolingOf(ShipPartType part, IReadOnlyList<ItemStack?> materials) =>
        part.CoolingShares.Zip(materials, (share, material) => share * (material?.Type.Cooling ?? 0)).Sum();
}
