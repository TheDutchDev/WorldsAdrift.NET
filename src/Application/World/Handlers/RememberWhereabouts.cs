using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Travelling;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Saves where players are now and then, for when the server stops without warning.</summary>
public sealed class RememberWhereabouts(WorldSessions sessions, Logbook logbook)
    : IEventHandler<HeartbeatDue>, IEventHandler<CharacterDeleted>
{
    public void Handle(HeartbeatDue @event)
    {
        foreach (PlayerSession session in sessions.All)
        {
            logbook.Write(session.Player);
        }
    }

    public void Handle(CharacterDeleted @event) => logbook.Forget(@event.Character);
}
