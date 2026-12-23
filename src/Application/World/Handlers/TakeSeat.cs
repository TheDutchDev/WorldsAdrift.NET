using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets a player sit down on a chair, and get up again.</summary>
public sealed class TakeSeat(WorldStage stage, IFlightProtocol protocol) : IEventHandler<PlaceOccupied>, IEventHandler<PlaceVacated>
{
    public void Handle(PlaceOccupied @event)
    {
        if (@event.Place is SeatEntity seat)
        {
            stage.Update(@event.Session.Player, protocol.DescribeSitting(seat));
        }
    }

    public void Handle(PlaceVacated @event)
    {
        if (@event.Place is SeatEntity)
        {
            stage.Update(@event.Session.Player, protocol.DescribeSitting(seat: null));
        }
    }
}
