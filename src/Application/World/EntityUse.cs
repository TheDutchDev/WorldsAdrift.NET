using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>A player's wish to use something.</summary>
public sealed record EntityUse(EntityId Target, Purpose Purpose);
