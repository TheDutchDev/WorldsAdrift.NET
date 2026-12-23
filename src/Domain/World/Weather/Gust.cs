namespace WorldsAdrift.Domain.World.Weather;

/// <summary>A sudden blow against a ship.</summary>
/// <param name="Strength">In newton seconds.</param>
/// <param name="ShortestPause">The least time between two of them, in seconds.</param>
/// <param name="LongestPause">The most time between two of them, in seconds.</param>
public sealed record Gust(float Strength, float ShortestPause, float LongestPause);
