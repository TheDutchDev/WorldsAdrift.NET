using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Domain.Characters;

/// <summary>Where a player was when leaving the game.</summary>
/// <param name="Position">Where the player stood.</param>
/// <param name="HasLeftHaven">Whether the player is done with the island for new players.</param>
public sealed record Whereabouts(WorldPosition Position, bool HasLeftHaven);
