using WorldsAdrift.Domain.Crafting;
using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>Identical parts on a blueprint, with the materials that they take.</summary>
/// <param name="schematic">How to build one of them.</param>
/// <param name="parts">Where they are in the list of parts. Empty for the frame.</param>
/// <param name="required">The materials for all of them together.</param>
public sealed class BlueprintLine(Schematic schematic, IReadOnlyList<int> parts, IReadOnlyList<ItemStack> required)
{
    private const int FullValue = 100;

    /// <summary>What one unit is worth more, in percent, for each step in quality above what is asked. A guess.</summary>
    private const int ValuePerQuality = 5;

    private readonly List<ItemStack>[] _filled = [.. required.Select(_ => new List<ItemStack>())];

    public Schematic Schematic { get; } = schematic;

    public IReadOnlyList<int> Parts { get; } = parts;

    public int Count { get; } = Math.Max(1, parts.Count);

    public IReadOnlyList<ItemStack> Required { get; } = required;

    /// <summary>The materials that are there, for each that is required.</summary>
    public IReadOnlyList<IReadOnlyList<ItemStack>> Filled => _filled;

    /// <summary>Whether someone who may use the shipyard can build it.</summary>
    public bool IsKnown { get; init; } = true;

    /// <summary>The frame and its decks have to be there.</summary>
    public bool IsEssential { get; init; }

    public bool IsEnabled { get; private set; } = true;

    public bool HasMaterials => _filled.Any(stacks => stacks.Count > 0);

    public TimeSpan TimeToCraft => IsEnabled ? Schematic.TimeToCraft * Count : TimeSpan.Zero;

    public BlueprintFault? Fault
    {
        get
        {
            if (!IsEnabled)
            {
                return HasMaterials ? BlueprintFault.UnneededMaterials : null;
            }

            if (!IsKnown)
            {
                return BlueprintFault.UnknownSchematic;
            }

            return Enumerable.Range(0, Required.Count).All(IsComplete) ? null : BlueprintFault.MissingMaterials;
        }
    }

    /// <summary>What each of the parts is made of now.</summary>
    public IReadOnlyList<ItemStack> MaterialsOfOne =>
        [.. _filled.Where(stacks => stacks.Count > 0).Select(stacks =>
            stacks.MinBy(stack => stack.Quality)! with { Amount = Math.Max(1, stacks.Sum(stack => stack.Amount) / Count) })];

    public bool SetEnabled(bool isEnabled)
    {
        if (IsEssential)
        {
            return false;
        }

        IsEnabled = isEnabled;
        return true;
    }

    /// <summary>How much of the required material is there. Better material counts for more.</summary>
    public int AmountIn(int slot) => Math.Min(Required[slot].Amount, ValueIn(slot) / FullValue);

    /// <summary>Takes no more than what is still missing.</summary>
    public bool Add(int itemId, int slot, Inventory inventory)
    {
        if (!HasSlot(slot) || !IsEnabled || IsComplete(slot) || inventory.Find(itemId) is not { } item || !IsUsable(item.Stack, slot))
        {
            return false;
        }

        int value = ValueOf(item.Stack, slot);
        int missing = (Required[slot].Amount * FullValue) - ValueIn(slot);
        if (inventory.Take(itemId, (missing + value - 1) / value) is not { } taken)
        {
            return false;
        }

        _filled[slot].Add(taken);
        return true;
    }

    /// <summary>Uses whatever the player has. The least good material goes first.</summary>
    public void AutoFill(Inventory inventory)
    {
        for (int slot = 0; slot < Required.Count; slot++)
        {
            foreach (Item item in inventory.Items.Where(item => item.Position is not null && IsUsable(item.Stack, slot))
                .OrderBy(item => item.Stack.Quality).ToArray())
            {
                Add(item.Id, slot, inventory);
            }
        }
    }

    /// <summary>Returns what fits in the inventory. The result tells whether that was everything.</summary>
    public bool Return(int slot, Inventory inventory)
    {
        if (!HasSlot(slot))
        {
            return false;
        }

        _filled[slot].RemoveAll(stack => inventory.Add(stack));
        return _filled[slot].Count == 0;
    }

    public void UseUp() => Array.ForEach(_filled, stacks => stacks.Clear());

    private int ValueOf(ItemStack stack, int slot) => FullValue + ((stack.Quality - Required[slot].Quality) * ValuePerQuality);

    private int ValueIn(int slot) => _filled[slot].Sum(stack => stack.Amount * ValueOf(stack, slot));

    private bool IsComplete(int slot) => ValueIn(slot) >= Required[slot].Amount * FullValue;

    private bool IsUsable(ItemStack stack, int slot) => stack.Type.Id == Required[slot].Type.Id && stack.Quality >= Required[slot].Quality;

    private bool HasSlot(int slot) => slot >= 0 && slot < _filled.Length;
}
