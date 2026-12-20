using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class SoundHorn(WorldStage stage, IShipDeviceProtocol protocol, TimeProvider time) : IEventHandler<EntityUsed>
{
    public void Handle(EntityUsed @event)
    {
        if (@event.Target is HornEntity horn && horn.Sound(time.GetUtcNow()))
        {
            stage.Update(horn, protocol.SoundHorn());
        }
    }
}
