using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Moving;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeMovementProtocol : IMovementProtocol
{
    /// <summary>What the next update tells.</summary>
    public Movement Movement { get; set; } = new(null, null);

    /// <summary>Where the player was last told to be.</summary>
    public Footing? Footing { get; private set; }

    public Movement ReadMovement(ComponentPayload update) => Movement;

    public ComponentPayload DescribePlace(PlayerEntity player)
    {
        Footing = player.Footing;
        return new ComponentPayload(PlayerComponents.Movement, []);
    }
}
