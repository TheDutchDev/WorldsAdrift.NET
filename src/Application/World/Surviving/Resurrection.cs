using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Damaging;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Travelling;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>Brings the dead back, on their own ship or in a revival chamber.</summary>
public sealed class Resurrection(
    WorldStage stage,
    Arrivals arrivals,
    Ferry ferry,
    Revivers revivers,
    FarRevivals farRevivals,
    DamageControl damages,
    IHealthProtocol health,
    IReviverProtocol protocol,
    IEventBus events)
{
    /// <summary>What a revival without any charge does to every part of the ship. A guess.</summary>
    private const float ShockShare = 0.25f;

    /// <summary>Without a reviver that stands on a ship, the player comes back in a chamber.</summary>
    public void ReviveAboard(PlayerSession session)
    {
        if (revivers.Of(session.Player.Character.Uid) is not { Attachment: { } attachment } reviver)
        {
            ReviveNearby(session);
            return;
        }

        PlayerEntity player = session.Player;
        if (player.Health.IsAlive)
        {
            return;
        }

        bool isEnough = reviver.Discharge(player.Position.HorizontalDistanceTo(attachment.Ship.Position));
        Wake(player, () => ferry.TakeAboard(session, reviver));
        stage.Update(reviver, protocol.Describe(reviver), protocol.ShowRevival(isEnough));
        if (!isEnough)
        {
            Shock(attachment.Ship);
        }

        events.Publish(new ShipsChanged());
    }

    public void ReviveNearby(PlayerSession session) =>
        ReviveInChamber(session, () => arrivals.Near(session.Player.Position, session.Player.HasLeftHaven));

    /// <summary>When the player did that too often, the nearest chamber has to do.</summary>
    public void ReviveElsewhere(PlayerSession session)
    {
        if (session.Player.Health.IsAlive || !farRevivals.TryUse(session.Player.Character.Uid))
        {
            ReviveNearby(session);
            return;
        }

        ReviveInChamber(session, () => arrivals.Far(session.Player.Position, session.Player.HasLeftHaven));
    }

    public RevivalOptions OptionsOf(CharacterUid character) =>
        new(revivers.Of(character), farRevivals.LeftFor(character), farRevivals.NextFor(character));

    /// <summary>A chamber does not serve players who are registered elsewhere.</summary>
    private void ReviveInChamber(PlayerSession session, Func<IslandEntity> choose)
    {
        if (!session.Player.Health.IsAlive)
        {
            Wake(session.Player, () => ferry.Take(session, choose()));
            revivers.Release(session.Player.Character.Uid);
        }
    }

    private void Wake(PlayerEntity player, Action carry)
    {
        player.Health.Restore();
        carry();
        stage.Update(player, health.Describe(player.Health));
    }

    private void Shock(ShipEntity ship)
    {
        foreach (ShipPartEntity part in ship.Parts.ToArray())
        {
            damages.Harm(part, (int)(part.Condition.Most * ShockShare));
        }
    }
}
