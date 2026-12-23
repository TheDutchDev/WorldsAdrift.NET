using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Resources;

/// <param name="id">Identifies the piece.</param>
/// <param name="deposit">The rock that holds it.</param>
/// <param name="slot">The hollow it fills.</param>
/// <param name="look">Which of the game's pieces of scrap it looks like.</param>
/// <param name="body">The shape that goes with that look.</param>
public sealed class MetalScrapEntity(EntityId id, MetalDepositEntity deposit, int slot, int look, BodyModel body)
    : DepositPieceEntity(id, new Prefab("MetalDepositScrap"), deposit, slot, deposit.Material, body), ISalvageable
{
    /// <summary>What it was before, times the increase of the last large update.</summary>
    private const int Amount = 130;

    public int Look { get; } = look;

    public ItemStack? Yield => Material.Amount(Amount);

    public bool Salvage() => false;
}
