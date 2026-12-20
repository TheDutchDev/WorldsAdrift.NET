using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;

namespace WorldsAdrift.Unit.World;

internal sealed class FakeLiftToolProtocol : ILiftToolProtocol
{
    /// <summary>What the next update takes.</summary>
    public EntityId? Lifted { get; set; }

    /// <summary>Where the next update puts it on a ship.</summary>
    public AttachRequest? Attached { get; set; }

    /// <summary>Where the next update puts it on the ground.</summary>
    public DropRequest? Dropped { get; set; }

    public IReadOnlyList<EntityId> ReadLifted(ComponentPayload update) => Lifted is { } lifted ? [lifted] : [];

    public IReadOnlyList<AttachRequest> ReadAttached(ComponentPayload update) => Attached is { } attached ? [attached] : [];

    public IReadOnlyList<DropRequest> ReadDropped(ComponentPayload update) => Dropped is { } dropped ? [dropped] : [];

    public bool ReadCancelled(ComponentPayload update) => Attached is null && Dropped is null;

    public ComponentPayload Describe(PlayerEntity player) => new(new ComponentId(1071), []);
}
