namespace WorldsAdrift.Domain.Items;

/// <summary>What using up an item does to a player. Besides food, this is how bandages work.</summary>
/// <param name="Health">How many points of health it gives.</param>
/// <param name="SecondsToEat">How long a player has to hold the button.</param>
public sealed record Meal(int Health, float SecondsToEat);
