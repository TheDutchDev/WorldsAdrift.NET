using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Flying;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Frees the radios of a player who leaves the game.</summary>
public sealed class HangUpRadio(WorldSessions sessions, WorldStage stage, GameWorld world, IShipDeviceProtocol protocol)
    : IEventHandler<ClientDisconnected>
{
    public void Handle(ClientDisconnected @event)
    {
        if (sessions.Find(@event.Client) is not { Player: { } player })
        {
            return;
        }

        foreach (RadioEntity radio in world.Entities.OfType<RadioEntity>().Where(radio => radio.User == player))
        {
            radio.Toggle(player);
            stage.Update(radio, protocol.Describe(radio));
        }
    }
}
