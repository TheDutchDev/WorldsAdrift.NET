using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Events;

/// <summary>The time that it takes to build the ship has passed.</summary>
public sealed record BlueprintDue(ShipyardEntity Shipyard, BlueprintOrder Order);
