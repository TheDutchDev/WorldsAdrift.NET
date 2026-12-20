namespace WorldsAdrift.Domain.Crafting;

/// <summary>One slot of a schematic.</summary>
/// <param name="Component">What the material becomes, such as "Casing".</param>
/// <param name="Material">An item type id, or a category of items.</param>
public sealed record Requirement(string Component, string Material, int Amount, string Icon);
