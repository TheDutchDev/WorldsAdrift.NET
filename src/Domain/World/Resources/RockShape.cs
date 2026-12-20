namespace WorldsAdrift.Domain.World.Resources;

public sealed record RockShape(string Variant, IReadOnlyList<Hollow> Hollows);
