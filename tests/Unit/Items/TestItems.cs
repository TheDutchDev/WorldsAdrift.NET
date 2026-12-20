using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.Items;

internal static class TestItems
{
    public static ItemType Iron { get; } = new("iron", "Iron", "Metal", "iron", Width: 3, Height: 2, StackLimit: 100);

    public static ItemType Tin { get; } = new("tin", "Tin", "Metal", "tin", Width: 3, Height: 2, StackLimit: 100);

    public static ItemType Oak { get; } = new("oak", "Oak", "Wood", "oak", Width: 3, Height: 2, StackLimit: 100);

    public static ItemType Fuel { get; } = new("fuel", "Fuel", "Fuel", "fuel", Width: 2, Height: 2, StackLimit: 100);

    public static ItemType AtlasShard { get; } = new("atlasShard", "Atlas Shard", "Atlas", "atlas", Width: 1, Height: 2, StackLimit: 100);

    /// <summary>Fits in every hole that is left.</summary>
    public static ItemType Filler { get; } = new("filler", "Filler", "Misc", "filler", Width: 1, Height: 1);

    public static ItemType Torch { get; } = new("torch", "Torch", "Equipment", "torch", Width: 1, Height: 4) { FitsHotBar = true, HeldPrefab = "TorchInHand" };

    public static ItemType Shirt { get; } = new("shirt", "Shirt", "Clothing", "shirt", Width: 2, Height: 3) { Slot = WearableSlot.Body };

    public static ItemType Jacket { get; } = new("jacket", "Jacket", "Clothing", "jacket", Width: 2, Height: 3) { Slot = WearableSlot.Body };
}
