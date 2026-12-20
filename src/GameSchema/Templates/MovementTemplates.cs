using Bossa.Travellers.Controls;
using Bossa.Travellers.Player;
using Bossa.Travellers.Rope;
using Improbable.Collections;
using Improbable.Corelib.Math;
using Improbable.Corelib.Metrics;
using Improbable.Corelibrary.Transforms;
using Improbable.Corelibrary.Transforms.Global;
using Improbable.Corelibrary.Transforms.Teleport;
using Improbable.Math;
using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema.Templates;

internal sealed class MovementTemplates : IComponentTemplates
{
    private const int PingPeriodMilliseconds = 1000;

    public void AddTo(ComponentTemplateCatalog catalog)
    {
        catalog.Add((WorldEntity entity) => new TransformState.Data(
            localPosition: entity.Position.ToFixedPoint(),
            localRotation: entity.Rotation.ToPacked(),
            parent: null,
            pivot: new Vector3d(0, 0, 0),
            velocity: new Vector3f(0, 0, 0),
            angularVelocity: new Vector3f(0, 0, 0),
            isSleeping: false,
            timestamp: 0), ByPhysicsIfMoving);
        catalog.Add((WorldEntity _) => new TransformHierarchyState.Data(children: []));
        catalog.Add((WorldEntity entity) => new GlobalTransformState.Data(
            entity.Position.ToCoordinates(), entity.Rotation.ToGame(), pivot: new Vector3d(0, 0, 0), timestamp: 0));
        catalog.AddForClient((PlayerEntity player) => new ClientAuthoritativePlayerState.Data(
            positionRelative: player.Position.ToVector3f(),
            rotationRelative: Quaternion.Identity,
            relativeTo: NoEntity.Id,
            relativeBias: 0,
            timestamp: 0,
            boneData: [],
            grounded: false,
            lastExecutedRequest: 0,
            knockedOut: false,
            isRelativeToShip: false,
            relativeToShipUid: NoEntity.Id.Id));
        catalog.Add((PlayerEntity _) => new PilotState.Data(
            drivingEntityId: NoEntity.Id,
            controlEntityId: NoEntity.Id,
            ControlVehicleType.None));
        catalog.AddForClient((PlayerEntity _) => new RopeControlPoints.Data(points: [], dynamicPoints: [], attached: false, tension: 0));
        catalog.AddForClient((PlayerEntity _) => new ImpactState.Data(dummy: 0));
        catalog.AddForClient((PlayerEntity _) => new PlayerPushingState.Data(frame: 0));
        catalog.AddForClient((PlayerEntity _) => new CharacterControlsData.Data(
            movementDirection: new Vector3d(0, 0, 0),
            lookDirection: new Vector3d(0, 0, 0),
            lookRotation: new Vector3d(0, 0, 0),
            sitKey: false,
            uiFocusKey: false,
            escapeKey: false,
            chatKey: false));
        AddTeleporting(catalog);
        AddLatency(catalog);
    }

    private static ComponentOwner ByPhysicsIfMoving(WorldEntity entity) =>
        entity.IsMovedByPhysics ? ComponentOwner.Physics : ComponentOwner.Server;

    private static void AddTeleporting(ComponentTemplateCatalog catalog)
    {
        catalog.Add((WorldEntity _) => new TeleportRequestState.Data(
            localPosition: new Option<Vector3d>(), localRotation: new Option<Quaternion>(), parent: new Option<Parent>(), request: 0));
        catalog.Add((WorldEntity _) => new TeleportAckState.Data(lastExecutedRequest: 0), ByPhysicsIfMoving);
    }

    private static void AddLatency(ComponentTemplateCatalog catalog)
    {
        catalog.AddForClient((PlayerEntity _) => new ClientPhysicsLatency.Data(roundTripMillis: 0, PingPeriodMilliseconds));
        catalog.Add((PlayerEntity _) => new ClientPhysicsLatencyReply.Data());
        catalog.AddForClient((PlayerEntity _) => new EngineLatency.Data(roundTripMillis: 0, PingPeriodMilliseconds));
        catalog.Add((PlayerEntity _) => new EngineLatencyReply.Data());
    }
}
