namespace WorldsAdrift.Domain.Items;

/// <summary>The eight quick slots. The gauntlet always holds the first four.</summary>
public static class HotBar
{
    private const int FirstFreeSlot = 4;
    private const int SlotCount = 8;

    public static bool IsFree(int slot) => slot is >= FirstFreeSlot and < SlotCount;
}
