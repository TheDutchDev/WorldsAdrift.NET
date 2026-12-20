using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Scanning;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ForgetKnowledge(IKnowledgeRepository knowledge) : IEventHandler<CharacterDeleted>
{
    public void Handle(CharacterDeleted @event) => knowledge.Delete(@event.Character);
}
