using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A player pressed the use key on something.</summary>
public sealed record EntityUsed(PlayerSession Session, WorldEntity Target, Purpose Purpose = Purpose.Operate);
