using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something a player can take with bare hands.</summary>
public interface IPickUp
{
    ItemStack Contents { get; }
}
