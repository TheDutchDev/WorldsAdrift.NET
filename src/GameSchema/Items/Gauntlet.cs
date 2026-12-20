namespace WorldsAdrift.GameSchema.Items;

/// <summary>The tool every traveller wears. Each mode is an item of its own.</summary>
internal static class Gauntlet
{
    public static IReadOnlyList<ItemDescription> Modes { get; } =
    [
        Mode("gauntlet_salvage", "Salvage", "Gauntlet_Salvage"),
        Mode("gauntlet_repair", "Repair", "Gauntlet_Repair"),
        Mode("gauntlet_build", "Build", "Gauntlet_Build"),
        Mode("gauntlet_scanner", "Scanner", "Scanner_Scan"),
    ];

    private static ItemDescription Mode(string itemTypeId, string name, string iconName) => new(
        itemTypeId, name, Category: string.Empty, iconName, StackingMax: 1, NumOfSlotsWidth: 0, NumOfSlotsHeight: 0, Equippable: true, Wearable: "Tool");
}
