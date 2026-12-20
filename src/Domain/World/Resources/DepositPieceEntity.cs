namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that is stuck in a rock until the rock bursts.</summary>
public abstract class DepositPieceEntity(EntityId id, Prefab prefab, MetalDepositEntity deposit, int slot, Material material)
    : ResourceEntity(id, prefab, deposit.Position, deposit.Rotation, material), ILodged
{
    public WorldEntity Support => deposit;

    public bool IsLodged => !deposit.IsBroken;

    /// <summary>Which of the hollows in the rock it fills.</summary>
    public int Slot { get; } = slot;

    public override bool IsMovedByPhysics => true;
}
