using Bossa.Travellers.Items;
using Bossa.Travellers.Player;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.GameSchema.Ships;

internal sealed class LiftToolProtocol : ILiftToolProtocol
{
    public IReadOnlyList<EntityId> ReadLifted(ComponentPayload update) =>
        [.. ((PlacementToolPlayerState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data))
            .pickedUpEntityEvent.Select(lifted => lifted.entityId.ToDomain())];

    public IReadOnlyList<AttachRequest> ReadAttached(ComponentPayload update) =>
    [
        .. Read(update).placePart.Select(place => new AttachRequest(
            place.parentId.ToDomain(),
            new LocalPlace(place.localPosition.ToVector3(), place.rotation.ToRotation()),
            new LocalPlace(place.shipLocalPosition.ToVector3(), place.shipLocalRotation.ToRotation()),
            [.. place.vertices.Select(corner => corner.ToVector3())])),
    ];

    public IReadOnlyList<DropRequest> ReadDropped(ComponentPayload update) =>
        [.. Read(update).teleportPart.Select(drop => new DropRequest(drop.position.ToPosition(), drop.rotation.ToRotation()))];

    public bool ReadCancelled(ComponentPayload update) => Read(update).cancelPlacePart.Count > 0;

    public ComponentPayload Describe(PlayerEntity player) =>
        Payload.Of(new BuilderServerState.Update().SetCarryingPart(player.Lifting?.Id.ToGame() ?? NoEntity.Id));

    private static BuilderState.Update Read(ComponentPayload update) =>
        (BuilderState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
}
