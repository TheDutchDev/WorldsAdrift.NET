namespace WorldsAdrift.Application.World.Creatures;

public sealed class CreatureOptions
{
    /// <summary>How long it takes before another creature takes the place of a dead one. In the original they had to breed.</summary>
    public TimeSpan TimeToReplace { get; init; } = TimeSpan.FromMinutes(15);
}
