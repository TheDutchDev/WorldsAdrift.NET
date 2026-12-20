using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts chests with loot on the island. An emptied chest disappears, and comes back much later.</summary>
public sealed class StockChests(
    GameWorld world, WorldStage stage, IIslandLayouts layouts, LootDealer dealer, IWorldEventQueue queue, ResourceOptions options)
    : IEventHandler<WorldStarted>, IEventHandler<PlaceVacated>, IEventHandler<ChestDue>
{
    public void Handle(WorldStarted @event)
    {
        foreach (PrefabSpot spot in layouts.For(world.Island.Prefab).Chests)
        {
            Place(spot);
        }
    }

    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is ChestEntity { Contents.IsEmpty: true } chest)
        {
            stage.Remove(chest);
            queue.EnqueueAfter(options.DepositRegrowth, new ChestDue(chest.Spot));
        }
    }

    public void Handle(ChestDue @event) => Place(@event.Spot);

    private void Place(PrefabSpot spot) => stage.Add(id => new ChestEntity(id, spot, dealer.Fill()));
}
