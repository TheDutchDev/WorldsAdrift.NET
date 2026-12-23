namespace WorldsAdrift.Domain.Crafting;

/// <param name="Title">What the schematic is called.</param>
/// <param name="Modules">The shapes that belong to that name.</param>
internal sealed record DesignName(string Title, IReadOnlyDictionary<string, string> Modules);
