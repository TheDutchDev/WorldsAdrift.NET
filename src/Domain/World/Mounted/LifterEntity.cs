using WorldsAdrift.Domain.Items;
using WorldsAdrift.Domain.World.Resources;

namespace WorldsAdrift.Domain.World.Mounted;

/// <summary>Carries the weight of the loose ship part that it is stuck to. The salvage tool turns it back into an item.</summary>
public sealed class LifterEntity(EntityId id, Prefab prefab, Mount mount, ItemStack item) : MountedEntity(id, prefab, mount), ISalvageable
{
    /// <summary>In newton: enough for 150 kilograms. A guess.</summary>
    public const float Lift = 1500;

    public ItemStack Yield { get; } = item;

    ItemStack? ISalvageable.Yield => Yield;

    public bool Salvage() => false;
}
