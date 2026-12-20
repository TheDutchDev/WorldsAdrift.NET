using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Events;

/// <param name="Previous">What was used up.</param>
public sealed record RegrowthDue(IRegrowing Previous);
