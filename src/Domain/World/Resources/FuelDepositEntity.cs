using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Islands;

namespace WorldsAdrift.Domain.World.Resources;

public sealed class FuelDepositEntity(EntityId id, Spot spot, Material fuel)
    : ResourceEntity(id, new Prefab("FuelDeposit"), spot.Position, spot.Rotation, fuel), ISalvageable, IRegrowing
{
    private readonly Queue<int> _yields = new([8, 8, 9]);

    public Spot Spot { get; } = spot;

    public ItemStack? Yield => _yields.TryPeek(out int amount) ? Material.Amount(amount) : null;

    public bool Salvage()
    {
        _yields.Dequeue();
        return _yields.Count > 0;
    }
}
