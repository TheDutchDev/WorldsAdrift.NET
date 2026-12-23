using WorldsAdrift.Application.World;
using WorldsAdrift.Application.World.Shipbuilding;
using WorldsAdrift.Domain.World;
using WorldsAdrift.Domain.World.Ships;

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

    /// <summary>Whether the next update lets go of it.</summary>
    public bool IsCancelled { get; set; }

    public bool ReadCancelled(ComponentPayload update) => IsCancelled;

    /// <summary>What the client was told that it carries, one entry each time.</summary>
    public List<ShipPartEntity?> Told { get; } = [];

    public ComponentPayload Describe(PlayerEntity player)
    {
        Told.Add(player.Lifting);
        return new ComponentPayload(new ComponentId(1071), []);
    }
}
