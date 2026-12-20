using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class PopulateIsland(WorldStage stage, ResourceNursery nursery)
    : IEventHandler<IslandExplored>, IEventHandler<RegrowthDue>
{
    public void Handle(IslandExplored @event)
    {
        IslandEntity island = @event.Island;
        IslandLayout layout = @event.Layout;
        foreach (PrefabSpot tree in layout.Trees)
        {
            nursery.Plant(tree, island.Island.Quality);
        }

        foreach (Spot deposit in layout.FuelDeposits)
        {
            nursery.PlaceDeposit(deposit, island.Island.Quality);
        }

        foreach (MetalDepositSpot deposit in layout.MetalDeposits)
        {
            nursery.PlaceDeposit(deposit, island.Island.Metals.GetValueOrDefault(deposit.Metal, island.Island.Quality));
        }

        foreach ((int index, PrefabSpot databank) in layout.Databanks.Index())
        {
            var name = new DatabankId($"{island.Prefab.Name}/{index}");
            island.Databanks.Add(stage.Add(id => new DatabankEntity(id, name, island, databank)));
        }
    }

    public void Handle(RegrowthDue @event)
    {
        stage.Remove(@event.Previous.Remains);
        nursery.PlaceDeposit(@event.Previous.Spot, @event.Previous.Material.Quality);
    }
}
