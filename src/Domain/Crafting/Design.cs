namespace WorldsAdrift.Domain.Crafting;

/// <summary>The features of an engine, wing or gun of which no two are the same.</summary>
/// <param name="Rarity">How good it is.</param>
/// <param name="Modules">The shape of each of its modules.</param>
/// <param name="Stats">Its qualities, from 0 to 100.</param>
public sealed record Design(Rarity Rarity, IReadOnlyDictionary<string, string> Modules, IReadOnlyDictionary<string, int> Stats);
