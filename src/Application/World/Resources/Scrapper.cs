using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Application.World.Resources;

/// <summary>Turns unwanted designs into ciphers, and old junk and other schematics into metal.</summary>
public sealed class Scrapper(IItemCatalog items, CipherMaker ciphers, Random random)
{
    private const int MetalPerCell = 4;

    /// <summary>Returns null when it cannot be turned into anything.</summary>
    public ItemStack? Scrap(ItemStack stack)
    {
        if (stack.Schematic is null && stack.Type.Category != ItemType.Salvage)
        {
            return null;
        }

        if (stack.Schematic is { } schematic && ciphers.MakeFrom(schematic) is { } cipher)
        {
            return cipher;
        }

        ItemType[] metals = [.. items.Types.Where(type => type.Category == ItemType.Metal)];
        return new ItemStack(random.GetItems(metals, 1)[0], stack.Type.Width * stack.Type.Height * MetalPerCell);
    }
}
