namespace WorldsAdrift.Domain.World.Projectiles;

/// <summary>What an explosion does to everything around it.</summary>
/// <param name="Cause">Who is behind it, or null when nobody is.</param>
/// <param name="DamageToPlayers">In points of health, for someone right where it explodes.</param>
/// <param name="DamageToOthers">The same for ships and other things.</param>
/// <param name="ReachToPlayers">How far the explosion harms players, in metres.</param>
/// <param name="ReachToOthers">How far it harms other things, in metres.</param>
public sealed record Blast(PlayerEntity? Cause, int DamageToPlayers, int DamageToOthers, float ReachToPlayers, float ReachToOthers);
