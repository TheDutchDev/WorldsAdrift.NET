using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Domain.World.Mounted;

/// <summary>Points to something that Marauders buried. Players can put it down anywhere, and take it along again.</summary>
public sealed class CompassEntity(EntityId id, Prefab prefab, Mount mount, ItemStack item, WorldPosition target)
    : MountedEntity(id, prefab, mount), IPickUp
{
    public ItemStack Contents { get; } = item;

    /// <summary>What it points to.</summary>
    public WorldPosition Target { get; } = target;
}
