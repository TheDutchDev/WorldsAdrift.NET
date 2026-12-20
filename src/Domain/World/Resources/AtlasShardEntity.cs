using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Physics;

namespace WorldsAdrift.Domain.World.Resources;

public sealed class AtlasShardEntity(EntityId id, MetalDepositEntity deposit, int slot, Material shard, BodyModel body)
    : DepositPieceEntity(id, new Prefab("MetalDepositAtlas"), deposit, slot, shard, body), IPickUp
{
    public ItemStack Contents => Material.Amount(1);
}
