using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

/// <summary>The tool every traveller wears. Each mode is an item of its own.</summary>
internal static class Gauntlet
{
    private const ToolType Basics = ToolType.Salvage | ToolType.Repair | ToolType.Build;

    public static IReadOnlyList<ItemDescription> Modes { get; } =
    [
        Mode("gauntlet_salvage", "Salvage", "Gauntlet_Salvage"),
        Mode("gauntlet_repair", "Repair", "Gauntlet_Repair"),
        Mode("gauntlet_build", "Build", "Gauntlet_Build"),
        Mode("gauntlet_scanner", "Scanner", "Scanner_Scan"),
    ];

    /// <summary>The modes that can be used, as the client's flags.</summary>
    public static int UnlockedFor(Inventory inventory) => (int)(inventory.Scanner is null ? Basics : Basics | ToolType.Scan);

    private static ItemDescription Mode(string itemTypeId, string name, string iconName) => new(
        itemTypeId, name, Category: string.Empty, iconName, StackingMax: 1, NumOfSlotsWidth: 0, NumOfSlotsHeight: 0, Equippable: true, Wearable: "Tool");
}
