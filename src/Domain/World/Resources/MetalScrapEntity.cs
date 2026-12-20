using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Resources;

public sealed class MetalScrapEntity(EntityId id, MetalDepositEntity deposit, int slot)
    : DepositPieceEntity(id, new Prefab("MetalDepositScrap"), deposit, slot, deposit.Material), ISalvageable
{
    private const int Amount = 50;

    public ItemStack? Yield => Material.Amount(Amount);

    public bool Salvage() => false;
}
