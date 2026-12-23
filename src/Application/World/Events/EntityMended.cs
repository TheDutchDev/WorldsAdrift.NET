using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player holds the repair tool against something.</summary>
public sealed record EntityMended(PlayerSession Session, WorldEntity Target);
