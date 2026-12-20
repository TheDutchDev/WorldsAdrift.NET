using WorldsAdrift.Domain.World.Creatures;

namespace WorldsAdrift.Application.World.Events;

/// <summary>A herd that lost a creature gets a new one.</summary>
public sealed record CreatureDue(Herd Herd);
