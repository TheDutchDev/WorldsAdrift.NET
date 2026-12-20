namespace WorldsAdrift.Application.World.Events;

/// <summary>It is time for everything that does not have to happen at every step of the physics.</summary>
/// <param name="Elapsed">The time since the last one. About a second.</param>
public sealed record SecondPassed(TimeSpan Elapsed);
