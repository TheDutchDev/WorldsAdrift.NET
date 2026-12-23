using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Nobody came for the bag in time.</summary>
public sealed record BagExpired(BagEntity Bag);
