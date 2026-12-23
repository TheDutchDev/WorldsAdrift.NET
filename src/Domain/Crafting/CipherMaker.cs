using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Turns unwanted designs into ciphers.</summary>
public sealed class CipherMaker(IItemCatalog items, Random random)
{
    /// <summary>The numbers that the last large update brought. It did not name the highest rarity, so that one gets the same as the one below.</summary>
    private static readonly Dictionary<Rarity, int[]> Changes = new()
    {
        [Rarity.Common] = [3, -3],
        [Rarity.Uncommon] = [5, -3, -2],
        [Rarity.Rare] = [7, -4, -3],
        [Rarity.Exotic] = [8, -5, -3],
        [Rarity.Legendary] = [8, -5, -3],
    };

    /// <summary>Returns null when the schematic is no design, or when there are no ciphers for its group.</summary>
    public ItemStack? MakeFrom(Schematic schematic)
    {
        if (schematic.Design is not { } design || items.Find($"{schematic.Group}Cipher") is not { } type)
        {
            return null;
        }

        string[] stats = [.. design.Stats.Keys];
        random.Shuffle(stats);
        return new ItemStack(type)
        {
            Cipher = new Cipher(
                schematic.Group,
                design.Rarity,
                stats.Zip(Changes[design.Rarity]).ToDictionary(change => change.First, change => change.Second)),
        };
    }
}
