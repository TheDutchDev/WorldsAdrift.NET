namespace WorldsAdrift.Domain.World.Weather;

/// <summary>How a wall turns ships into its own direction.</summary>
/// <param name="Least">The least it turns with, in newton metre.</param>
/// <param name="Most">The most it turns with, in newton metre.</param>
/// <param name="ShortestPhase">The least time in seconds before it becomes stronger or weaker.</param>
/// <param name="LongestPhase">The most time in seconds before it becomes stronger or weaker.</param>
public sealed record Twist(float Least, float Most, float ShortestPhase, float LongestPhase)
{
    /// <summary>How much of a difference in strength disappears every second.</summary>
    public const float Eagerness = 0.5f;

    /// <summary>The cosine of the angle to the wall at which it begins to ease.</summary>
    public const float EasingFrom = 0.7f;

    /// <summary>The cosine of the angle to the wall at which it stops.</summary>
    public const float EasingTo = 0.98f;

    /// <summary>How much of it is left for a ship that is already turned, from 0 to 1.</summary>
    public static float Easing(float cosine) => Math.Clamp((EasingTo - cosine) / (EasingTo - EasingFrom), 0, 1);
}
