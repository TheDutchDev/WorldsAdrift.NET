using Improbable.Collections;
using Improbable.Corelibrary.Transforms;
using Improbable.Math;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Mounted;
using WorldsAdrift.Domain.World.Ships;
using Rotation = System.Numerics.Quaternion;

namespace WorldsAdrift.GameSchema;

/// <summary>Tells the client where something is. Parts of a ship are described from what they stand on, so that they move along.</summary>
internal static class Transforms
{
    /// <summary>The client can give a place on the parent a name. This is the parent's own origin.</summary>
    private const string Origin = "";

    public static TransformState.Data Of(WorldEntity entity)
    {
        (WorldPosition position, Rotation rotation, Option<Parent> parent) = PlaceOf(entity);
        return new TransformState.Data(
            position.ToFixedPoint(),
            rotation.ToPacked(),
            parent,
            pivot: new Vector3d(0, 0, 0),
            velocity: new Vector3f(0, 0, 0),
            angularVelocity: new Vector3f(0, 0, 0),
            isSleeping: false,
            timestamp: (float)entity.SecondsMoved);
    }

    public static TransformState.Update ChangeOf(WorldEntity entity, bool isAtRest)
    {
        (WorldPosition position, Rotation rotation, Option<Parent> parent) = PlaceOf(entity);
        TransformState.Update update = new TransformState.Update()
            .SetLocalPosition(position.ToFixedPoint())
            .SetLocalRotation(rotation.ToPacked())
            .SetIsSleeping(isAtRest)
            .SetTimestamp((float)entity.SecondsMoved);
        return entity is ShipPartEntity ? update.SetParent(parent) : update;
    }

    /// <summary>The client counts the time of its own player.</summary>
    public static TransformState.Update ChangeOf(PlayerEntity player)
    {
        (WorldPosition position, Rotation rotation, Option<Parent> parent) = PlaceOf(player);
        return new TransformState.Update()
            .SetLocalPosition(position.ToFixedPoint())
            .SetLocalRotation(rotation.ToPacked())
            .SetParent(parent);
    }

    /// <summary>Seen from what carries it along, or else from the middle of the world.</summary>
    public static (WorldPosition Position, Rotation Rotation, Option<Parent> Parent) PlaceOf(WorldEntity entity) =>
        entity switch
        {
            ShipPartEntity { Attachment: { } attachment } => On(attachment.Parent, attachment.OnParent),
            PlayerEntity { Footing: { } footing } => On(footing.Ship, footing.Place),
            MountedEntity { Anchor: { } anchor } mounted => On(anchor, mounted.Mount.OnParent),
            _ => (entity.Position, entity.Rotation, new Option<Parent>()),
        };

    private static (WorldPosition Position, Rotation Rotation, Option<Parent> Parent) On(WorldEntity parent, LocalPlace place) =>
        (WorldPosition.Origin + place.Position, place.Rotation, new Parent(parent.Id.ToGame(), Origin));
}
