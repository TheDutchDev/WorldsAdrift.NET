using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class SwitchLamp(WorldStage stage, IShipDeviceProtocol protocol) : IEventHandler<EntityUsed>
{
    public void Handle(EntityUsed @event)
    {
        if (@event.Target is LampEntity lamp)
        {
            lamp.IsLit = !lamp.IsLit;
            stage.Update(lamp, protocol.Describe(lamp));
        }
    }
}
