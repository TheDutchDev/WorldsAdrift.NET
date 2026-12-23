namespace WorldsAdrift.Application.World.Resources;

public sealed class ResourceOptions
{
    /// <summary>
    /// The time between the storms below an island, which bring back what is used up. It was one and a half to two hours, until the
    /// last large update made them come twice as often.
    /// </summary>
    public TimeSpan ShortestCalm { get; init; } = TimeSpan.FromMinutes(45);

    public TimeSpan LongestCalm { get; init; } = TimeSpan.FromMinutes(60);

    public TimeSpan TreeRegrowth { get; init; } = TimeSpan.FromMinutes(20);

    /// <summary>How long pieces of trees and rocks lie around.</summary>
    public TimeSpan DebrisLifetime { get; init; } = TimeSpan.FromMinutes(15);
}
