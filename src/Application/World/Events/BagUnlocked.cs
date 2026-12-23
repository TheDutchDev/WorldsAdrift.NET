using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>From now on, everyone can open the bag.</summary>
public sealed record BagUnlocked(BagEntity Bag);
