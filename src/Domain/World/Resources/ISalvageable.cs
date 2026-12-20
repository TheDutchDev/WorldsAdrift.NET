using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Resources;

/// <summary>Something that gives materials when it is hit with the salvage tool.</summary>
public interface ISalvageable
{
    /// <summary>What the next hit gives, or null when it gives nothing at the moment.</summary>
    ItemStack? Yield { get; }

    /// <summary>Takes the yield away. Returns whether anything is left.</summary>
    bool Salvage();
}
