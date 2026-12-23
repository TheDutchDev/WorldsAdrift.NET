using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>
/// Lets a player begin to move a ship part. It stays where it is until the player has chosen a new place. The client already
/// shows the part as lifted. When that is not allowed it finds out when it puts the part down, because then nothing happens.
/// </summary>
public sealed class LiftShipPart(
    WorldSessions sessions, GameWorld world, ILiftToolProtocol protocol, LiftTool tool)
    : PlayerRequestHandler(PlayerComponents.Lifting, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        if (protocol.ReadCancelled(update))
        {
            tool.Release(session.Player);
        }

        foreach (EntityId id in protocol.ReadLifted(update))
        {
            tool.Release(session.Player);
            if (world.Find(id) is ShipPartEntity { CanBeMoved: true } part && tool.ShipyardFor(session.Player, part.Position) is not null)
            {
                tool.Take(session.Player, part);
            }
        }
    }
}
