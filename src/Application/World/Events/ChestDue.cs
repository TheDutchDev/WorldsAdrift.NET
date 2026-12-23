using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Events;

/// <summary>It is time for a new chest in the place of an emptied one.</summary>
public sealed record ChestDue(Island Island, PrefabSpot Spot);
