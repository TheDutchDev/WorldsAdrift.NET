namespace WorldsAdrift.Domain.Crafting;

/// <summary>A design that is always the same.</summary>
/// <param name="Name">What the schematic is called.</param>
/// <param name="Modules">The shape of each of its modules.</param>
/// <param name="Stats">Its qualities, from 0 to 100.</param>
public sealed record DesignModel(string Name, IReadOnlyDictionary<string, string> Modules, IReadOnlyDictionary<string, int> Stats);
