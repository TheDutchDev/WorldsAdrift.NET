using WorldsAdrift.Application.Characters;
using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Application.World.Surviving;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Characters are deleted outside the world, on other threads. Their ships are free from then on.</summary>
public sealed class ForgetRegistration(IWorldEventQueue queue, Fleet fleet, Revivers revivers)
    : IEventHandler<CharacterDeleted>, IEventHandler<RegistrationLapsed>
{
    public void Handle(CharacterDeleted @event) => queue.Enqueue(new RegistrationLapsed(@event.Character));

    public void Handle(RegistrationLapsed @event)
    {
        fleet.Recall(@event.Character);
        revivers.Release(@event.Character);
    }
}
