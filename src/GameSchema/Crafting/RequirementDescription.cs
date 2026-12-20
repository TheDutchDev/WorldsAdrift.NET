using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.GameSchema.Crafting;

/// <summary>Describes one slot of a schematic. The property names are those of the client's CraftingItemData.</summary>
internal sealed record RequirementDescription(int Id, string Name, string IconId, string Component, string Description, int AmountRequired)
{
    public string CustomizationCategory { get; } = string.Empty;

    public static RequirementDescription Of(Requirement requirement, int slot) =>
        new(slot, requirement.Material, requirement.Icon, requirement.Component, Description: string.Empty, requirement.Amount);
}
