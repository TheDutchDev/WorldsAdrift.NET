using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Moving;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeMovementProtocol : IMovementProtocol
{
    /// <summary>What the next update tells.</summary>
    public Movement Movement { get; set; } = new(null, null);

    public Movement ReadMovement(ComponentPayload update) => Movement;
}
