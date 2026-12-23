using System.Numerics;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that is stuck in a rock until the rock bursts.</summary>
public abstract class DepositPieceEntity(
    EntityId id, Prefab prefab, MetalDepositEntity deposit, int slot, Material material, BodyModel body)
    : ResourceEntity(id, prefab, PositionIn(deposit, slot), RotationIn(deposit, slot), material), ILodged
{
    public WorldEntity Support => deposit;

    public override WorldEntity Anchor => deposit;

    public bool IsLodged => !deposit.IsBroken;

    /// <summary>Which of the hollows in the rock it fills.</summary>
    public int Slot { get; } = slot;

    public BodyModel Body { get; } = body;

    private static WorldPosition PositionIn(MetalDepositEntity deposit, int slot) =>
        deposit.Position + Vector3.Transform(deposit.Shape.Hollows[slot].Position, deposit.Rotation);

    private static Quaternion RotationIn(MetalDepositEntity deposit, int slot) =>
        deposit.Rotation * deposit.Shape.Hollows[slot].Rotation;
}
