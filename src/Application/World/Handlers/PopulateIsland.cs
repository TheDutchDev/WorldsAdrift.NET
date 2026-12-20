using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class PopulateIsland(GameWorld world, WorldStage stage, ResourceNursery nursery, IIslandLayouts layouts)
    : IEventHandler<WorldStarted>, IEventHandler<RegrowthDue>
{
    public void Handle(WorldStarted @event)
    {
        stage.Add(id => new GlobalEntity(id));
        IslandLayout layout = layouts.For(world.Island.Prefab);
        foreach (PrefabSpot tree in layout.Trees)
        {
            nursery.Plant(tree);
        }

        foreach (Spot deposit in layout.FuelDeposits.Concat(layout.MetalDeposits))
        {
            nursery.PlaceDeposit(deposit);
        }
    }

    public void Handle(RegrowthDue @event)
    {
        if (@event.Remains is { } remains)
        {
            stage.Remove(remains);
        }

        nursery.PlaceDeposit(@event.Spot);
    }
}
