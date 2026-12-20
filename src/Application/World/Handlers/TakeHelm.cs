using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets the one who stands at the helm steer the ship.</summary>
public sealed class TakeHelm(WorldStage stage, IFlightProtocol protocol) : IEventHandler<PlaceOccupied>, IEventHandler<PlaceVacated>
{
    public void Handle(PlaceOccupied @event)
    {
        if (@event.Place is HelmEntity helm)
        {
            stage.Update(@event.Session.Player, protocol.DescribePiloting(helm));
        }
    }

    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is HelmEntity helm)
        {
            stage.Update(@event.Session.Player, protocol.DescribePiloting(helm: null));
            if (helm.Attachment is { Ship: { } ship })
            {
                ship.Steering = ship.Steering.WithoutPilot;
                stage.Update(ship, protocol.DescribeSteering(ship));
                stage.Update(helm, protocol.DescribeLevers(ship.Steering));
            }
        }
    }
}
