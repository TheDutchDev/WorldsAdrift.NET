using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class ForgetHullDesigns(IHullDesignRepository designs) : IEventHandler<CharacterDeleted>
{
    public void Handle(CharacterDeleted @event) => designs.Delete(@event.Character);
}
