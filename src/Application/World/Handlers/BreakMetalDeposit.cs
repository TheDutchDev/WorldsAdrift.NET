using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

public sealed class BreakMetalDeposit(
    WorldStage stage, IMetalDepositProtocol protocol, ILodgingProtocol lodging, IEventBus events, IWorldEventQueue queue, ResourceOptions options)
    : IEventHandler<EntityShot>
{
    public void Handle(EntityShot @event)
    {
        if (@event.Target is not MetalDepositEntity deposit || !deposit.Hit(@event.Point))
        {
            return;
        }

        stage.Relay(@event.Session, deposit, protocol.Splinter(deposit, @event.Point));
        stage.Update(deposit, protocol.Describe(deposit));
        if (deposit.IsBroken)
        {
            Release(deposit);
            queue.EnqueueAfter(options.DepositRegrowth, new RegrowthDue(deposit));
        }
    }

    private void Release(MetalDepositEntity deposit)
    {
        foreach (DepositPieceEntity piece in deposit.Pieces.Where(stage.Contains))
        {
            stage.Update(piece, lodging.Describe(piece));
            events.Publish(new CameLoose(piece.Id, piece.Body, BodyMotion.Still(piece.Position, piece.Rotation)));
            queue.EnqueueAfter(options.DebrisLifetime, new DebrisDue(piece));
        }
    }
}
