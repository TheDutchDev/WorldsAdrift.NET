using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>How a player can come back to life.</summary>
/// <param name="Reviver">The player's own, or null when there is none.</param>
/// <param name="FarRevivals">How often the player can still choose a random island.</param>
/// <param name="NextFarRevival">When that becomes possible again, or null when it is possible now.</param>
public sealed record RevivalOptions(ReviverEntity? Reviver, int FarRevivals, DateTimeOffset? NextFarRevival);
