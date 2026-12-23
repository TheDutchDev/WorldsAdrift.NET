using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Application.World;

/// <summary>Keeps track of who uses what. A player uses one thing at a time, and it is used by one player.</summary>
public sealed class Occupancy(WorldStage stage, WorldSessions sessions, IInteractionProtocol protocol, IEventBus events)
{
    public void Begin(PlayerSession session, WorldEntity target, Purpose purpose)
    {
        PlayerEntity player = session.Player;
        if (target is not IOccupiable place || !place.IsFreeFor(player))
        {
            return;
        }

        End(session);
        place.User = player;
        player.Using = target;
        stage.Update(target, protocol.Occupied(target, player, purpose));
        stage.Update(player, protocol.DescribeUse(player));
        events.Publish(new PlaceOccupied(session, target, purpose));
    }

    public void End(PlayerSession session)
    {
        PlayerEntity player = session.Player;
        if (player.Using is not { } target)
        {
            return;
        }

        ((IOccupiable)target).User = null;
        player.Using = null;
        stage.Update(target, protocol.Vacated());
        stage.Update(player, protocol.DescribeUse(player));
        events.Publish(new PlaceVacated(session, target));
    }

    /// <summary>Sends away whoever uses something that is about to break or disappear.</summary>
    public void Clear(WorldEntity target)
    {
        if (sessions.All.FirstOrDefault(session => session.Player.Using == target) is { } session)
        {
            End(session);
        }
    }
}
