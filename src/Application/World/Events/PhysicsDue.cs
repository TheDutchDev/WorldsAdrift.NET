namespace WorldsAdrift.Application.World.Events;

/// <param name="Elapsed">The time since the last time.</param>
/// <param name="Moment">When it was due. Handling it can take longer when the world is busy.</param>
public sealed record PhysicsDue(TimeSpan Elapsed, DateTimeOffset Moment);
