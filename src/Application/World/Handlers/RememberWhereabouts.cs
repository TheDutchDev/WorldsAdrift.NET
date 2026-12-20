using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Travelling;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Saves where players are now and then, for when the server stops without warning.</summary>
public sealed class RememberWhereabouts(WorldSessions sessions, IWhereaboutsRepository repository)
    : IEventHandler<HeartbeatDue>, IEventHandler<CharacterDeleted>
{
    public void Handle(HeartbeatDue @event)
    {
        foreach (PlayerSession session in sessions.All)
        {
            repository.Save(session.Player.Character.Uid, session.Player.Whereabouts);
        }
    }

    public void Handle(CharacterDeleted @event) => repository.Delete(@event.Character);
}
