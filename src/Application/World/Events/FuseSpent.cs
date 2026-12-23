using WorldsAdrift.Domain.World.Mounted;

namespace WorldsAdrift.Application.World.Events;

/// <summary>It is time for a bomb to explode.</summary>
public sealed record FuseSpent(BombEntity Bomb);
