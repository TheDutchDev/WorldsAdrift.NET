using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>What it takes to build a hull. That depends on how it is drawn.</summary>
public static class FrameRecipe
{
    /// <summary>The id of every frame on a blueprint.</summary>
    public const string IdOnBlueprints = "shipFrame";

    private const string Group = "ships";
    private const float MetalPerBeamLength = 1;
    private const int MaterialPerDeck = 4;

    private static readonly TimeSpan TimeToCraft = TimeSpan.FromSeconds(20);

    /// <summary>A frame that was built before takes the same materials again. Its decks are separate parts then.</summary>
    public static Schematic For(ShipFrame frame) => new(
        IdOnBlueprints, frame.Name, Group, TimeToCraft, new ShipFrameProduct(new HullDesign(IdOnBlueprints, frame.Name, frame.Hull)),
        [.. frame.Materials.Select(material => new Requirement("Beams", ItemType.Metal, material.Amount, material.Type.Icon))])
    {
        Place = CraftingPlace.Shipyard,
    };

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
