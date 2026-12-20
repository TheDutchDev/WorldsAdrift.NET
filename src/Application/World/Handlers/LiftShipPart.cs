using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Lets a player begin to move a ship part. It stays where it is until the player has chosen a new place.</summary>
public sealed class LiftShipPart(
    WorldSessions sessions, WorldStage stage, GameWorld world, ILiftToolProtocol protocol, LiftTool tool)
    : PlayerRequestHandler(PlayerComponents.Lifting, sessions)
{
    protected override void Handle(PlayerSession session, ComponentPayload update)
    {
        foreach (EntityId id in protocol.ReadLifted(update))
        {
            tool.Release(session.Player);
            if (world.Find(id) is ShipPartEntity { CanBeMoved: true } part && tool.ShipyardFor(session.Player, part.Position) is not null)
            {
                tool.Take(session.Player, part);
            }

            // A client that is not allowed to move the part stops when it hears this.
            stage.Update(session.Player, protocol.Describe(session.Player));
        }
    }
}
