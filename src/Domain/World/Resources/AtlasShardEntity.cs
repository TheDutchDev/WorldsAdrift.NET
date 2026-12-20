using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Resources;

public sealed class AtlasShardEntity(EntityId id, MetalDepositEntity deposit, int slot, Material shard)
    : DepositPieceEntity(id, new Prefab("MetalDepositAtlas"), deposit, slot, shard), IPickUp
{
    public ItemStack Contents => Material.Amount(1);
}
