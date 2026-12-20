namespace WorldsAdrift.Host.World;

internal sealed class PhysicsOptions
{
    /// <summary>How often clients hear where moving things are. The default is that of the original servers.</summary>
    public TimeSpan UpdateInterval { get; init; } = TimeSpan.FromMilliseconds(50);
}
