using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something was put in or taken out of a container.</summary>
public sealed record ContentsChanged(WorldEntity Container);
