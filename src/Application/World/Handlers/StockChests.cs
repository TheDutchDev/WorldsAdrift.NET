using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Puts chests with loot on islands. An emptied chest disappears, and comes back with the next lightning from below.</summary>
public sealed class StockChests(
    WorldStage stage, LootDealer dealer, IslandRenewal renewal)
    : IEventHandler<IslandExplored>, IEventHandler<PlaceVacated>, IEventHandler<ChestDue>
{
    public void Handle(IslandExplored @event)
    {
        foreach (PrefabSpot spot in @event.Layout.Chests)
        {
            Place(@event.Island.Island, spot);
        }
    }

    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is ChestEntity { Contents.IsEmpty: true } chest)
        {
            stage.Remove(chest);
            renewal.Await(chest.Position, new ChestDue(chest.Island, chest.Spot));
        }
    }

    public void Handle(ChestDue @event) => Place(@event.Island, @event.Spot);

    private void Place(Island island, PrefabSpot spot) => stage.Add(id => new ChestEntity(id, island, spot, dealer.Fill(island)));
}
