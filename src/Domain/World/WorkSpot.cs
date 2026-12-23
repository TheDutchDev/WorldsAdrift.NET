using WorldsAdrift.Domain.Crafting;

namespace WorldsAdrift.Domain.World;

/// <summary>What is on a station. The materials belong to the player who brought them, until they are used or returned.</summary>
public sealed class WorkSpot(CraftingPlace kind) : IStation
{
    public Workbench? Workbench { get; private set; }

    public PlayerEntity? Crafter { get; private set; }

    public bool HasMaterials => Workbench is { IsEmpty: false };

    /// <summary>Whether nothing of somebody else is on it.</summary>
    public bool IsFreeFor(PlayerEntity player) => !HasMaterials || Crafter == player;

    public Workbench Open(PlayerEntity crafter)
    {
        if (Workbench is null || Crafter != crafter)
        {
            Schematic? previous = Workbench?.Schematic;
            Workbench = new Workbench(crafter.Inventory, kind);
            Workbench.Select(previous);
            Crafter = crafter;
        }

        return Workbench;
    }
}
