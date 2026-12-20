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

/// <summary>Every death is followed by one journey back, so the number of deaths also numbers the journeys.</summary>
internal sealed class HealthProtocol : IHealthProtocol
{
    public int ReadDamage(ComponentPayload update) =>
        ((ImpactState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data)).impact.Sum(impact => impact.damage);

    public IReadOnlyList<RevivalRequest> ReadRevival(ComponentPayload update)
    {
        var request = (RespawnClientState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. request.respawnAtNearestAncientRespawner.Select(_ => RevivalRequest.Revive),
            .. request.respawnAtRandomAncientRespawner.Select(_ => RevivalRequest.Revive),
            .. request.respawnDone.Select(_ => RevivalRequest.Arrive),
        ];
    }

    public ComponentPayload Describe(Health health) =>
        Payload.Of(new HealthState.Update().SetHealth(health.Points).SetAlive(health.IsAlive));

    public ComponentPayload ShowDeathScreen(Health health) => Payload.Of(new RespawnState.Update()
        .SetDeathCount(health.Deaths)
        .AddShowDeathScreen(new ShowDeathScreen(new Option<ReviverData>())));

    public IReadOnlyList<ComponentPayload> Revive(Health health, WorldPosition place, WorldEntity ground) =>
    [
        Payload.Of(new TeleportRequestState.Update()
            .SetLocalPosition(new Vector3d(place.X, place.Y, place.Z))
            .SetLocalRotation(Quaternion.Identity)
            .SetParent(new Option<Parent>())
            .SetRequest(health.Deaths)),
        Payload.Of(new RespawnState.Update()
            .SetTeleportRequest(health.Deaths)
            .SetWaitingRespawnParent(ground.Id.ToGame())
            .SetWaitingRespawn(true)),
    ];

    public ComponentPayload Welcome() =>
        Payload.Of(new RespawnState.Update().SetWaitingRespawn(false).AddOnRespawn(new OnRespawn()));
}
