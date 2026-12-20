using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>What it takes to build a hull. That depends on how it is drawn.</summary>
public static class FrameRecipe
{
    private const string Group = "ships";
    private const float MetalPerBeamLength = 1;
    private const int MaterialPerDeck = 4;

    private static readonly TimeSpan TimeToCraft = TimeSpan.FromSeconds(20);

    public static Schematic For(HullDesign design) => new(
        design.Id, design.Name, Group, TimeToCraft, new ShipFrameProduct(design),
        [
            new Requirement("Beams", ItemType.Metal, (int)MathF.Ceiling(design.Hull.BeamsLength * MetalPerBeamLength), "metals/Metal_Iron"),
            new Requirement("Decks", $"{ItemType.Wood}/{ItemType.Metal}", Math.Max(1, design.Hull.Decks.Count * MaterialPerDeck), "item_wood_or_metal_large"),
        ])
    {
        Place = CraftingPlace.Shipyard,
    };
}
