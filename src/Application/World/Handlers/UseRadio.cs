using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>A client also uses the radio once more by itself when its player walks away with the headphones on.</summary>
public sealed class UseRadio(WorldStage stage, IShipDeviceProtocol protocol) : IEventHandler<EntityUsed>
{
    public void Handle(EntityUsed @event)
    {
        if (@event.Target is RadioEntity radio && radio.Toggle(@event.Session.Player))
        {
            stage.Update(radio, protocol.Describe(radio));
        }
    }
}
