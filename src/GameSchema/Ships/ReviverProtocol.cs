using Bossa.Travellers.Player;
using Bossa.Travellers.Ship;
using Improbable.Collections;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shooting;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.Ships;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;
using EntityId = Improbable.EntityId;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class ReviverProtocol(Truce truce) : IReviverProtocol
{
    /// <summary>The client asks for this itself, so nothing depends on the order in which things arrive.</summary>
    public ComponentPayload Answer(PlayerEntity player, ReviverEntity? reviver) => Payload.Of(new RespawnState.Update()
        .AddGetReviverShipInfoResponse(new GetReviverShipInfoResponse(
            reviver?.Attachment is { Ship: { } ship } ? DescribeShip(ship) : new Option<ShipInfo>(),
            reviver?.Owner is { } owner ? InfoOf(reviver, owner) : new Option<ReviverInfo>(),
            DataOf(player, reviver))));

    public ComponentPayload Describe(ReviverEntity reviver) => Payload.Of(StateOf(reviver).ToUpdate());

    public ComponentPayload ShowRevival(bool isEnough) => Payload.Of(new RespawnPointState.Update()
        .AddNotifyPersonalReviverRespawn(new NotifyPersonalReviverRespawn(isPenalizedRespawn: !isEnough)));

    public ComponentPayload Confirm(ReviverEntity reviver) => Payload.Of(new RespawnState.Update()
        .AddRegisteredToReviver(new RegisteredToReviver(InfoOf(reviver, reviver.Owner!))));

    public ComponentPayload Dismiss() => Payload.Of(new RespawnState.Update().AddUnregisteredToReviver(new UnregisteredToReviver()));

    public ComponentPayload Report(PlayerEntity player, ReviverEntity? reviver) =>
        Payload.Of(new RespawnState.Update().AddUpdateDeathScreen(new UpdateDeathScreen(DataOf(player, reviver))));

    public static RespawnPointState.Data StateOf(ReviverEntity reviver) => new(
        NoEntity.Id,
        ownerPlayerCharacterUid: reviver.Owner?.Character.Value ?? string.Empty,
        ownerPlayerNameOld: reviver.Owner?.Name ?? string.Empty,
        stopWorkingAfter: 0,
        charge: reviver.Charge,
        ownerPlayerName: reviver.Owner?.Name ?? string.Empty,
        chargeCostCache: new Option<float>());

    /// <summary>The players to whom a ship belongs. Without any, it is open to everyone.</summary>
    public static ShipRegisteredCharactersState.Data OwnersOf(ShipEntity ship) => new(
        [.. ship.Parts.OfType<ReviverEntity>().Where(reviver => reviver.Owner is not null).Select(reviver => InfoOf(reviver, reviver.Owner!))],
        lastSyncTimestamp: new Option<long>());

    /// <summary>What the client needs to know before it can offer that way back.</summary>
    public static Option<ReviverData> DataOf(PlayerEntity player, ReviverEntity? reviver) => reviver is null
        ? new Option<ReviverData>()
        : new ReviverData(
            reviver.Id.ToGame(),
            reviver.Charge,
            reviver.Position.ToCoordinates(),
            docked: reviver.Attachment?.Ship.Dock is not null,
            neededCharge: ReviverEntity.CostOver(player.Position.HorizontalDistanceTo(reviver.Position)),
            attached: reviver.Attachment is not null);

    private static ReviverInfo InfoOf(ReviverEntity reviver, Registration owner) => new(
        reviver.Id.Value,
        new Option<EntityId>(reviver.Id.ToGame()),
        owner.Character.Value,
        reviver.Attachment is { } attachment ? attachment.Ship.Id.Value : new Option<long>());

    private ShipInfo DescribeShip(ShipEntity ship) => new(
        ship.Id.Value,
        new Option<EntityId>(ship.Id.ToGame()),
        lastLoginTimestamp: new Option<long>(),
        logoutTimestamp: new Option<long>(),
        actionTimestamp: new Option<long>(),
        isDocked: ship.Dock is not null,
        isInPve: truce.ProtectsPlayersAt(ship.Position));
}
