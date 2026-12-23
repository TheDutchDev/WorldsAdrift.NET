using WorldsAdrift.Application.World;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeInteractionProtocol : IInteractionProtocol
{
    /// <summary>What the next update uses.</summary>
    public EntityId? Used { get; set; }

    public Purpose Purpose { get; set; }

    /// <summary>The shipyard whose ship the next update takes apart.</summary>
    public EntityId? Reclaimed { get; set; }

    /// <summary>Whether the next update ends the use of something.</summary>
    public bool IsReleased { get; set; }

    public IReadOnlyList<EntityUse> ReadUsed(ComponentPayload update) => Used is { } used ? [new EntityUse(used, Purpose)] : [];

    public IReadOnlyList<EntityId> ReadReclaimed(ComponentPayload update) => Reclaimed is { } reclaimed ? [reclaimed] : [];

    public bool ReadReleased(ComponentPayload update) => IsReleased;

    public ComponentPayload Occupied(WorldEntity entity, PlayerEntity player, Purpose purpose) => new(new ComponentId(1210), []);

    public ComponentPayload Vacated() => new(new ComponentId(1210), []);

    public ComponentPayload Withdrawn() => new(new ComponentId(1210), []);

    public ComponentPayload DescribeUse(PlayerEntity player) => new(new ComponentId(1212), []);
}
