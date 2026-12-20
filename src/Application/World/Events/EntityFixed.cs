using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something that could fall is now held by something else.</summary>
public sealed record EntityFixed(WorldEntity Entity);
