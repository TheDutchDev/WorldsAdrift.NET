using WorldsAdrift.Application.Events;
using WorldsAdrift.Application.World.Events;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.Characters;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Application.World.Surviving;

/// <summary>Keeps track of who comes back where. A player has one personal reviver at most, and so one ship.</summary>
public sealed class Revivers(
    GameWorld world, WorldSessions sessions, WorldStage stage, IReviverProtocol protocol, IShipProtocol ships, IEventBus events)
{
    public ReviverEntity? Of(CharacterUid character) =>
        world.Entities.OfType<ReviverEntity>().FirstOrDefault(reviver => reviver.IsOf(character));

    /// <summary>The ship that belongs to a player, if it is in the world.</summary>
    public ShipEntity? ShipOf(CharacterUid character) => Of(character)?.Attachment?.Ship;

    /// <summary>Whoever used the reviver before no longer comes back there.</summary>
    public void Register(PlayerSession session, ReviverEntity reviver)
    {
        CharacterUid character = session.Player.Character.Uid;
        if (reviver.Attachment is null || reviver.IsOf(character))
        {
            return;
        }

        Release(character);
        if (reviver.Owner is { } previous)
        {
            Release(previous.Character);
        }

        reviver.Register(session.Player);
        Show(reviver);
        stage.Update(session.Player, protocol.Confirm(reviver), protocol.Report(session.Player, reviver));
        events.Publish(new ShipsChanged());
    }

    public void Release(CharacterUid character)
    {
        if (Of(character) is not { } reviver)
        {
            return;
        }

        reviver.Release();
        Show(reviver);
        if (Find(character) is { } player)
        {
            stage.Update(player, protocol.Dismiss(), protocol.Report(player, reviver: null));
        }

        events.Publish(new ShipsChanged());
    }

    /// <summary>Tells the owner, if that player is there, how the reviver is.</summary>
    public void Report(ReviverEntity reviver)
    {
        if (reviver.Owner is { } owner && Find(owner.Character) is { } player)
        {
            stage.Update(player, protocol.Report(player, reviver));
        }
    }

    private PlayerEntity? Find(CharacterUid character) =>
        sessions.All.Select(session => session.Player).FirstOrDefault(player => player.Character.Uid == character);

    private void Show(ReviverEntity reviver)
    {
        stage.Update(reviver, protocol.Describe(reviver));
        if (reviver.Attachment is { Ship: { } ship })
        {
            stage.Update(ship, ships.Describe(ship));
        }
    }
}
