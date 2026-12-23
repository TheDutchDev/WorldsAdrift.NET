namespace WorldsAdrift.Domain.Items;

/// <summary>What all items of one kind have in common.</summary>
/// <param name="Id">The id by which the client knows the item.</param>
/// <param name="Width">The number of grid columns an unrotated item takes.</param>
/// <param name="Height">The number of grid rows an unrotated item takes.</param>
public sealed record ItemType(string Id, string Name, string Category, string Icon, int Width, int Height, int StackLimit = 1)
{
    public const string Metal = "Metal";

    public const string Wood = "Wood";

    public const string Fuel = "Fuel";

    /// <summary>The id of the drink that makes engines stronger.</summary>
    public const string Moonshine = "moonshine";

    /// <summary>The id of the crystal that sky cores are made of.</summary>
    public const string AtlasShard = "atlasShard";

    /// <summary>Old junk, which can only be taken apart.</summary>
    public const string Salvage = "Salvage";

    /// <summary>The id of the part that lets the gauntlet scan.</summary>
    public const string Scanner = "scannerTool";

    /// <summary>The id of the item that every schematic is.</summary>
    public const string Schematic = "schematics";
    public const string Lore = "lore";

    /// <summary>The weight in kilograms of one unit in a ship part. Only materials have one.</summary>
    public float Weight { get; init; }

    /// <summary>What it does for a ship part that is made of it, at the best quality.</summary>
    public IReadOnlyDictionary<MaterialTrait, float> Traits { get; init; } = new Dictionary<MaterialTrait, float>();

    /// <summary>How well it conducts heat away from engines and guns.</summary>
    public float Cooling { get; init; }

    public WearableSlot Slot { get; init; }

    public bool FitsHotBar { get; init; }

    /// <summary>What others see in the hand of a player who selects the item, or null when there is nothing to see.</summary>
    public string? HeldPrefab { get; init; }

    /// <summary>How the item can be put down, or null when it cannot.</summary>
    public Placement? Placement { get; init; }

    /// <summary>What it does as a weapon, or null when it is none.</summary>
    public Firearm? Firearm { get; init; }

    /// <summary>What it does when it is used up, or null when it cannot be.</summary>
    public Meal? Meal { get; init; }

    public string Description { get; init; } = string.Empty;

    public int Rarity { get; init; }

    /// <summary>To whom it belonged when others cannot have it, such as the Marauders. Null when it is found everywhere.</summary>
    public string? Collection { get; init; }

    /// <summary>The properties a new item of this type starts with.</summary>
    public IReadOnlyDictionary<string, string> Properties { get; init; } = new Dictionary<string, string>();

    /// <summary>Recipes ask for one exact material, any material of a category, or any of several categories ("Wood/Metal").</summary>
    public bool CountsAs(string material) => Id == material || material.Split('/').Contains(Category);

    /// <summary>Whether it can be found where a chest has something of that kind: an exact item, a category or a collection.</summary>
    public bool IsLoot(string kind) => Id == kind || (Collection is null ? CountsAs(kind) : Collection == kind);
}
