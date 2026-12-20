using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Placing;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Everyone who opens a shipyard may use it from then on.</summary>
public sealed class AdmitToShipyard(WorldStage stage, IShipyardProtocol protocol, PlacedItems placed) : IEventHandler<PlaceOccupied>
{
    public void Handle(PlaceOccupied @event)
    {
        if (@event.Place is not ShipyardEntity shipyard)
        {
            return;
        }

        stage.Update(@event.Session.Player, protocol.DescribeVisit(shipyard));
        if (shipyard.Admit(@event.Session.Player))
        {
            stage.Update(shipyard, protocol.Describe(shipyard));
            placed.Save();
        }
    }
}
