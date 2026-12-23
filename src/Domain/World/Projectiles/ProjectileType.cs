namespace WorldsAdrift.Domain.World.Projectiles;

/// <summary>Something that explodes when it hits. These are the game's own numbers, in metres.</summary>
/// <param name="Prefab">What it looks like.</param>
/// <param name="Falls">Whether gravity pulls it down.</param>
/// <param name="ReachToPlayers">How far the explosion harms players.</param>
/// <param name="ReachToOthers">How far it harms other things.</param>
public sealed record ProjectileType(string Prefab, bool Falls, float ReachToPlayers, float ReachToOthers)
{
    public static ProjectileType CannonShell { get; } = new("cannonball01", Falls: true, ReachToPlayers: 5, ReachToOthers: 2);
}
