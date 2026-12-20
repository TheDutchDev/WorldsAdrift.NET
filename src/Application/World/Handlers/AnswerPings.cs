using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The client measures the delay of its connection this way.</summary>
public sealed class AnswerPings(WorldSessions sessions, IPingProtocol protocol, IClientGateway gateway)
    : IEventHandler<ComponentUpdateReceived>
{
    public void Handle(ComponentUpdateReceived @event)
    {
        if (sessions.FindOwner(@event) is { } session && protocol.Answer(@event.Update) is { } answer)
        {
            gateway.UpdateComponent(session.Client, session.Player.Id, answer);
        }
    }
}
