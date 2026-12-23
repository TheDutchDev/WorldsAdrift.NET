using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Questing;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class RememberQuests(WorldSessions sessions, IQuestProtocol protocol, IQuestRepository repository)
    : IEventHandler<ComponentUpdateReceived>, IEventHandler<CharacterDeleted>
{
    public void Handle(ComponentUpdateReceived @event)
    {
        if (@event.Update.Id == PlayerComponents.Quests && sessions.FindOwner(@event) is { Player: { } player })
        {
            player.Quests = protocol.ReadProgress(@event.Update, player.Quests);
            repository.Save(player.Character.Uid, player.Quests);
        }
    }

    public void Handle(CharacterDeleted @event) => repository.Delete(@event.Character);
}
