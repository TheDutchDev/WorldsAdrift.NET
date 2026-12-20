using System.Numerics;
using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

public sealed class ShipStorageEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation), IContainer, IOccupiable
{
    public Inventory Contents { get; } = new(part.Type.Storage ?? throw new ArgumentException("It cannot hold anything.", nameof(part)), part.Contents);

    public PlayerEntity? User { get; set; }

    public override ShipPart Part => base.Part with { Contents = [.. Contents.Items] };

    protected override bool IsInUse => User is not null || !Contents.IsEmpty;

    public bool IsFreeFor(PlayerEntity player) => User is null;
}
