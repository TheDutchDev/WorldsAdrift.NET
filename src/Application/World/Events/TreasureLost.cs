using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A chest of the Marauders has been there for long enough.</summary>
public sealed record TreasureLost(TreasureEntity Treasure);
