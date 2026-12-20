using Bossa.Travellers.Player;
using Improbable.Collections;
using Improbable.Corelib.Math;
using Improbable.Corelibrary.Transforms;
using Improbable.Corelibrary.Transforms.Teleport;
using Improbable.Math;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Surviving;
using WorldsAdrift.Domain.World;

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
            .. request.respawnDone.Select(_ => RevivalRequest.Arrive),
        ];
    }

    public ComponentPayload Describe(Health health) =>
        Payload.Of(new HealthState.Update().SetHealth(health.Points).SetAlive(health.IsAlive));

    public ComponentPayload ShowDeathScreen(Health health) => Payload.Of(new RespawnState.Update()
        .SetDeathCount(health.Deaths)
        .AddShowDeathScreen(new ShowDeathScreen(new Option<ReviverData>())));

    public IReadOnlyList<ComponentPayload> Carry(PlayerEntity player, WorldEntity ground) =>
    [
        Payload.Of(new TeleportRequestState.Update()
            .SetLocalPosition(new Vector3d(player.Position.X, player.Position.Y, player.Position.Z))
            .SetLocalRotation(Quaternion.Identity)
            .SetParent(new Option<Parent>())
            .SetRequest(player.Journeys)),
        Payload.Of(new RespawnState.Update()
            .SetTeleportRequest(player.Journeys)
            .SetWaitingRespawnParent(ground.Id.ToGame())
            .SetWaitingRespawn(true)),
    ];

    public ComponentPayload Welcome() =>
        Payload.Of(new RespawnState.Update().SetWaitingRespawn(false).AddOnRespawn(new OnRespawn()));
}
