namespace WorldsAdrift.Application.World.Events;

/// <param name="Elapsed">The time since the last time.</param>
public sealed record PhysicsDue(TimeSpan Elapsed);
