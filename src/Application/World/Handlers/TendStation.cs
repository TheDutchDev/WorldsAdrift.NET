using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Crafting;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Inventories;
using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.World.Placed;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Prepares a station for the player who begins to use it, and returns the materials when that player is done.</summary>
public sealed class TendStation(WorldStage stage, ICraftingProtocol crafting, InventoryKeeper keeper)
    : IEventHandler<PlaceOccupied>, IEventHandler<PlaceVacated>
{
    public void Handle(PlaceOccupied @event)
    {
        if (@event.Place is StationEntity station)
        {
            Workbench workbench = station.Open(@event.Session.Player);
            stage.Update(station, crafting.Describe(workbench), crafting.Opened(@event.Session.Player, workbench));
        }
    }

    /// <summary>Something that is being crafted continues without the player.</summary>
    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is StationEntity { Workbench: { IsEmpty: false, IsCrafting: false } workbench } station)
        {
            workbench.ReturnAll();
            stage.Update(station, crafting.Describe(workbench));
            keeper.Commit(@event.Session);
        }
    }
}
