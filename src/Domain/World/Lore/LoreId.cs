namespace WorldsAdrift.Domain.World.Lore;

/// <summary>Names one piece of an old writing.</summary>
/// <param name="Title">The writing to which it belongs.</param>
/// <param name="Number">Its place in that writing, from 1.</param>
public readonly record struct LoreId(string Title, int Number);
