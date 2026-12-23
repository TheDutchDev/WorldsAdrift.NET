using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Shooting;

/// <summary>What the player behind a gun does.</summary>
/// <param name="Target">Where the player looks, or null when that did not change.</param>
/// <param name="Fires">Whether the player pulls the trigger.</param>
public sealed record GunnerInput(WorldPosition? Target, bool Fires);
