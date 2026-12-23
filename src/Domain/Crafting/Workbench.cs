using WorldsAdrift.Domain.Items;

namespace WorldsAdrift.Domain.Crafting;

/// <summary>Where a player crafts with materials from the inventory. A change that is not possible returns false.</summary>
public sealed class Workbench(Inventory inventory, CraftingPlace place = CraftingPlace.Gauntlet)
{
    private ItemStack?[] _materials = [];
    private ItemStack?[] _dyes = [];

    public Schematic? Schematic { get; private set; }

    /// <summary>One entry for each requirement of the schematic.</summary>
    public IReadOnlyList<ItemStack?> Materials => _materials;

    /// <summary>What colours each of the materials.</summary>
    public IReadOnlyList<ItemStack?> Dyes => _dyes;

    public bool IsEmpty => _materials.Concat(_dyes).All(item => item is null);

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
        _dyes = new ItemStack?[_materials.Length];
        return true;
    }

    /// <summary>Takes over a change to the schematic that is on it.</summary>
    public bool Revise(Schematic schematic)
    {
        if (IsCrafting || Schematic?.Id != schematic.Id)
        {
            return false;
        }

        Schematic = schematic;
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

    /// <summary>One item is enough for any amount of material.</summary>
    public bool AddDye(int itemId, int slot)
    {
        if (IsCrafting || !HasSlot(slot) || _dyes[slot] is not null
            || Schematic!.DyeFor(slot) is not { } dye || inventory.Find(itemId)?.Stack.Type.CountsAs(dye) != true)
        {
            return false;
        }

        _dyes[slot] = inventory.Take(itemId, amount: 1);
        return _dyes[slot] is not null;
    }

    public bool ReturnMaterial(int slot) => Return(_materials, slot);

    public bool ReturnDye(int slot) => Return(_dyes, slot);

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
            ReturnDye(slot);
        }

        return IsEmpty;
    }

    public bool Start()
    {
        if (IsCrafting || Schematic is null || !HasAllMaterials(Schematic) || !Schematic.Product.FitsIn(inventory, ColouredMaterials()))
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
        ItemStack[] used = ColouredMaterials();
        if (!Schematic!.Product.DeliverTo(inventory, used))
        {
            ReturnAll();
            return null;
        }

        Array.Clear(_materials);
        Array.Clear(_dyes);
        return used;
    }

    /// <summary>Stops crafting and returns the materials.</summary>
    public void Abandon()
    {
        IsCrafting = false;
        ReturnAll();
    }

    private bool Return(ItemStack?[] items, int slot)
    {
        if (IsCrafting || !HasSlot(slot) || items[slot] is not { } item || !inventory.Add(item))
        {
            return false;
        }

        items[slot] = null;
        return true;
    }

    private ItemStack[] ColouredMaterials() =>
        [.. _materials.OfType<ItemStack>().Zip(_dyes, (material, dye) => dye is null ? material : Dye.Colour(material, dye))];

    private bool HasSlot(int slot) => slot >= 0 && slot < _materials.Length;

    private bool HasAllMaterials(Schematic schematic) =>
        schematic.Requirements.Zip(_materials).All(slot => slot.Second?.Amount >= slot.First.Amount);
}
