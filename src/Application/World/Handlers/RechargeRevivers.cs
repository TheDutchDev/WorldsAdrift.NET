using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>Personal revivers get their charge from a shipyard.</summary>
public sealed class RechargeRevivers(GameWorld world, WorldStage stage, IReviverProtocol protocol, IEventBus events)
    : IEventHandler<SecondPassed>
{
    /// <summary>From empty to full. A guess.</summary>
    private static readonly TimeSpan TimeToFill = TimeSpan.FromMinutes(20);

    public void Handle(SecondPassed @event)
    {
        foreach (ReviverEntity reviver in world.Entities.OfType<ReviverEntity>().Where(reviver => reviver.Attachment?.Ship.Dock is not null))
        {
            if (reviver.Recharge((float)(@event.Elapsed / TimeToFill)))
            {
                stage.Update(reviver, protocol.Describe(reviver));
                SaveWhenFull(reviver);
            }
        }
    }

    private void SaveWhenFull(ReviverEntity reviver)
    {
        if (reviver.Charge >= 1)
        {
            events.Publish(new ShipsChanged());
        }
    }
}
