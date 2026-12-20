using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Events;

/// <summary>Somebody came near an island for the first time. It is still empty.</summary>
/// <param name="Island">The island.</param>
/// <param name="Layout">What belongs on it.</param>
public sealed record IslandExplored(IslandEntity Island, IslandLayout Layout);
