using System.Numerics;
using WorldsAdrift.Domain.Ships;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A chair or a stool, for one player at a time.</summary>
public sealed class SeatEntity(EntityId id, ShipPart part, WorldPosition position, Quaternion rotation)
    : ShipPartEntity(id, part, position, rotation), IOccupiable
{
    public PlayerEntity? User { get; set; }

    public override LocalPlace PlaceForUser { get; } = new(Vector3.Zero, Quaternion.Identity);

    /// <summary>Where a player goes who gets up, seen from the seat.</summary>
    public static LocalPlace PlaceInFront { get; } = new(new Vector3(0, 0.1f, 0.8f), Quaternion.Identity);

    protected override bool IsInUse => User is not null;

    /// <summary>Nobody sits on something that lies around.</summary>
    public bool IsFreeFor(PlayerEntity player) => User is null && Attachment is not null;
}
