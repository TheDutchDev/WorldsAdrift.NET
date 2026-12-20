using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Something has been lying around for so long that it disappears.</summary>
public sealed record DebrisDue(WorldEntity Debris);
