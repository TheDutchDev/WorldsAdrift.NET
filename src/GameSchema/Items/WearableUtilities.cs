using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.GameSchema.Items;

/// <summary>The worn items with a function, such as a glider, as the client's three parallel lists.</summary>
internal sealed record WearableUtilities(
    Improbable.Collections.List<int> ItemIds, Improbable.Collections.List<float> Healths, Improbable.Collections.List<bool> Active)
{
    private static readonly WearableSlot[] Slots = [WearableSlot.UtilityHead, WearableSlot.Utility, WearableSlot.UtilityFeet];

    public static WearableUtilities Of(Inventory inventory)
    {
        List<Item> worn = [.. inventory.Items.Where(item => item.IsWorn && Slots.Contains(item.Stack.Type.Slot))];
        return new WearableUtilities([.. worn.Select(item => item.Id)], [.. worn.Select(item => (float)(Durability.Left(item.Stack) ?? 0))], [.. worn.Select(item => item.IsActive)]);
    }
}
