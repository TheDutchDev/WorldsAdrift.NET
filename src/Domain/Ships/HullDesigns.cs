namespace WorldsAdrift.Domain.Ships;

/// <summary>The hulls that a character can build. There is a fixed number, and each can be redrawn and renamed.</summary>
public sealed class HullDesigns(IEnumerable<HullDesign> designs)
{
    private const int LongestName = 40;

    private readonly List<HullDesign> _slots = [.. designs];

    public IReadOnlyList<HullDesign> Slots => _slots;

    public HullDesign? InSlot(int slot) => _slots.ElementAtOrDefault(slot);

    public HullDesign? Find(string id) => _slots.Find(design => design.Id == id);

    public bool Redraw(int slot, Hull hull) => Change(slot, design => design with { Hull = hull });

    /// <summary>The client tells designs apart by their names, so they have to differ.</summary>
    public bool Rename(int slot, string name)
    {
        name = name.Trim();
        return name.Length is > 0 and <= LongestName
            && !_slots.Where((_, index) => index != slot).Any(design => design.Name == name)
            && Change(slot, design => design with { Name = name });
    }

    private bool Change(int slot, Func<HullDesign, HullDesign> change)
    {
        if (InSlot(slot) is not { } design)
        {
            return false;
        }

        _slots[slot] = change(design);
        return true;
    }
}
