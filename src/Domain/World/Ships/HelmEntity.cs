using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Where a player steers the ship.</summary>
public sealed class HelmEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation), IOccupiable
{
    public PlayerEntity? User { get; set; }

    /// <summary>Behind the wheel, where the game's own helms have a mark for it.</summary>
    public override LocalPlace PlaceForUser { get; } = new(new Vector3(0, 0.07f, -1.41f), Quaternion.Identity);

    protected override bool IsInUse => User is not null;

    /// <summary>It only works on a ship.</summary>
    public bool IsFreeFor(PlayerEntity player) => User is null && Attachment is not null;
}
