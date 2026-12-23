using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Resources;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Application.World.Handlers;

/// <summary>The salvage tool chips away at a deposit. An explosion on it bursts it at once.</summary>
public sealed class BreakMetalDeposit(
    WorldStage stage, IMetalDepositProtocol protocol, ILodgingProtocol lodging, IEventBus events, IWorldEventQueue queue, ResourceOptions options,
    IslandRenewal renewal)
    : IEventHandler<EntityShot>, IEventHandler<Exploded>
{
    public void Handle(EntityShot @event)
    {
        if (@event.Target is MetalDepositEntity deposit && deposit.Hit(@event.Point))
        {
            stage.Relay(@event.Session, deposit, protocol.Splinter(deposit, @event.Point));
            ShowDamage(deposit);
        }
    }

    public void Handle(Exploded @event)
    {
        if (DepositAt(@event.Strike.Target) is not { IsBroken: false } deposit)
        {
            return;
        }

        while (deposit.Hit(@event.Strike.Place))
        {
        }

        stage.Update(deposit, protocol.Splinter(deposit, @event.Strike.Place));
        ShowDamage(deposit);
    }

    /// <summary>A piece that is still stuck in the rock counts as part of it.</summary>
    private static MetalDepositEntity? DepositAt(WorldEntity target) =>
        target as MetalDepositEntity ?? (target is DepositPieceEntity { IsLodged: true } piece ? piece.Support as MetalDepositEntity : null);

    private void ShowDamage(MetalDepositEntity deposit)
    {
        stage.Update(deposit, protocol.Describe(deposit));
        if (deposit.IsBroken)
        {
            Release(deposit);
            renewal.Await(deposit.Position, new RegrowthDue(deposit));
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
