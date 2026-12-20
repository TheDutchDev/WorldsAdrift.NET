namespace WorldsAdrift.Application.World.Resources;

public sealed class ResourceOptions
{
    /// <summary>In the original game a storm replaced all deposits every one and a half to two hours.</summary>
    public TimeSpan DepositRegrowth { get; init; } = TimeSpan.FromMinutes(90);

    public TimeSpan TreeRegrowth { get; init; } = TimeSpan.FromMinutes(20);

    /// <summary>How long pieces of trees and rocks lie around.</summary>
    public TimeSpan DebrisLifetime { get; init; } = TimeSpan.FromMinutes(15);

    /// <summary>In the original game this differed between islands.</summary>
    public int MaterialQuality { get; init; } = 5;
}
