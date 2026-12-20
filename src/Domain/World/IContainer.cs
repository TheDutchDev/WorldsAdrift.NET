using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World;

/// <summary>Something with an inventory that players can open.</summary>
public interface IContainer : IOccupiable
{
    Inventory Contents { get; }
}
