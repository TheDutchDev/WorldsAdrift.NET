using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <param name="Group">The heading in the client's list of schematics.</param>
public sealed record Schematic(
    string Id, string Title, string Group, TimeSpan TimeToCraft, ItemStack Product, IReadOnlyList<Requirement> Requirements);
