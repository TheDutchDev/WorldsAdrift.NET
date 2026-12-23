using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.World.Ships;

/// <summary>A blueprint on a shipyard, with the materials that are there for it. A change that is not possible returns false.</summary>
/// <param name="blueprint">What to build.</param>
/// <param name="lines">What that takes. The frame comes first.</param>
public sealed class BlueprintOrder(ShipBlueprint blueprint, IReadOnlyList<BlueprintLine> lines)
{
    public string Name { get; } = blueprint.Name;

    public IReadOnlyList<BlueprintLine> Lines { get; } = lines;

    public bool IsCrafting { get; private set; }

    public TimeSpan TimeToCraft => TimeSpan.FromSeconds(Lines.Sum(line => line.TimeToCraft.TotalSeconds));

    public IEnumerable<ItemStack> Materials => Lines.SelectMany(line => line.Filled).SelectMany(stacks => stacks);

    public bool Add(int itemId, int line, int slot, Inventory inventory) => Find(line)?.Add(itemId, slot, inventory) == true;

    public bool Return(int line, int slot, Inventory inventory) => Find(line)?.Return(slot, inventory) == true;

    public bool SetEnabled(int line, bool isEnabled) => Find(line)?.SetEnabled(isEnabled) == true;

    public bool AutoFill(Inventory inventory)
    {
        if (IsCrafting)
        {
            return false;
        }

        foreach (BlueprintLine line in Lines.Where(line => line is { IsEnabled: true, IsKnown: true }))
        {
            line.AutoFill(inventory);
        }

        return true;
    }

    /// <summary>Returns what fits in the inventory. The result tells whether that was everything.</summary>
    public bool ReturnAll(Inventory inventory)
    {
        if (IsCrafting)
        {
            return false;
        }

        foreach (BlueprintLine line in Lines)
        {
            for (int slot = 0; slot < line.Required.Count; slot++)
            {
                line.Return(slot, inventory);
            }
        }

        return !Materials.Any();
    }

    public bool Start()
    {
        if (IsCrafting || Lines.Any(line => line.Fault is not null))
        {
            return false;
        }

        IsCrafting = true;
        return true;
    }

    /// <summary>Turns the materials into a ship. What stands on something that is not built comes to stand on the frame.</summary>
    public StoredShip Finish()
    {
        StoredShip ship = blueprint.Ship with
        {
            Frame = blueprint.Ship.Frame with { Materials = Lines[0].MaterialsOfOne },
            Parts = BuildParts(),
        };
        IsCrafting = false;
        foreach (BlueprintLine line in Lines)
        {
            line.UseUp();
        }

        return ship;
    }

    private List<StoredAttachment> BuildParts()
    {
        Dictionary<int, BlueprintLine> lineOf = Lines.SelectMany(line => line.Parts.Select(part => (part, line)))
            .ToDictionary(entry => entry.part, entry => entry.line);
        Dictionary<int, int> places = [];
        List<StoredAttachment> built = [];
        for (int index = 0; index < blueprint.Ship.Parts.Count; index++)
        {
            if (lineOf[index] is { IsEnabled: true } line)
            {
                StoredAttachment part = blueprint.Ship.Parts[index];
                places[index] = built.Count;
                built.Add(Stand(part with { Part = part.Part with { Materials = line.MaterialsOfOne } }, places));
            }
        }

        return built;
    }

    private static StoredAttachment Stand(StoredAttachment part, Dictionary<int, int> places)
    {
        if (part.Parent is not { } parent)
        {
            return part;
        }

        return places.TryGetValue(parent, out int place)
            ? part with { Parent = place }
            : part with { Parent = null, OnParent = part.OnShip };
    }

    private BlueprintLine? Find(int line) => IsCrafting ? null : Lines.ElementAtOrDefault(line);
}
