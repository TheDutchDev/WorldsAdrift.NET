using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Unit.Items;

internal static class TestItems
{
    public static ItemType Iron { get; } = new("iron", "Iron", "Metal", "iron", Width: 3, Height: 2, StackLimit: 100);

    public static ItemType Tin { get; } = new("tin", "Tin", "Metal", "tin", Width: 3, Height: 2, StackLimit: 100);

    public static ItemType Oak { get; } = new("oak", "Oak", "Wood", "oak", Width: 3, Height: 2, StackLimit: 100);

    public static ItemType Fuel { get; } = new("fuel", "Fuel", "Fuel", "fuel", Width: 2, Height: 2, StackLimit: 100);

    public static ItemType AtlasShard { get; } = new(ItemType.AtlasShard, "Atlas Shard", "Atlas", "atlas", Width: 1, Height: 2, StackLimit: 100);

    /// <summary>Fits in every hole that is left.</summary>
    public static ItemType Filler { get; } = new("filler", "Filler", "Misc", "filler", Width: 1, Height: 1);

    public static ItemType Torch { get; } = new("torch", "Torch", "Equipment", "torch", Width: 1, Height: 4) { FitsHotBar = true, HeldPrefab = "TorchInHand" };

    public static ItemType Box { get; } = new("box", "Box", "Equipment", "box", Width: 2, Height: 2)
    {
        FitsHotBar = true,
        Placement = new Placement(PlacementKind.Storage, "StorageOnGround", SecondsToPlace: 2),
    };

    public static ItemType Campfire { get; } = new("campfire", "Camp Fire", "Equipment", "fire", Width: 3, Height: 3)
    {
        FitsHotBar = true,
        Placement = new Placement(PlacementKind.Campfire, "FireOnGround", SecondsToPlace: 2),
    };

    public static ItemType Shipyard { get; } = new("shipyard", "Shipyard", "Equipment", "shipyard", Width: 3, Height: 3)
    {
        FitsHotBar = true,
        Placement = new Placement(PlacementKind.Shipyard, "ShipyardOnGround", SecondsToPlace: 3),
    };

    public static ItemType Tower { get; } = new("tower", "Tower", "Equipment", "tower", Width: 4, Height: 4)
    {
        FitsHotBar = true,
        Placement = new Placement(PlacementKind.Tower, "TowerOnGround", SecondsToPlace: 3),
    };

    public static ItemType Bomb { get; } = new("bomb", "Bomb", "Equipment", "bomb", Width: 1, Height: 1, StackLimit: 10)
    {
        FitsHotBar = true,
        Placement = new Placement(PlacementKind.Bomb, "BombOnThing", SecondsToPlace: 2),
    };

    public static ItemType Lifter { get; } = new("lifter", "Lifter", "Equipment", "lifter", Width: 1, Height: 1, StackLimit: 10)
    {
        FitsHotBar = true,
        Placement = new Placement(PlacementKind.Lifter, "LifterOnThing", SecondsToPlace: 1),
    };

    public static ItemType Pistol { get; } = new("pistol", "Pistol", "Equipment", "pistol", Width: 3, Height: 2)
    {
        FitsHotBar = true,
        Firearm = new Firearm("bullets", Damage: 23, Range: 30),
    };

    public static ItemType Bullets { get; } = new("bullets", "Bullets", "Equipment", "bullets", Width: 1, Height: 1, StackLimit: 20);

    public static ItemType CannonShell { get; } = new("cannonShell", "Cannon Shell", "Equipment", "shell", Width: 2, Height: 2, StackLimit: 20);

    public static ItemType SwivelShell { get; } = new("swivelGunShell", "Buckshot Shell", "Equipment", "buckshot", Width: 1, Height: 1, StackLimit: 20);

    public static ItemType Steak { get; } = new("steak", "Steak", "Food", "steak", Width: 2, Height: 2, StackLimit: 10)
    {
        FitsHotBar = true,
        HeldPrefab = "Food",
        Meal = new Meal(Health: 40, SecondsToEat: 3),
    };

    public static ItemType Compass { get; } = new("compass", "Compass", "Equipment", "compass", Width: 3, Height: 3)
    {
        FitsHotBar = true,
        Placement = new Placement(PlacementKind.Compass, "Compass", SecondsToPlace: 1),
    };

    public static ItemType PlantFiber { get; } = new("plantFiber", "Plant Fiber", "Fiber", "fiber", Width: 1, Height: 2, StackLimit: 100);

    public static ItemType Berries { get; } = new("daccatBerries", "Berries", "Food", "berries", Width: 2, Height: 2, StackLimit: 50);


    public static ItemType Moonshine { get; } = new(ItemType.Moonshine, "Moonshine", "Ingredient", "bottle", Width: 1, Height: 2, StackLimit: 20);

    public static ItemType Schematic { get; } = new(ItemType.Schematic, "Schematic", "Schematic", "schematic", Width: 3, Height: 2);

    public static ItemType Lore { get; } = new(ItemType.Lore, "Codex", "Lore", "lore", Width: 2, Height: 2);

    public static ItemType EngineCipher { get; } = new("engineCipher", "Engine Cipher", "Cipher", "cipher", Width: 1, Height: 1);

    public static ItemType Scanner { get; } = new(ItemType.Scanner, "Scanner Tool", "Scanner", "scanner", Width: 2, Height: 2) { Slot = WearableSlot.Tool };

    public static ItemType Shirt { get; } = new("shirt", "Shirt", "Clothing", "shirt", Width: 2, Height: 3) { Slot = WearableSlot.Body };

    public static ItemType Jacket { get; } = new("jacket", "Jacket", "Clothing", "jacket", Width: 2, Height: 3) { Slot = WearableSlot.Body };
}
