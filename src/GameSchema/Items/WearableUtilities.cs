using System.Globalization;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

/// <summary>The worn items with a function, such as a glider, as the client's three parallel lists.</summary>
internal sealed record WearableUtilities(
    Improbable.Collections.List<int> ItemIds, Improbable.Collections.List<float> Healths, Improbable.Collections.List<bool> Active)
{
    private const string Health = "health";

    private static readonly WearableSlot[] Slots = [WearableSlot.UtilityHead, WearableSlot.Utility, WearableSlot.UtilityFeet];

    public static WearableUtilities Of(Inventory inventory)
    {
        List<Item> worn = [.. inventory.Items.Where(item => item.IsWorn && Slots.Contains(item.Stack.Type.Slot))];
        return new WearableUtilities([.. worn.Select(item => item.Id)], [.. worn.Select(HealthOf)], [.. worn.Select(_ => false)]);
    }

    private static float HealthOf(Item item) =>
        item.Stack.Properties.TryGetValue(Health, out string? health) ? float.Parse(health, CultureInfo.InvariantCulture) : 0;
}
