using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class RegisterAtReviver(Revivers revivers) : IEventHandler<EntityUsed>
{
    public void Handle(EntityUsed @event)
    {
        if (@event.Target is ReviverEntity reviver)
        {
            revivers.Register(@event.Session, reviver);
        }
    }
}
