using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something that players put down stands in the world, now or again.</summary>
public sealed record ItemPlaced(PlacedEntity Item);
