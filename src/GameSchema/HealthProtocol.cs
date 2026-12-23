using Bossa.Travellers.Player;
using Improbable.Collections;
using Improbable.Corelib.Math;
using Improbable.Corelibrary.Transforms;
using Improbable.Corelibrary.Transforms.Teleport;
using Improbable.Math;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.GameSchema.Ships;

namespace WorldsAdrift.GameSchema;

internal sealed class HealthProtocol : IHealthProtocol
{
    public int ReadDamage(ComponentPayload update) =>
        ((ImpactState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data)).impact.Sum(impact => impact.damage);

    public IReadOnlyList<RevivalRequest> ReadRevival(ComponentPayload update)
    {
        var request = (RespawnClientState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. request.respawnAtNearestAncientRespawner.Select(_ => RevivalRequest.ReviveNearby),
            .. request.respawnAtRandomAncientRespawner.Select(_ => RevivalRequest.ReviveElsewhere),
            .. request.respawnAtPersonalReviver.Select(_ => RevivalRequest.ReviveAboard),
            .. request.getReviverShipInfoRequest.Select(_ => RevivalRequest.AskForReviver),
            .. request.respawnDone.Select(_ => RevivalRequest.Arrive),
        ];
    }

    public ComponentPayload Describe(Health health) =>
        Payload.Of(new HealthState.Update().SetHealth(health.Points).SetAlive(health.IsAlive));

    public ComponentPayload ShowDeathScreen(PlayerEntity player, RevivalOptions options) => Payload.Of(new RespawnState.Update()
        .SetDeathCount(player.Health.Deaths)
        .SetRandomRespawnsRemaining(options.FarRevivals)
        .SetRandomRespawnResetTime(options.NextFarRevival?.ToUnixTimeMilliseconds() ?? 0)
        .AddShowDeathScreen(new ShowDeathScreen(ReviverProtocol.DataOf(player, options.Reviver))));

    public IReadOnlyList<ComponentPayload> Carry(PlayerEntity player, WorldEntity ground)
    {
        (WorldPosition position, System.Numerics.Quaternion rotation, Option<Parent> parent) = Transforms.PlaceOf(player);
        return
        [
            Payload.Of(new TeleportRequestState.Update()
                .SetLocalPosition(new Vector3d(position.X, position.Y, position.Z))
                .SetLocalRotation(rotation.ToGame())
                .SetParent(parent)
                .SetRequest(player.Journeys)),
            Payload.Of(new RespawnState.Update()
                .SetTeleportRequest(player.Journeys)
                .SetWaitingRespawnParent(ground.Id.ToGame())
                .SetWaitingRespawn(true)),
        ];
    }

    /// <summary>To the client, a journey without a destination means that the player steps off whatever carried the player.</summary>
    public ComponentPayload SetFree(PlayerEntity player) => Payload.Of(new TeleportRequestState.Update()
        .SetLocalPosition(new Option<Vector3d>())
        .SetLocalRotation(new Option<Improbable.Corelib.Math.Quaternion>())
        .SetParent(new Option<Parent>())
        .SetRequest(player.Journeys));

    public ComponentPayload Welcome() =>
        Payload.Of(new RespawnState.Update().SetWaitingRespawn(false).AddOnRespawn(new OnRespawn()));
}
