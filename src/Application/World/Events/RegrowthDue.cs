using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Events;

/// <param name="Spot">Where something has to grow again.</param>
/// <param name="Remains">What is left of the previous one, if anything.</param>
public sealed record RegrowthDue(Spot Spot, Domain.World.WorldEntity? Remains = null);
