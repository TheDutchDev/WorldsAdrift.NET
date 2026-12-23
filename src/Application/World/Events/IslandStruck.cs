using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Lightning from below has struck an island for a while.</summary>
public sealed record IslandStruck(IslandEntity Island);
