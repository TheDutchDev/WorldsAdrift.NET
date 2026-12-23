using Bossa.Travellers.Player;
using Bossa.Travellers.Rope;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.GameSchema;

internal sealed class HandlingProtocol(GameComponentStore components) : IHandlingProtocol
{
    /// <summary>The client tells only what changed about the rope, so this looks at everything it told so far.</summary>
    public RopePull? RopeOf(PlayerEntity player)
    {
        RopeControlPointsData rope = components.ValueOf<RopeControlPoints.Data>(player, PlayerComponents.Rope).Value;
        int last = rope.points.Count - 1;
        if (!rope.attached || last < 1 || !rope.dynamicPoints.Exists(point => point.index == last))
        {
            return null;
        }

        DynamicRopePoint hook = rope.dynamicPoints.Find(point => point.index == last);
        return new RopePull(
            hook.attachedEntityId.ToDomain(), hook.localPosition.ToVector3(), rope.points[last - 1].ToPosition(), rope.tension);
    }

    public IReadOnlyList<Shove> ReadShoves(ComponentPayload update)
    {
        var pushing = (PlayerPushingState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return
        [
            .. from pushed in pushing.playerPushingDataEvent
               from frame in pushed.frameData
               from force in frame.forces
               select new Shove(
                   force.entityId.ToDomain(),
                   force.worldImpulse.ToVector3(),
                   force.localContactPoint.ToVector3(),
                   frame.playerVelocity.ToVector3()),
        ];
    }
}
