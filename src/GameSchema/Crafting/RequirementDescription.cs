using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>Describes one slot of a schematic. The property names are those of the client's CraftingItemData.</summary>
internal sealed record RequirementDescription(int Id, string Name, string IconId, string Component, string Description, int AmountRequired)
{
    /// <summary>What colours it. Without that, the client closes the slot for it.</summary>
    public string CustomizationCategory { get; private init; } = string.Empty;

    public static RequirementDescription Of(Requirement requirement, int slot, string? dye) =>
        new(slot, requirement.Material, requirement.Icon, requirement.Component, Description: string.Empty, requirement.Amount) { CustomizationCategory = dye ?? string.Empty };
}
