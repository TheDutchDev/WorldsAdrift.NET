using Improbable.Corelibrary.Transforms;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Moving;

namespace WorldsAdrift.GameSchema;

internal sealed class MovementProtocol : IMovementProtocol
{
    public Movement ReadMovement(ComponentPayload update)
    {
        var transform = (TransformState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return new Movement(
            transform.localPosition.HasValue ? transform.localPosition.Value.ToPosition() : null,
            transform.localRotation.HasValue ? transform.localRotation.Value.ToRotation() : null);
    }
}
