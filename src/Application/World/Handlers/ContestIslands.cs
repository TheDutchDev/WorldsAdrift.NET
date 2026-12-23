using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Decides on which islands alliances can build towers: where players can fight each other, except where most of them begin.</summary>
public sealed class ContestIslands(GameWorld world, WorldOptions options) : IEventHandler<WorldStarted>
{
    /// <summary>The tier of the Remnants.</summary>
    private const int ContestedTier = 3;

    /// <summary>The tier of the Badlands.</summary>
    private const int LawlessTier = 4;

    public void Handle(WorldStarted @event)
    {
        int lowest = options.WarRules == WarRules.Everywhere ? ContestedTier : LawlessTier;
        foreach (IslandEntity island in world.Islands)
        {
            island.IsContested = island.Island.Tier >= lowest;
        }
    }
}
