using Improbable.Corelibrary.Transforms;
using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.GameSchema;

internal sealed class MovementProtocol : IMovementProtocol
{
    public ComponentPayload DescribePlace(PlayerEntity player) => Payload.Of(Transforms.ChangeOf(player));

    public Movement ReadMovement(ComponentPayload update)
    {
        var transform = (TransformState.Update)ComponentCodec.DeserializeUpdate(update.Id.Value, update.Data);
        return new Movement(
            transform.localPosition.HasValue ? transform.localPosition.Value.ToPosition() : null,
            transform.localRotation.HasValue ? transform.localRotation.Value.ToRotation() : null)
        {
            IsOnItsOwn = transform.parent is { HasValue: true, Value.HasValue: false },
        };
    }
}
