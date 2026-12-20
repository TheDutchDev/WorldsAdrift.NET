using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>What crafting results in.</summary>
public abstract record Product(string Icon, string Description, int Amount)
{
    public abstract bool FitsIn(Inventory inventory);

    /// <summary>Returns false when it does not fit.</summary>
    public abstract bool DeliverTo(Inventory inventory);
}
