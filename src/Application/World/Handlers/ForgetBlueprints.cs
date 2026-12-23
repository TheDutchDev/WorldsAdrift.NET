using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ForgetBlueprints(IBlueprintRepository blueprints) : IEventHandler<CharacterDeleted>
{
    public void Handle(CharacterDeleted @event) => blueprints.Delete(@event.Character);
}
