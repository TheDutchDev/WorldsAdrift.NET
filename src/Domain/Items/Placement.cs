namespace WorldsAdrift.Domain.Items;

/// <summary>How an item can be put down in the world.</summary>
/// <param name="Kind">What it becomes.</param>
/// <param name="Prefab">What it looks like once it stands there.</param>
/// <param name="SecondsToPlace">How long a player has to hold the button.</param>
public sealed record Placement(PlacementKind Kind, string Prefab, float SecondsToPlace);
