namespace WorldsAdrift.Domain.Items;

/// <summary>
/// The things a player carries and wears. Every change either succeeds completely, or returns false and changes nothing.
/// </summary>
public sealed class Inventory(InventoryGrid grid, IEnumerable<Item> items)
{
    /// <summary>The client reserves lower ids for items that are always worn.</summary>
    private const int FirstItemId = 100;

    private List<Item> _items = [.. items];
    private int _lastId = items.Select(item => item.Id).DefaultIfEmpty(FirstItemId - 1).Max();

    public Inventory() : this(InventoryGrid.Personal, [])
    {
    }

    public InventoryGrid Grid { get; } = grid;

    public IReadOnlyList<Item> Items => _items;

    public bool IsEmpty => _items.Count == 0;

    /// <summary>The scanner in the gauntlet, or null when there is none yet.</summary>
    public Item? Scanner => WornIn(WearableSlot.Tool);

    public Item? OnHotBar(int slot) => _items.Find(item => item.HotBarSlot == slot);

    /// <summary>How many there are of an item, in all stacks together.</summary>
    public int Count(string itemType) => _items.Where(item => item.Stack.Type.Id == itemType).Sum(item => item.Stack.Amount);

    public Item? Find(int itemId) => _items.Find(item => item.Id == itemId);

    /// <summary>Fills up existing stacks first, and puts the rest in free places.</summary>
    public bool Add(ItemStack stack) => Change(draft => AddTo(draft, stack));

    public bool HasSpaceFor(ItemStack stack) => AddTo([.. _items], stack);

    /// <summary>An item that is dropped on a stack of the same kind joins it, as far as it fits.</summary>
    public bool Move(int itemId, GridPosition position) =>
        Find(itemId) is { IsWorn: false } item && Change(draft =>
        {
            draft.Remove(item);
            int joined = Join(draft, item.Stack, position);
            if (joined == 0)
            {
                return Place(draft, item with { Position = position });
            }

            if (joined < item.Stack.Amount)
            {
                draft.Add(WithAmount(item, item.Stack.Amount - joined));
            }

            return true;
        });

    /// <summary>Puts an item, or as much of it as joins the stack in that place, in another inventory.</summary>
    public bool MoveTo(Inventory target, int itemId, GridPosition position)
    {
        if (target == this)
        {
            return Move(itemId, position);
        }

        if (Find(itemId) is not { IsWorn: false } item || target.Receive(item.Stack, position) is not (> 0 and var received))
        {
            return false;
        }

        Take(itemId, received);
        return true;
    }

    /// <summary>Puts part of a stack in another inventory.</summary>
    public bool SplitTo(Inventory target, int itemId, int amount, GridPosition position)
    {
        if (target == this)
        {
            return Split(itemId, amount, position);
        }

        if (amount <= 0 || Find(itemId) is not { IsWorn: false } item || amount >= item.Stack.Amount)
        {
            return false;
        }

        int received = target.Receive(item.Stack with { Amount = amount }, position);
        return received > 0 && Take(itemId, received) is not null;
    }

    /// <summary>Moves whatever fits. Returns whether that was anything.</summary>
    public bool MoveAllTo(Inventory target)
    {
        bool isChanged = false;
        foreach (Item item in _items.FindAll(item => !item.IsWorn))
        {
            isChanged |= target.Add(item.Stack) && Remove(item.Id);
        }

        return isChanged;
    }

    public bool Split(int itemId, int amount, GridPosition position) =>
        amount > 0 && Find(itemId) is { IsWorn: false } item && amount < item.Stack.Amount && Change(draft =>
        {
            Replace(draft, item, WithAmount(item, item.Stack.Amount - amount));
            return Place(draft, new Item(NextId(), item.Stack with { Amount = amount }, position));
        });

    public bool Remove(int itemId) => _items.RemoveAll(item => item.Id == itemId) > 0;

    /// <summary>Takes out everything in the backpack. When the belt goes as well, it closes up to the backpack.</summary>
    public IReadOnlyList<Item> Unpack(bool withBelt)
    {
        int separator = Grid.SeparatorRow ?? Grid.Height;
        List<Item> taken = _items.FindAll(item => item.Position is { } position && (withBelt || position.Y < separator));
        _items.RemoveAll(taken.Contains);
        return [.. taken.Select(item => item with { Position = Shift(item.Position!.Value), HotBarSlot = null })];

        GridPosition Shift(GridPosition position) => position.Y > separator ? position with { Y = position.Y - 1 } : position;
    }

    /// <summary>Takes up to the given amount out of a stack.</summary>
    public ItemStack? Take(int itemId, int amount)
    {
        if (amount <= 0 || Find(itemId) is not { IsWorn: false } item)
        {
            return null;
        }

        int taken = Math.Min(amount, item.Stack.Amount);
        if (taken == item.Stack.Amount)
        {
            _items.Remove(item);
        }
        else
        {
            Replace(_items, item, WithAmount(item, item.Stack.Amount - taken));
        }

        return item.Stack with { Amount = taken };
    }

    /// <summary>Whatever was worn in the same place goes to the grid.</summary>
    public bool Wear(int itemId) =>
        Find(itemId) is { IsWorn: false } item && item.Stack.Type.Slot != WearableSlot.None && Change(draft =>
        {
            Replace(draft, item, item with { Position = null });
            return WornIn(item.Stack.Type.Slot) is not { } previous || PutAway(draft, previous);
        });

    /// <summary>Wears something new, for which there needs to be no space on the grid.</summary>
    public bool PutOn(ItemStack stack) => Change(draft =>
    {
        draft.Add(new Item(NextId(), stack, Position: null));
        return WornIn(stack.Type.Slot) is not { } previous || PutAway(draft, previous);
    });

    public bool TakeOff(WearableSlot slot) => WornIn(slot) is { } item && Change(draft => PutAway(draft, item));

    /// <summary>Turns something that is worn on or off. Returns false when it already was.</summary>
    public bool Activate(WearableSlot slot, bool isActive) => WornIn(slot) is { } item && item.IsActive != isActive && Change(draft =>
    {
        Replace(draft, item, item with { IsActive = isActive });
        return true;
    });

    /// <summary>Uses up some of the gear that is turned on. Returns whether anything broke.</summary>
    public bool WearGear(int seconds)
    {
        int before = _items.Count;
        foreach (Item item in _items.FindAll(item => item.IsActive))
        {
            if (Durability.Wear(item.Stack, seconds) is { } remains)
            {
                Replace(_items, item, item with { Stack = remains });
            }
            else
            {
                _items.Remove(item);
            }
        }

        return _items.Count < before;
    }

    /// <summary>An item on the hot bar keeps its place on the grid.</summary>
    public bool AssignToHotBar(int itemId, int slot) =>
        HotBar.IsFree(slot) && Find(itemId) is { IsWorn: false, Stack.Type.FitsHotBar: true } && Change(draft =>
        {
            ClearHotBarSlot(draft, slot);
            Replace(draft, Find(itemId)!, Find(itemId)! with { HotBarSlot = slot });
            return true;
        });

    public bool RemoveFromHotBar(int slot) => Change(draft => ClearHotBarSlot(draft, slot));

    /// <summary>Returns how much of the stack fits in that place.</summary>
    private int Receive(ItemStack stack, GridPosition position)
    {
        int received = 0;
        Change(draft =>
        {
            received = Join(draft, stack, position);
            if (received == 0 && Place(draft, new Item(NextId(), stack, position)))
            {
                received = stack.Amount;
            }

            return received > 0;
        });
        return received;
    }

    private Item? WornIn(WearableSlot slot) => _items.Find(item => item.IsWorn && item.Stack.Type.Slot == slot);

    private bool Change(Func<List<Item>, bool> change)
    {
        List<Item> draft = [.. _items];
        if (!change(draft))
        {
            return false;
        }

        _items = draft;
        return true;
    }

    private bool AddTo(List<Item> draft, ItemStack stack)
    {
        int remaining = stack.Amount;
        foreach (Item item in draft.Where(item => !item.IsWorn && item.Stack.IsSameKindAs(stack)).ToList())
        {
            int joined = Math.Min(remaining, item.Stack.Type.StackLimit - item.Stack.Amount);
            Replace(draft, item, WithAmount(item, item.Stack.Amount + joined));
            remaining -= joined;
        }

        while (remaining > 0)
        {
            int amount = Math.Min(remaining, stack.Type.StackLimit);
            if (FindSpace(draft, stack.Type) is not { } position)
            {
                return false;
            }

            draft.Add(new Item(NextId(), stack with { Amount = amount }, position));
            remaining -= amount;
        }

        return true;
    }

    private static int Join(List<Item> draft, ItemStack stack, GridPosition position)
    {
        List<Item> covered = draft.FindAll(item => item.Covers(GridArea.Of(stack.Type, position)));
        if (covered is not [var target] || !target.Stack.IsSameKindAs(stack))
        {
            return 0;
        }

        int joined = Math.Min(stack.Amount, stack.Type.StackLimit - target.Stack.Amount);
        Replace(draft, target, WithAmount(target, target.Stack.Amount + joined));
        return joined;
    }

    private bool Place(List<Item> draft, Item item)
    {
        bool fits = IsSpace(draft, item.Stack.Type, item.Position!.Value);
        draft.Add(item);
        return fits;
    }

    private bool PutAway(List<Item> draft, Item item)
    {
        if (FindSpace(draft, item.Stack.Type) is not { } position)
        {
            return false;
        }

        Replace(draft, item, item with { Position = position, IsActive = false });
        return true;
    }

    private GridPosition? FindSpace(List<Item> draft, ItemType type) =>
        Grid.PositionsFor(type).Where(position => IsSpace(draft, type, position)).Select(position => (GridPosition?)position).FirstOrDefault();

    private bool IsSpace(List<Item> draft, ItemType type, GridPosition position)
    {
        GridArea area = GridArea.Of(type, position);
        return Grid.Contains(area) && !draft.Exists(item => item.Covers(area));
    }

    private static bool ClearHotBarSlot(List<Item> draft, int slot)
    {
        if (draft.Find(item => item.HotBarSlot == slot) is not { } item)
        {
            return false;
        }

        Replace(draft, item, item with { HotBarSlot = null });
        return true;
    }

    private static void Replace(List<Item> draft, Item item, Item replacement) => draft[draft.IndexOf(item)] = replacement;

    private static Item WithAmount(Item item, int amount) => item with { Stack = item.Stack with { Amount = amount } };

    private int NextId() => ++_lastId;
}
