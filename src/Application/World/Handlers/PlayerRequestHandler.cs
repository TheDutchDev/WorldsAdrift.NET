using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Handles what a client asks for through one component of its own player.</summary>
public abstract class PlayerRequestHandler(ComponentId request, WorldSessions sessions) : IEventHandler<ComponentUpdateReceived>
{
    public void Handle(ComponentUpdateReceived @event)
    {
        if (@event.Update.Id == request && sessions.FindOwner(@event) is { } session)
        {
            Handle(session, @event.Update);
        }
    }

    protected abstract void Handle(PlayerSession session, ComponentPayload update);
}
