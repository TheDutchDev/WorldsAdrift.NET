using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;

namespace WorldsAdrift.Application.Social;

public sealed class ForgetMembership(SocialService social) : IEventHandler<CharacterDeleted>
{
    public void Handle(CharacterDeleted @event) => social.Change(register =>
    {
        register.Forget(@event.Character);
        return true;
    });
}
