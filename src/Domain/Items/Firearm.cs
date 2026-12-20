namespace WorldsAdrift.Domain.Items;

/// <summary>What an item can do to others from a distance.</summary>
/// <param name="Ammunition">The item it shoots.</param>
/// <param name="Damage">How many points of health a normal hit costs.</param>
/// <param name="Range">In metres.</param>
public sealed record Firearm(string Ammunition, int Damage, float Range);
