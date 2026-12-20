using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Where a player crafts with materials from the inventory. A change that is not possible returns false.</summary>
public sealed class Workbench(Inventory inventory, CraftingPlace place = CraftingPlace.Gauntlet)
{
    private ItemStack?[] _materials = [];

    public Schematic? Schematic { get; private set; }

    /// <summary>One entry for each requirement of the schematic.</summary>
    public IReadOnlyList<ItemStack?> Materials => _materials;

    public bool IsEmpty => _materials.All(material => material is null);

    public bool IsCrafting { get; private set; }

    /// <summary>Materials of the previous schematic go back to the inventory.</summary>
    public bool Select(Schematic? schematic)
    {
        if ((schematic is not null && schematic.Place != place) || !ReturnAll())
        {
            return false;
        }

        Schematic = schematic;
        _materials = new ItemStack?[schematic?.Requirements.Count ?? 0];
        return true;
    }

    /// <summary>Takes no more than the schematic still needs.</summary>
    public bool AddMaterial(int itemId, int slot)
    {
        if (IsCrafting || !HasSlot(slot) || inventory.Find(itemId) is not { } item)
        {
            return false;
        }

        Requirement requirement = Schematic!.Requirements[slot];
        ItemStack? present = _materials[slot];
        bool isUsable = item.Stack.Type.CountsAs(requirement.Material) && (present is null || present.IsSameKindAs(item.Stack));
        int presentAmount = present?.Amount ?? 0;
        if (!isUsable || inventory.Take(itemId, requirement.Amount - presentAmount) is not { } taken)
        {
            return false;
        }

        _materials[slot] = taken with { Amount = presentAmount + taken.Amount };
        return true;
    }

    public bool ReturnMaterial(int slot)
    {
        if (IsCrafting || !HasSlot(slot) || _materials[slot] is not { } material || !inventory.Add(material))
        {
            return false;
        }

        _materials[slot] = null;
        return true;
    }

    /// <summary>Returns what fits in the inventory. The result tells whether that was everything.</summary>
    public bool ReturnAll()
    {
        if (IsCrafting)
        {
            return false;
        }

        for (int slot = 0; slot < _materials.Length; slot++)
        {
            ReturnMaterial(slot);
        }

        return IsEmpty;
    }

    public bool Start()
    {
        if (IsCrafting || Schematic is null || !HasAllMaterials(Schematic) || !Schematic.Product.FitsIn(inventory))
        {
            return false;
        }

        IsCrafting = true;
        return true;
    }

    /// <summary>
    /// Turns the materials into the product, and returns those materials. When the product no longer fits, the player gets the
    /// materials back and the result is null.
    /// </summary>
    public IReadOnlyList<ItemStack>? Finish()
    {
        if (!IsCrafting)
        {
            return null;
        }

        IsCrafting = false;
        if (!Schematic!.Product.DeliverTo(inventory))
        {
            ReturnAll();
            return null;
        }

        ItemStack[] used = [.. _materials.OfType<ItemStack>()];
        Array.Clear(_materials);
        return used;
    }

    /// <summary>Stops crafting and returns the materials.</summary>
    public void Abandon()
    {
        IsCrafting = false;
        ReturnAll();
    }

    private bool HasSlot(int slot) => slot >= 0 && slot < _materials.Length;

    private bool HasAllMaterials(Schematic schematic) =>
        schematic.Requirements.Zip(_materials).All(slot => slot.Second?.Amount >= slot.First.Amount);
}
