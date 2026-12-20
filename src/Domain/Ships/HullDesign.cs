namespace WorldsAdrift.Domain.Ships;

/// <summary>A hull that a player can build.</summary>
public sealed record HullDesign(string Id, string Name, Hull Hull);
