namespace WorldsAdrift.Domain.World.Ships;

/// <summary>What has to be remembered about all ships of an island.</summary>
public sealed record StoredShips(IReadOnlyList<StoredShip> Ships, IReadOnlyList<StoredPart> LooseParts)
{
    public static StoredShips None { get; } = new([], []);
}
