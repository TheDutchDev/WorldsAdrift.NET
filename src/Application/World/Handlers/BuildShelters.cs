using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts up what players appear in, and the teleporter on the island for new players.</summary>
public sealed class BuildShelters(WorldStage stage) : IEventHandler<IslandExplored>
{
    public void Handle(IslandExplored @event)
    {
        IslandEntity island = @event.Island;
        if (@event.Layout.RevivalChamber is { } chamber)
        {
            island.Shelter = stage.Add(id => new RevivalChamberEntity(id, island, chamber));
        }

        if (island.Island.IsHaven)
        {
            island.Shelter = stage.Add(id => new WreckEntity(id, On(island, Haven.Wreck)));
            stage.Add(id => new HavenTeleporterEntity(id, On(island, Haven.Teleporter)));
        }
    }

    private static Spot On(IslandEntity island, Spot spot) =>
        spot with { Position = island.Position + (spot.Position - WorldPosition.Origin) };
}
